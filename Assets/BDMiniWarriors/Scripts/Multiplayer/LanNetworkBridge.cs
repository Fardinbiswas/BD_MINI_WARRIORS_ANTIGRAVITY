#if BDMW_NGO_AVAILABLE && BDMW_UTP_AVAILABLE
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.AI;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Runtime;

namespace BDMiniWarriors.Multiplayer
{
    /// <summary>
    /// Host-authoritative Netcode for GameObjects + Unity Transport adapter for direct local LAN/hotspot.
    /// Zero cloud Relay dependency. Strictly enforces GameRules.MaxLanHumanPlayers (6 TOTAL INCLUDING HOST).
    /// </summary>
    public sealed class LanNetworkBridge : MonoBehaviour, ISessionService
    {
        private NetworkManager _nm;
        private UnityTransport _utp;
        private GameBootstrap _boot;
        private readonly LanDiscoveryService _discovery = new LanDiscoveryService();

        private CombatSimulation _hostSim;
        private AiControllerSim _hostAi;
        private readonly Dictionary<ulong, int> _clientToActorId = new Dictionary<ulong, int>();
        private float _beaconTimer;
        private float _snapshotTimer;
        private readonly byte[] _inputScratch = new byte[InputPacketCodec.PacketByteSize];

        private const string MsgInputIntent = "BDMW_InputIntent";
        private const string MsgStateSnapshot = "BDMW_StateSnapshot";
        private const string MsgMatchStart = "BDMW_MatchStart";

        public GameMode Mode { get { return _boot != null ? _boot.ActiveLanLobby.SelectedMode : GameMode.LanFreeForAll; } }
        public MatchState State { get { return _hostSim != null ? _hostSim.State : MatchState.Lobby; } }
        public CombatSimulation Simulation { get { return _hostSim; } }
        public int LocalActorId { get; private set; }
        public bool IsHostAuthority { get { return _nm != null && _nm.IsHost; } }

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            _nm = GetComponent<NetworkManager>();
            if (_nm == null) _nm = gameObject.AddComponent<NetworkManager>();
            _utp = GetComponent<UnityTransport>();
            if (_utp == null) _utp = gameObject.AddComponent<UnityTransport>();
            _nm.NetworkConfig.NetworkTransport = _utp;
            _nm.NetworkConfig.ConnectionApproval = true;

            _nm.ConnectionApprovalCallback += HandleConnectionApproval;
            _nm.OnClientConnectedCallback += HandleClientConnected;
            _nm.OnClientDisconnectCallback += HandleClientDisconnected;

            _boot.IsLanMultiplayerAvailable = delegate { return true; };
            _boot.OnLanHostRequested = StartLanHost;
            _boot.OnLanJoinRequested = JoinLanHost;
            _boot.OnLanLeaveRequested = LeaveSession;
            _boot.OnLanStartMatchRequested = HostBeginMatch;
        }

        private void Update()
        {
            if (_nm == null) return;
            if (_nm.IsHost && _boot.ActiveLanLobby.State == MatchState.Lobby)
            {
                _beaconTimer += Time.unscaledDeltaTime;
                if (_beaconTimer >= GameplayConstants.DiscoveryBeaconIntervalSec)
                {
                    _beaconTimer = 0f;
                    _discovery.SendBeacon(_boot.ActiveLanLobby.BuildDiscoveryBeacon());
                }
            }
            else if (!_nm.IsListening)
            {
                _discovery.PollIncoming(Time.unscaledTime);
            }
        }

        public void StartLanHost(bool teamDeathmatch)
        {
            if (_nm.IsListening) _nm.Shutdown();

            string ip = LanDiscoveryService.GetBestLocalIpv4();
            ushort port = GameRules.DefaultLanPort;
            _utp.SetConnectionData(ip, port, "0.0.0.0");

            _boot.ActiveLanLobby.SetMode(teamDeathmatch ? GameMode.LanTeamDeathmatch : GameMode.LanFreeForAll);
            _boot.ActiveLanLobby.OpenHostRoom(
                NetworkManager.ServerClientId,
                _boot.Profile.PlayerId,
                _boot.Profile.Nickname,
                _boot.Profile.SelectedCharacter,
                _boot.Profile.Nickname + "'s Room",
                ip,
                port
            );

            if (_nm.StartHost())
            {
                RegisterCustomHandlers();
                _discovery.TryStartAdvertising();
                _boot.IsCurrentMatchLan = true;
            }
        }

        public void JoinLanHost(string hostIp, ushort hostPort)
        {
            if (_nm.IsListening) _nm.Shutdown();

            _utp.SetConnectionData(hostIp, hostPort);
            string payload = string.Join("|", new string[]
            {
                GameplayConstants.ProtocolVersion.ToString(),
                GameplayConstants.BuildVersion,
                _boot.Profile.PlayerId,
                _boot.Profile.Nickname.Replace("|", ""),
                ((int)_boot.Profile.SelectedCharacter).ToString()
            });
            _nm.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(payload);

            if (_nm.StartClient())
            {
                RegisterCustomHandlers();
                _boot.IsCurrentMatchLan = true;
            }
        }

        private void HandleConnectionApproval(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            // Host self-approval counts as slot 0 of 6 max humans.
            if (request.ClientNetworkId == NetworkManager.ServerClientId)
            {
                response.Approved = true;
                response.CreatePlayerObject = false;
                response.Pending = false;
                return;
            }

            string raw = request.Payload != null ? Encoding.UTF8.GetString(request.Payload) : "";
            string[] parts = raw.Split('|');
            int proto = 0;
            int charIdx = 0;
            if (parts.Length < 5 || !int.TryParse(parts[0], out proto) || !int.TryParse(parts[4], out charIdx))
            {
                response.Approved = false;
                response.Reason = "lan.err.invalid_request";
                return;
            }

            LanConnectionRequest req = new LanConnectionRequest
            {
                ProtocolVersion = proto,
                BuildVersion = parts[1],
                PlayerId = parts[2],
                PlayerName = parts[3],
                RequestedCharacter = (CharacterId)Mathf.Clamp(charIdx, 0, 8)
            };

            LanApprovalResult result = _boot.ActiveLanLobby.ValidateAndAddClient(request.ClientNetworkId, req, Time.unscaledTime);
            response.Approved = result.Approved;
            response.CreatePlayerObject = false;
            response.Reason = result.ErrorLocalizationKey;
            response.Pending = false;
        }

        private void HandleClientConnected(ulong clientId)
        {
            // Ready state is explicitly toggled in lobby.
        }

        private void HandleClientDisconnected(ulong clientId)
        {
            if (_nm.IsHost)
            {
                bool closed;
                _boot.ActiveLanLobby.RemoveClient(clientId, DisconnectReason.UserLeft, out closed);
                _clientToActorId.Remove(clientId);
            }
            else if (clientId == _nm.LocalClientId)
            {
                _boot.PendingLanStatusMessageKey = "lan.err.host_exited";
                _boot.IsCurrentMatchLan = false;
                SceneNames.Load(SceneNames.MainMenu);
            }
        }

        private void RegisterCustomHandlers()
        {
            if (_nm.CustomMessagingManager == null) return;
            _nm.CustomMessagingManager.RegisterNamedMessageHandler(MsgInputIntent, OnReceiveInputIntentOnHost);
            _nm.CustomMessagingManager.RegisterNamedMessageHandler(MsgStateSnapshot, OnReceiveSnapshotOnClient);
            _nm.CustomMessagingManager.RegisterNamedMessageHandler(MsgMatchStart, OnReceiveMatchStartOnClient);
        }

        private void HostBeginMatch()
        {
            if (!_nm.IsHost) return;
            string reason;
            if (!_boot.ActiveLanLobby.TryBeginMatch(out reason))
            {
                _boot.PendingLanStatusMessageKey = reason;
                return;
            }

            LanLobbyState lobby = _boot.ActiveLanLobby;
            MatchConfig cfg = new MatchConfig
            {
                Mode = lobby.SelectedMode,
                MapId = lobby.SelectedMap,
                MatchDurationSeconds = lobby.MatchDurationSeconds,
                KillTarget = lobby.KillTarget,
                AllowRespawn = true,
                RandomSeed = Environment.TickCount
            };

            _hostSim = new CombatSimulation(cfg);
            _hostAi = new AiControllerSim(lobby.AiDifficulty, cfg.RandomSeed + 31);
            _clientToActorId.Clear();

            for (int i = 0; i < lobby.HumanSlots.Length; i++)
            {
                LobbyPlayerSlot s = lobby.HumanSlots[i];
                if (!s.IsOccupied) continue;
                CombatActorState a = _hostSim.SpawnActor(s.ClientId, s.DisplayName, s.CharacterId, s.Team, false, s.IsHost, AiArchetype.Patrol, 0, true);
                if (a != null)
                {
                    _clientToActorId[s.ClientId] = a.ActorId;
                    if (s.ClientId == _nm.LocalClientId) LocalActorId = a.ActorId;
                }
            }

            for (int i = 0; i < lobby.OptionalAiBots.Count; i++)
            {
                LobbyBotEntry b = lobby.OptionalAiBots[i];
                CombatActorState a = _hostSim.SpawnActor(0, b.DisplayName, b.CharacterId, b.Team, true, false, b.Archetype, 0, true);
                if (a != null) _hostAi.RegisterBot(a.ActorId);
            }

            _hostSim.StartMatch();
            _boot.ActiveSession = this;

            using (FastBufferWriter writer = new FastBufferWriter(64, Allocator.Temp))
            {
                writer.WriteValueSafe((byte)cfg.Mode);
                writer.WriteValueSafe((byte)cfg.MapId);
                writer.WriteValueSafe(cfg.MatchDurationSeconds);
                writer.WriteValueSafe(cfg.KillTarget);
                _nm.CustomMessagingManager.SendNamedMessageToAll(MsgMatchStart, writer, NetworkDelivery.Reliable);
            }

            SceneNames.Load(SceneNames.Gameplay);
        }

        private void OnReceiveMatchStartOnClient(ulong senderClientId, FastBufferReader reader)
        {
            if (_nm.IsHost) return;
            byte modeB; byte mapB; int dur; int target;
            reader.ReadValueSafe(out modeB);
            reader.ReadValueSafe(out mapB);
            reader.ReadValueSafe(out dur);
            reader.ReadValueSafe(out target);

            _hostSim = new CombatSimulation(new MatchConfig
            {
                Mode = (GameMode)modeB,
                MapId = (MapId)mapB,
                MatchDurationSeconds = dur,
                KillTarget = target
            });
            _hostSim.StartMatch();
            _boot.ActiveSession = this;
            SceneNames.Load(SceneNames.Gameplay);
        }

        private void OnReceiveInputIntentOnHost(ulong senderClientId, FastBufferReader reader)
        {
            if (!_nm.IsHost || _hostSim == null) return;
            int actorId;
            if (!_clientToActorId.TryGetValue(senderClientId, out actorId)) return;

            byte[] buf = new byte[InputPacketCodec.PacketByteSize];
            if (reader.Length < buf.Length) return;
            for (int i = 0; i < buf.Length; i++) reader.ReadByteSafe(out buf[i]);

            PlayerInputFrame frame;
            if (InputPacketCodec.TryDecode(buf, 0, buf.Length, out frame))
            {
                _hostSim.SubmitValidatedInput(actorId, frame);
            }
        }

        private void OnReceiveSnapshotOnClient(ulong senderClientId, FastBufferReader reader)
        {
            if (_nm.IsHost || _hostSim == null) return;
            float rem; int alpha; int bravo; int actorCount;
            reader.ReadValueSafe(out rem);
            reader.ReadValueSafe(out alpha);
            reader.ReadValueSafe(out bravo);
            reader.ReadValueSafe(out actorCount);

            for (int i = 0; i < actorCount; i++)
            {
                int actorId; float px; float py; int hp; byte flags;
                reader.ReadValueSafe(out actorId);
                reader.ReadValueSafe(out px);
                reader.ReadValueSafe(out py);
                reader.ReadValueSafe(out hp);
                reader.ReadValueSafe(out flags);

                CombatActorState a = _hostSim.GetActorById(actorId);
                if (a != null)
                {
                    a.Motor.Position = new Vec2(px, py);
                    a.Health = hp;
                    a.IsDead = (flags & 1) != 0;
                    a.Motor.Facing = (flags & 2) != 0 ? 1 : -1;
                    a.Motor.IsJetpackActive = (flags & 4) != 0;
                }
            }
        }

        public void SubmitLocalInput(PlayerInputFrame frame)
        {
            if (_nm.IsHost && _hostSim != null)
            {
                _hostSim.SubmitValidatedInput(LocalActorId, frame);
            }
            else if (_nm.IsClient)
            {
                InputPacketCodec.Encode(frame, _inputScratch, 0);
                using (FastBufferWriter w = new FastBufferWriter(InputPacketCodec.PacketByteSize, Allocator.Temp))
                {
                    for (int i = 0; i < _inputScratch.Length; i++) w.WriteByteSafe(_inputScratch[i]);
                    _nm.CustomMessagingManager.SendNamedMessage(MsgInputIntent, NetworkManager.ServerClientId, w, NetworkDelivery.Unreliable);
                }
            }
        }

        public void Tick(float dt)
        {
            if (!_nm.IsHost || _hostSim == null) return;

            if (_hostAi != null) _hostAi.TickAll(_hostSim, dt);
            _hostSim.Step(dt);

            _snapshotTimer += dt;
            if (_snapshotTimer >= 1f / GameplayConstants.SnapshotSendRateHz)
            {
                _snapshotTimer = 0f;
                BroadcastHostSnapshot();
            }
        }

        private void BroadcastHostSnapshot()
        {
            int count = _hostSim.Actors.Count;
            using (FastBufferWriter w = new FastBufferWriter(32 + count * 20, Allocator.Temp))
            {
                w.WriteValueSafe(_hostSim.RemainingSeconds);
                w.WriteValueSafe(_hostSim.AlphaTeamScore);
                w.WriteValueSafe(_hostSim.BravoTeamScore);
                w.WriteValueSafe(count);
                for (int i = 0; i < count; i++)
                {
                    CombatActorState a = _hostSim.Actors[i];
                    byte flags = 0;
                    if (a.IsDead) flags |= 1;
                    if (a.Motor.Facing >= 0) flags |= 2;
                    if (a.Motor.IsJetpackActive) flags |= 4;
                    w.WriteValueSafe(a.ActorId);
                    w.WriteValueSafe(a.Motor.Position.X);
                    w.WriteValueSafe(a.Motor.Position.Y);
                    w.WriteValueSafe(a.Health);
                    w.WriteValueSafe(flags);
                }
                _nm.CustomMessagingManager.SendNamedMessageToAll(MsgStateSnapshot, w, NetworkDelivery.UnreliableSequenced);
            }
        }

        public void RequestPause(bool paused) { /* LAN matches cannot pause for a single client. */ }

        public void LeaveSession()
        {
            _discovery.Stop();
            if (_nm != null && _nm.IsListening) _nm.Shutdown();
            _clientToActorId.Clear();
            _hostSim = null;
            if (_boot != null) _boot.IsCurrentMatchLan = false;
        }

        public MatchResultSummary GetResults()
        {
            return _hostSim != null ? _hostSim.BuildResultSummary() : new MatchResultSummary();
        }

        private void OnDestroy()
        {
            _discovery.Dispose();
            if (_nm != null)
            {
                _nm.ConnectionApprovalCallback -= HandleConnectionApproval;
                _nm.OnClientConnectedCallback -= HandleClientConnected;
                _nm.OnClientDisconnectCallback -= HandleClientDisconnected;
            }
        }
    }
}
#endif
