using System;
using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Multiplayer
{
    public sealed class LobbyPlayerSlot
    {
        public int SlotIndex;
        public bool IsOccupied;
        public ulong ClientId;
        public string PlayerId;
        public string DisplayName;
        public CharacterId CharacterId;
        public TeamId Team;
        public bool IsHost;
        public bool IsReady;
        public bool IsConnected;
        public float LastHeartbeatTime;
    }

    public sealed class LobbyBotEntry
    {
        public int BotId;
        public string DisplayName;
        public CharacterId CharacterId;
        public TeamId Team;
        public AiArchetype Archetype;
        public bool IsBot { get { return true; } }
    }

    /// <summary>
    /// Host-authoritative six-player LAN lobby model.
    /// Hard-enforces GameRules.MaxLanHumanPlayers (6 TOTAL INCLUDING HOST).
    /// Optional AI fill bots live in a separate collection and are NEVER counted as human players.
    /// </summary>
    public sealed class LanLobbyState
    {
        public readonly LobbyPlayerSlot[] HumanSlots = new LobbyPlayerSlot[GameRules.MaxLanHumanPlayers];
        public readonly List<LobbyBotEntry> OptionalAiBots = new List<LobbyBotEntry>();

        public string RoomName = "BD Squad Room";
        public string RoomCode = "BD01";
        public string HostIp = "192.168.43.1";
        public ushort HostPort = GameRules.DefaultLanPort;
        public GameMode SelectedMode = GameMode.LanFreeForAll;
        public MapId SelectedMap = MapId.Dhaka;
        public int MatchDurationSeconds = GameplayConstants.DefaultMatchDurationSec;
        public int KillTarget = GameplayConstants.DefaultKillTarget;
        public bool EnableAiFill = false;
        public int DesiredAiFillCount = 0;
        public AiDifficulty AiDifficulty = AiDifficulty.Normal;
        public MatchState State = MatchState.Lobby;
        public DisconnectReason LastRoomCloseReason = DisconnectReason.None;

        private int _nextBotId = 100;

        public LanLobbyState()
        {
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                HumanSlots[i] = new LobbyPlayerSlot { SlotIndex = i, IsOccupied = false };
            }
        }

        public int HumanPlayerCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < HumanSlots.Length; i++)
                {
                    if (HumanSlots[i].IsOccupied) count++;
                }
                return count;
            }
        }

        public void OpenHostRoom(
            ulong hostClientId,
            string hostPlayerId,
            string hostName,
            CharacterId hostCharacter,
            string roomName,
            string hostIp,
            ushort hostPort)
        {
            ResetSlots();
            RoomName = SanitizeName(roomName, "BD Squad Room", GameplayConstants.MaxRoomNameLength);
            HostIp = string.IsNullOrEmpty(hostIp) ? "127.0.0.1" : hostIp;
            HostPort = hostPort == 0 ? GameRules.DefaultLanPort : hostPort;
            RoomCode = LanEndpointHelper.GenerateRoomCode(HostIp, HostPort);
            State = MatchState.Lobby;
            LastRoomCloseReason = DisconnectReason.None;

            // Host ALWAYS occupies slot 0 and counts as 1 of the 6 maximum human players.
            HumanSlots[0] = new LobbyPlayerSlot
            {
                SlotIndex = 0,
                IsOccupied = true,
                ClientId = hostClientId,
                PlayerId = string.IsNullOrEmpty(hostPlayerId) ? "HOST" : hostPlayerId,
                DisplayName = SanitizeName(hostName, "Host", GameplayConstants.MaxPlayerNameLength),
                CharacterId = hostCharacter,
                Team = SelectedMode == GameMode.LanTeamDeathmatch ? TeamId.Alpha : TeamId.None,
                IsHost = true,
                IsReady = true,
                IsConnected = true,
                LastHeartbeatTime = 0f
            };
        }

        public LanApprovalResult ValidateAndAddClient(ulong clientId, LanConnectionRequest req, float currentTime)
        {
            if (req == null)
            {
                return Reject(DisconnectReason.InvalidRequest, "lan.err.invalid_request");
            }
            if (State != MatchState.Lobby)
            {
                return Reject(DisconnectReason.MatchAlreadyStarted, "lan.err.match_started");
            }
            if (req.ProtocolVersion != GameplayConstants.ProtocolVersion)
            {
                return Reject(DisconnectReason.ProtocolMismatch, "lan.err.protocol_mismatch");
            }
            if (!string.Equals(req.BuildVersion, GameplayConstants.BuildVersion, StringComparison.Ordinal))
            {
                return Reject(DisconnectReason.BuildMismatch, "lan.err.build_mismatch");
            }

            // Duplicate check (by clientId or playerId).
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                LobbyPlayerSlot s = HumanSlots[i];
                if (!s.IsOccupied) continue;
                if (s.ClientId == clientId || (!string.IsNullOrEmpty(req.PlayerId) && string.Equals(s.PlayerId, req.PlayerId, StringComparison.Ordinal)))
                {
                    return Reject(DisconnectReason.DuplicateJoin, "lan.err.duplicate_join");
                }
            }

            // Hard six-human limit check (slot 0 is host + slots 1..5 are clients = 6 TOTAL).
            int freeSlot = -1;
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (!HumanSlots[i].IsOccupied)
                {
                    freeSlot = i;
                    break;
                }
            }

            if (freeSlot < 0 || HumanPlayerCount >= GameRules.MaxLanHumanPlayers)
            {
                return Reject(DisconnectReason.RoomFull, "lan.err.room_full");
            }

            TeamId team = PickAutoBalancedTeam();
            HumanSlots[freeSlot] = new LobbyPlayerSlot
            {
                SlotIndex = freeSlot,
                IsOccupied = true,
                ClientId = clientId,
                PlayerId = string.IsNullOrEmpty(req.PlayerId) ? ("P_" + clientId) : req.PlayerId,
                DisplayName = SanitizeName(req.PlayerName, "Warrior " + (freeSlot + 1), GameplayConstants.MaxPlayerNameLength),
                CharacterId = req.RequestedCharacter,
                Team = team,
                IsHost = false,
                IsReady = false,
                IsConnected = true,
                LastHeartbeatTime = currentTime
            };

            return new LanApprovalResult
            {
                Approved = true,
                RejectReason = DisconnectReason.None,
                ErrorLocalizationKey = "",
                AssignedSlotIndex = freeSlot,
                AssignedTeam = team
            };
        }

        public bool RemoveClient(ulong clientId, DisconnectReason reason, out bool roomClosedDueToHost)
        {
            roomClosedDueToHost = false;
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                LobbyPlayerSlot s = HumanSlots[i];
                if (!s.IsOccupied || s.ClientId != clientId) continue;

                if (s.IsHost)
                {
                    // Honest behavior: no fake host migration; close room cleanly when host exits.
                    LastRoomCloseReason = DisconnectReason.HostExited;
                    State = MatchState.Ended;
                    ResetSlots();
                    roomClosedDueToHost = true;
                    return true;
                }

                HumanSlots[i] = new LobbyPlayerSlot { SlotIndex = i, IsOccupied = false };
                return true;
            }
            return false;
        }

        public void ProcessHeartbeat(ulong clientId, float now)
        {
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (HumanSlots[i].IsOccupied && HumanSlots[i].ClientId == clientId)
                {
                    HumanSlots[i].LastHeartbeatTime = now;
                    HumanSlots[i].IsConnected = true;
                    return;
                }
            }
        }

        public List<ulong> PruneTimedOutClients(float now)
        {
            List<ulong> removed = new List<ulong>();
            for (int i = 1; i < HumanSlots.Length; i++)
            {
                LobbyPlayerSlot s = HumanSlots[i];
                if (s.IsOccupied && (now - s.LastHeartbeatTime) > GameplayConstants.ClientTimeoutSec)
                {
                    removed.Add(s.ClientId);
                    HumanSlots[i] = new LobbyPlayerSlot { SlotIndex = i, IsOccupied = false };
                }
            }
            return removed;
        }

        public bool SetReady(ulong clientId, bool isReady)
        {
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (HumanSlots[i].IsOccupied && HumanSlots[i].ClientId == clientId)
                {
                    HumanSlots[i].IsReady = HumanSlots[i].IsHost ? true : isReady;
                    return true;
                }
            }
            return false;
        }

        public bool SetCharacter(ulong clientId, CharacterId charId)
        {
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (HumanSlots[i].IsOccupied && HumanSlots[i].ClientId == clientId)
                {
                    HumanSlots[i].CharacterId = charId;
                    return true;
                }
            }
            return false;
        }

        public bool SetTeamOverride(ulong callerClientId, ulong targetClientId, TeamId team)
        {
            // Only host may override teams.
            if (!IsHost(callerClientId)) return false;
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (HumanSlots[i].IsOccupied && HumanSlots[i].ClientId == targetClientId)
                {
                    HumanSlots[i].Team = team;
                    return true;
                }
            }
            return false;
        }

        public void SetMode(GameMode mode)
        {
            SelectedMode = mode == GameMode.OfflineFight ? GameMode.LanFreeForAll : mode;
            if (SelectedMode == GameMode.LanTeamDeathmatch)
            {
                AutoBalanceAllTeams();
            }
            else
            {
                for (int i = 0; i < HumanSlots.Length; i++)
                {
                    if (HumanSlots[i].IsOccupied) HumanSlots[i].Team = TeamId.None;
                }
            }
        }

        public void ConfigureAiFill(bool enabled, int desiredCount, AiDifficulty difficulty)
        {
            EnableAiFill = enabled;
            AiDifficulty = difficulty;
            DesiredAiFillCount = enabled ? MathHelpers.ClampInt(desiredCount, 0, GameplayConstants.MaxAiFillCount) : 0;
            OptionalAiBots.Clear();

            CharacterId[] botChars = new CharacterId[]
            {
                CharacterId.Riddhi, CharacterId.Raka, CharacterId.Sharmila,
                CharacterId.Arisha, CharacterId.Apurba, CharacterId.Nakib
            };

            for (int i = 0; i < DesiredAiFillCount; i++)
            {
                TeamId team = SelectedMode == GameMode.LanTeamDeathmatch
                    ? ((i % 2 == 0) ? TeamId.Bravo : TeamId.Alpha)
                    : TeamId.None;
                OptionalAiBots.Add(new LobbyBotEntry
                {
                    BotId = _nextBotId++,
                    DisplayName = "AI Bot " + (i + 1),
                    CharacterId = botChars[i % botChars.Length],
                    Team = team,
                    Archetype = (AiArchetype)(i % 5)
                });
            }
        }

        public bool CanStartMatch(out string blockingReasonKey)
        {
            int humans = HumanPlayerCount;
            if (humans < GameRules.MinLanHumanPlayers)
            {
                blockingReasonKey = "lan.err.need_min_players";
                return false;
            }
            if (humans > GameRules.MaxLanHumanPlayers)
            {
                blockingReasonKey = "lan.err.room_full";
                return false;
            }
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                LobbyPlayerSlot s = HumanSlots[i];
                if (s.IsOccupied && (!s.IsConnected || !s.IsReady))
                {
                    blockingReasonKey = "lan.err.not_all_ready";
                    return false;
                }
            }
            blockingReasonKey = "";
            return true;
        }

        public bool TryBeginMatch(out string blockingReasonKey)
        {
            if (!CanStartMatch(out blockingReasonKey)) return false;
            State = MatchState.Active;
            return true;
        }

        public LanDiscoveryBeacon BuildDiscoveryBeacon()
        {
            return new LanDiscoveryBeacon
            {
                ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion,
                RoomCode = RoomCode,
                RoomName = RoomName,
                HostIp = HostIp,
                HostPort = HostPort,
                CurrentHumanCount = HumanPlayerCount,
                MaxHumanCount = GameRules.MaxLanHumanPlayers,
                SelectedMap = SelectedMap,
                SelectedMode = SelectedMode,
                MatchInProgress = State == MatchState.Active
            };
        }

        private bool IsHost(ulong clientId)
        {
            return HumanSlots[0].IsOccupied && HumanSlots[0].IsHost && HumanSlots[0].ClientId == clientId;
        }

        private TeamId PickAutoBalancedTeam()
        {
            if (SelectedMode != GameMode.LanTeamDeathmatch) return TeamId.None;
            int alpha = 0;
            int bravo = 0;
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (!HumanSlots[i].IsOccupied) continue;
                if (HumanSlots[i].Team == TeamId.Alpha) alpha++;
                else if (HumanSlots[i].Team == TeamId.Bravo) bravo++;
            }
            return alpha <= bravo ? TeamId.Alpha : TeamId.Bravo;
        }

        private void AutoBalanceAllTeams()
        {
            int idx = 0;
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                if (!HumanSlots[i].IsOccupied) continue;
                HumanSlots[i].Team = (idx % 2 == 0) ? TeamId.Alpha : TeamId.Bravo;
                idx++;
            }
        }

        private void ResetSlots()
        {
            for (int i = 0; i < HumanSlots.Length; i++)
            {
                HumanSlots[i] = new LobbyPlayerSlot { SlotIndex = i, IsOccupied = false };
            }
            OptionalAiBots.Clear();
        }

        private static LanApprovalResult Reject(DisconnectReason reason, string locKey)
        {
            return new LanApprovalResult
            {
                Approved = false,
                RejectReason = reason,
                ErrorLocalizationKey = locKey,
                AssignedSlotIndex = -1,
                AssignedTeam = TeamId.None
            };
        }

        private static string SanitizeName(string raw, string fallback, int maxLen)
        {
            if (string.IsNullOrEmpty(raw)) return fallback;
            string t = raw.Trim();
            if (t.Length == 0) return fallback;
            return t.Length > maxLen ? t.Substring(0, maxLen) : t;
        }
    }
}
