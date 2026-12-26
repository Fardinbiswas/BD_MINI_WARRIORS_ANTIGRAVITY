using System;
using System.IO;
using System.Net;
using System.Text;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;

namespace BDMiniWarriors.Domain.Multiplayer
{
    public sealed class LanConnectionRequest
    {
        public string PlayerId;
        public string PlayerName;
        public int ProtocolVersion;
        public string BuildVersion;
        public CharacterId RequestedCharacter;
    }

    public sealed class LanApprovalResult
    {
        public bool Approved;
        public DisconnectReason RejectReason;
        public string ErrorLocalizationKey;
        public int AssignedSlotIndex;
        public TeamId AssignedTeam;
    }

    public sealed class LanDiscoveryBeacon
    {
        public const uint MagicHeader = 0x42444D57u; // "BDMW"
        public int ProtocolVersion;
        public string BuildVersion;
        public string RoomCode;
        public string RoomName;
        public string HostIp;
        public ushort HostPort;
        public int CurrentHumanCount;
        public int MaxHumanCount;
        public MapId SelectedMap;
        public GameMode SelectedMode;
        public bool MatchInProgress;

        public byte[] Serialize()
        {
            using (MemoryStream ms = new MemoryStream(128))
            using (BinaryWriter w = new BinaryWriter(ms, Encoding.UTF8))
            {
                w.Write(MagicHeader);
                w.Write(ProtocolVersion);
                WriteShortString(w, BuildVersion, 16);
                WriteShortString(w, RoomCode, 8);
                WriteShortString(w, RoomName, GameplayConstants.MaxRoomNameLength);
                WriteShortString(w, HostIp, 45);
                w.Write(HostPort);
                w.Write((byte)CurrentHumanCount);
                w.Write((byte)MaxHumanCount);
                w.Write((byte)SelectedMap);
                w.Write((byte)SelectedMode);
                w.Write(MatchInProgress);
                return ms.ToArray();
            }
        }

        public static bool TryDeserialize(byte[] buffer, int length, out LanDiscoveryBeacon beacon)
        {
            beacon = null;
            if (buffer == null || length < 16 || length > 512) return false;

            try
            {
                using (MemoryStream ms = new MemoryStream(buffer, 0, length))
                using (BinaryReader r = new BinaryReader(ms, Encoding.UTF8))
                {
                    uint magic = r.ReadUInt32();
                    if (magic != MagicHeader) return false;

                    LanDiscoveryBeacon b = new LanDiscoveryBeacon();
                    b.ProtocolVersion = r.ReadInt32();
                    b.BuildVersion = ReadShortString(r, 16);
                    b.RoomCode = ReadShortString(r, 8);
                    b.RoomName = ReadShortString(r, GameplayConstants.MaxRoomNameLength);
                    b.HostIp = ReadShortString(r, 45);
                    b.HostPort = r.ReadUInt16();
                    b.CurrentHumanCount = r.ReadByte();
                    b.MaxHumanCount = r.ReadByte();
                    byte mapByte = r.ReadByte();
                    byte modeByte = r.ReadByte();
                    b.MatchInProgress = r.ReadBoolean();

                    if (!Enum.IsDefined(typeof(MapId), (int)mapByte)) return false;
                    if (!Enum.IsDefined(typeof(GameMode), (int)modeByte)) return false;
                    if (b.HostPort == 0) return false;
                    if (b.MaxHumanCount != GameRules.MaxLanHumanPlayers) return false;

                    b.SelectedMap = (MapId)mapByte;
                    b.SelectedMode = (GameMode)modeByte;
                    beacon = b;
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void WriteShortString(BinaryWriter w, string s, int maxChars)
        {
            string safe = string.IsNullOrEmpty(s) ? "" : s;
            if (safe.Length > maxChars) safe = safe.Substring(0, maxChars);
            byte[] bytes = Encoding.UTF8.GetBytes(safe);
            if (bytes.Length > 250) Array.Resize(ref bytes, 250);
            w.Write((byte)bytes.Length);
            w.Write(bytes);
        }

        private static string ReadShortString(BinaryReader r, int maxChars)
        {
            int len = r.ReadByte();
            if (len < 0 || len > 250) throw new InvalidDataException("Invalid string length.");
            byte[] bytes = r.ReadBytes(len);
            if (bytes.Length != len) throw new EndOfStreamException();
            string s = Encoding.UTF8.GetString(bytes);
            return s.Length > maxChars ? s.Substring(0, maxChars) : s;
        }
    }

    /// <summary>Compact binary codec for client-to-host input intent (no damage/kills/score fields exist).</summary>
    public static class InputPacketCodec
    {
        public const int PacketByteSize = 14;

        public static void Encode(PlayerInputFrame frame, byte[] dest, int offset)
        {
            byte[] seqBytes = BitConverter.GetBytes(frame.Sequence);
            Array.Copy(seqBytes, 0, dest, offset, 4);

            sbyte moveQ = (sbyte)MathHelpers.Clamp(frame.MoveX * 127f, -127f, 127f);
            dest[offset + 4] = unchecked((byte)moveQ);

            Vec2 aim = frame.AimDirection.IsFinite && frame.AimDirection.SqrMagnitude > 0.0001f
                ? frame.AimDirection.Normalized
                : Vec2.Right;
            short aimX = (short)MathHelpers.Clamp(aim.X * 32767f, -32767f, 32767f);
            short aimY = (short)MathHelpers.Clamp(aim.Y * 32767f, -32767f, 32767f);
            Array.Copy(BitConverter.GetBytes(aimX), 0, dest, offset + 5, 2);
            Array.Copy(BitConverter.GetBytes(aimY), 0, dest, offset + 7, 2);

            byte flags = 0;
            if (frame.JumpHeld) flags |= 1 << 0;
            if (frame.JumpPressed) flags |= 1 << 1;
            if (frame.JetpackHeld) flags |= 1 << 2;
            if (frame.DropThrough) flags |= 1 << 3;
            if (frame.FireHeld) flags |= 1 << 4;
            if (frame.FirePressed) flags |= 1 << 5;
            if (frame.ReloadPressed) flags |= 1 << 6;
            if (frame.ThrowGrenadePressed) flags |= 1 << 7;
            dest[offset + 9] = flags;

            sbyte switchD = (sbyte)MathHelpers.ClampInt(frame.WeaponSwitchDelta, -1, 1);
            dest[offset + 10] = unchecked((byte)switchD);
            dest[offset + 11] = frame.RequestedWeaponSlot >= 0 ? (byte)frame.RequestedWeaponSlot : (byte)255;
            dest[offset + 12] = 0;
            dest[offset + 13] = 0;
        }

        public static bool TryDecode(byte[] src, int offset, int length, out PlayerInputFrame frame)
        {
            frame = new PlayerInputFrame();
            if (src == null || length - offset < PacketByteSize) return false;

            frame.Sequence = BitConverter.ToUInt32(src, offset);
            frame.MoveX = MathHelpers.Clamp(unchecked((sbyte)src[offset + 4]) / 127f, -1f, 1f);
            short aimX = BitConverter.ToInt16(src, offset + 5);
            short aimY = BitConverter.ToInt16(src, offset + 7);
            frame.AimDirection = new Vec2(aimX / 32767f, aimY / 32767f);
            if (!frame.AimDirection.IsFinite) return false;

            byte flags = src[offset + 9];
            frame.JumpHeld = (flags & (1 << 0)) != 0;
            frame.JumpPressed = (flags & (1 << 1)) != 0;
            frame.JetpackHeld = (flags & (1 << 2)) != 0;
            frame.DropThrough = (flags & (1 << 3)) != 0;
            frame.FireHeld = (flags & (1 << 4)) != 0;
            frame.FirePressed = (flags & (1 << 5)) != 0;
            frame.ReloadPressed = (flags & (1 << 6)) != 0;
            frame.ThrowGrenadePressed = (flags & (1 << 7)) != 0;

            frame.WeaponSwitchDelta = MathHelpers.ClampInt(unchecked((sbyte)src[offset + 10]), -1, 1);
            byte slot = src[offset + 11];
            frame.RequestedWeaponSlot = slot == 255 ? -1 : slot;
            return true;
        }
    }

    /// <summary>Room-code derivation and manual IP:port endpoint validator (local LAN only).</summary>
    public static class LanEndpointHelper
    {
        private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        /// <summary>
        /// Derives a readable 4-character room code from local IPv4 + port for quick human sharing.
        /// This is NOT a cloud matchmaking code; clients still resolve via LAN discovery or manual IP.
        /// </summary>
        public static string GenerateRoomCode(string ipv4, ushort port)
        {
            IPAddress addr;
            uint hash = 2166136261u;
            if (IPAddress.TryParse(ipv4, out addr))
            {
                byte[] b = addr.GetAddressBytes();
                for (int i = 0; i < b.Length; i++)
                {
                    hash = (hash ^ b[i]) * 16777619u;
                }
            }
            hash = (hash ^ port) * 16777619u;

            char[] chars = new char[GameplayConstants.RoomCodeLength];
            uint alphaLen = (uint)CodeAlphabet.Length;
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = CodeAlphabet[(int)(hash % alphaLen)];
                hash /= alphaLen;
            }
            return new string(chars);
        }

        public static bool TryParseManualEndpoint(string input, out string ip, out ushort port)
        {
            ip = null;
            port = GameRules.DefaultLanPort;
            if (string.IsNullOrEmpty(input)) return false;

            string trimmed = input.Trim();
            string ipPart = trimmed;
            int colon = trimmed.LastIndexOf(':');
            if (colon > 0)
            {
                ipPart = trimmed.Substring(0, colon).Trim();
                string portPart = trimmed.Substring(colon + 1).Trim();
                int parsedPort;
                if (!int.TryParse(portPart, out parsedPort) || parsedPort < 1024 || parsedPort > 65535)
                {
                    return false;
                }
                port = (ushort)parsedPort;
            }

            IPAddress addr;
            if (!IPAddress.TryParse(ipPart, out addr)) return false;
            ip = addr.ToString();
            return true;
        }
    }
}
