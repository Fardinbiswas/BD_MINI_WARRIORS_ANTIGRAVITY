using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Progression;

namespace BDMiniWarriors.Domain.SaveSystem
{
    public sealed class SaveLoadResult
    {
        public PlayerProfileData Profile;
        public bool RecoveredFromBackup;
        public bool ResetToDefault;
        public string StatusMessage;
    }

    /// <summary>
    /// Versioned local JSON save with atomic temp-file write, backup retention (.bak),
    /// and graceful corruption recovery. Zero external dependencies.
    /// </summary>
    public sealed class AtomicJsonSaveStore
    {
        public string PrimaryPath { get; private set; }
        public string BackupPath { get; private set; }
        public string TempPath { get; private set; }

        public AtomicJsonSaveStore(string filePath)
        {
            PrimaryPath = filePath;
            BackupPath = filePath + ".bak";
            TempPath = filePath + ".tmp";
        }

        public void Save(PlayerProfileData profile)
        {
            if (profile == null) throw new ArgumentNullException("profile");
            profile.SchemaVersion = PlayerProfileData.CurrentSchemaVersion;

            string dir = Path.GetDirectoryName(PrimaryPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = SerializeProfile(profile);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            // 1. Write to temp file and flush to disk.
            using (FileStream fs = new FileStream(TempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(true);
            }

            // 2. Preserve existing primary as backup before replacing.
            if (File.Exists(PrimaryPath))
            {
                File.Copy(PrimaryPath, BackupPath, true);
                File.Delete(PrimaryPath);
            }

            // 3. Move temp file into primary slot.
            File.Move(TempPath, PrimaryPath);
        }

        public SaveLoadResult Load()
        {
            SaveLoadResult result = new SaveLoadResult();

            if (File.Exists(PrimaryPath))
            {
                PlayerProfileData primary;
                if (TryReadAndParse(PrimaryPath, out primary))
                {
                    result.Profile = primary;
                    result.StatusMessage = "Loaded primary save.";
                    return result;
                }
            }

            if (File.Exists(BackupPath))
            {
                PlayerProfileData backup;
                if (TryReadAndParse(BackupPath, out backup))
                {
                    result.Profile = backup;
                    result.RecoveredFromBackup = true;
                    result.StatusMessage = "save.recovered_notice";
                    // Restore healthy primary immediately.
                    Save(backup);
                    return result;
                }
            }

            result.Profile = PlayerProfileData.CreateDefault("LOCAL_" + Math.Abs(Environment.TickCount));
            result.ResetToDefault = true;
            result.StatusMessage = "Initialized new local profile.";
            return result;
        }

        private bool TryReadAndParse(string path, out PlayerProfileData profile)
        {
            profile = null;
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                return TryDeserializeProfile(json, out profile);
            }
            catch
            {
                return false;
            }
        }

        public static string SerializeProfile(PlayerProfileData p)
        {
            StringBuilder sb = new StringBuilder(1024);
            sb.AppendLine("{");
            AppendInt(sb, "SchemaVersion", p.SchemaVersion, true);
            AppendStr(sb, "PlayerId", p.PlayerId, true);
            AppendStr(sb, "Nickname", p.Nickname, true);
            AppendStr(sb, "SelectedCharacter", p.SelectedCharacter.ToString(), true);
            AppendStr(sb, "LastSelectedMap", p.LastSelectedMap.ToString(), true);
            AppendStr(sb, "UiLanguage", p.UiLanguage.ToString(), true);
            AppendStr(sb, "VoiceLanguage", p.VoiceLanguage.ToString(), true);
            AppendBool(sb, "VoiceEnabled", p.VoiceEnabled, true);
            AppendBool(sb, "Muted", p.Muted, true);
            AppendFloat(sb, "MusicVolume", p.MusicVolume, true);
            AppendFloat(sb, "SfxVolume", p.SfxVolume, true);
            AppendFloat(sb, "VoiceVolume", p.VoiceVolume, true);
            AppendFloat(sb, "AmbienceVolume", p.AmbienceVolume, true);
            AppendBool(sb, "AimAssist", p.AimAssist, true);
            AppendBool(sb, "VibrationEnabled", p.VibrationEnabled, true);
            AppendInt(sb, "TargetFps", p.TargetFps, true);
            AppendFloat(sb, "TouchButtonOpacity", p.TouchButtonOpacity, true);
            AppendFloat(sb, "TouchButtonScale", p.TouchButtonScale, true);
            AppendInt(sb, "Level", p.Level, true);
            AppendInt(sb, "Xp", p.Xp, true);
            AppendInt(sb, "Coins", p.Coins, true);
            AppendInt(sb, "TotalKills", p.TotalKills, true);
            AppendInt(sb, "TotalDeaths", p.TotalDeaths, true);
            AppendInt(sb, "TotalMatches", p.TotalMatches, true);
            AppendInt(sb, "TotalWins", p.TotalWins, true);
            AppendStringList(sb, "UnlockedCharacters", p.UnlockedCharacters, true);
            AppendStringList(sb, "UnlockedWeapons", p.UnlockedWeapons, true);
            AppendStringList(sb, "Achievements", p.Achievements, true);
            AppendStringList(sb, "ClearedFightMaps", p.ClearedFightMaps, true);
            AppendIntMap(sb, "WeaponUpgradeTiers", p.WeaponUpgradeTiers, false);
            sb.AppendLine("}");
            return sb.ToString();
        }

        public static bool TryDeserializeProfile(string json, out PlayerProfileData profile)
        {
            profile = null;
            if (string.IsNullOrEmpty(json)) return false;
            string trimmed = json.Trim();
            if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) return false;

            try
            {
                Dictionary<string, string> scalars = ParseTopLevelEntries(trimmed);
                if (!scalars.ContainsKey("SchemaVersion") || !scalars.ContainsKey("Nickname")) return false;

                PlayerProfileData p = PlayerProfileData.CreateDefault("LOCAL");
                p.UnlockedCharacters.Clear();
                p.UnlockedWeapons.Clear();
                p.Achievements.Clear();
                p.ClearedFightMaps.Clear();
                p.WeaponUpgradeTiers.Clear();

                p.SchemaVersion = ReadInt(scalars, "SchemaVersion", 1);
                if (p.SchemaVersion <= 0 || p.SchemaVersion > PlayerProfileData.CurrentSchemaVersion) return false;

                p.PlayerId = ReadString(scalars, "PlayerId", "LOCAL");
                p.Nickname = ReadString(scalars, "Nickname", "Warrior");
                p.SelectedCharacter = ReadEnum<CharacterId>(scalars, "SelectedCharacter", CharacterId.Fardin);
                p.LastSelectedMap = ReadEnum<MapId>(scalars, "LastSelectedMap", MapId.Dhaka);
                p.UiLanguage = ReadEnum<GameLanguage>(scalars, "UiLanguage", GameLanguage.Bangla);
                p.VoiceLanguage = ReadEnum<GameLanguage>(scalars, "VoiceLanguage", GameLanguage.Bangla);
                p.VoiceEnabled = ReadBool(scalars, "VoiceEnabled", true);
                p.Muted = ReadBool(scalars, "Muted", false);
                p.MusicVolume = MathHelpers.Clamp(ReadFloat(scalars, "MusicVolume", 0.65f), 0f, 1f);
                p.SfxVolume = MathHelpers.Clamp(ReadFloat(scalars, "SfxVolume", 0.85f), 0f, 1f);
                p.VoiceVolume = MathHelpers.Clamp(ReadFloat(scalars, "VoiceVolume", 0.90f), 0f, 1f);
                p.AmbienceVolume = MathHelpers.Clamp(ReadFloat(scalars, "AmbienceVolume", 0.55f), 0f, 1f);
                p.AimAssist = ReadBool(scalars, "AimAssist", true);
                p.VibrationEnabled = ReadBool(scalars, "VibrationEnabled", true);
                p.TargetFps = ReadInt(scalars, "TargetFps", 60) == 30 ? 30 : 60;
                p.TouchButtonOpacity = MathHelpers.Clamp(ReadFloat(scalars, "TouchButtonOpacity", 0.82f), 0.2f, 1f);
                p.TouchButtonScale = MathHelpers.Clamp(ReadFloat(scalars, "TouchButtonScale", 1.0f), 0.7f, 1.4f);
                p.Level = ReadInt(scalars, "Level", 1);
                if (p.Level < 1) p.Level = 1;
                p.Xp = Math.Max(0, ReadInt(scalars, "Xp", 0));
                p.Coins = Math.Max(0, ReadInt(scalars, "Coins", 0));
                p.TotalKills = Math.Max(0, ReadInt(scalars, "TotalKills", 0));
                p.TotalDeaths = Math.Max(0, ReadInt(scalars, "TotalDeaths", 0));
                p.TotalMatches = Math.Max(0, ReadInt(scalars, "TotalMatches", 0));
                p.TotalWins = Math.Max(0, ReadInt(scalars, "TotalWins", 0));

                ReadStringList(scalars, "UnlockedCharacters", p.UnlockedCharacters);
                ReadStringList(scalars, "UnlockedWeapons", p.UnlockedWeapons);
                ReadStringList(scalars, "Achievements", p.Achievements);
                ReadStringList(scalars, "ClearedFightMaps", p.ClearedFightMaps);
                ReadIntMap(scalars, "WeaponUpgradeTiers", p.WeaponUpgradeTiers);

                if (p.UnlockedCharacters.Count == 0) p.UnlockedCharacters.Add(CharacterId.Fardin.ToString());
                if (p.UnlockedWeapons.Count == 0) p.UnlockedWeapons.Add(WeaponId.Pistol.ToString());

                profile = p;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static Dictionary<string, string> ParseTopLevelEntries(string jsonObj)
        {
            Dictionary<string, string> map = new Dictionary<string, string>();
            int i = 1;
            int end = jsonObj.Length - 1;
            while (i < end)
            {
                while (i < end && (char.IsWhiteSpace(jsonObj[i]) || jsonObj[i] == ',')) i++;
                if (i >= end) break;
                if (jsonObj[i] != '"') throw new FormatException("Expected key quote");
                string key = ReadJsonStringToken(jsonObj, ref i);
                while (i < end && char.IsWhiteSpace(jsonObj[i])) i++;
                if (i >= end || jsonObj[i] != ':') throw new FormatException("Expected colon");
                i++;
                while (i < end && char.IsWhiteSpace(jsonObj[i])) i++;
                int valStart = i;
                if (jsonObj[i] == '"')
                {
                    ReadJsonStringToken(jsonObj, ref i);
                }
                else if (jsonObj[i] == '[' || jsonObj[i] == '{')
                {
                    char open = jsonObj[i];
                    char close = open == '[' ? ']' : '}';
                    int depth = 1;
                    i++;
                    bool inStr = false;
                    while (i < end && depth > 0)
                    {
                        char c = jsonObj[i];
                        if (c == '"' && jsonObj[i - 1] != '\\') inStr = !inStr;
                        else if (!inStr)
                        {
                            if (c == open) depth++;
                            else if (c == close) depth--;
                        }
                        i++;
                    }
                    if (depth != 0) throw new FormatException("Unclosed container");
                }
                else
                {
                    while (i < end && jsonObj[i] != ',' && !char.IsWhiteSpace(jsonObj[i])) i++;
                }
                map[key] = jsonObj.Substring(valStart, i - valStart).Trim();
            }
            return map;
        }

        private static string ReadJsonStringToken(string s, ref int i)
        {
            i++; // opening quote
            StringBuilder sb = new StringBuilder();
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '\\' && i < s.Length)
                {
                    char esc = s[i++];
                    if (esc == '"') sb.Append('"');
                    else if (esc == '\\') sb.Append('\\');
                    else if (esc == 'n') sb.Append('\n');
                    else if (esc == 'r') sb.Append('\r');
                    else if (esc == 't') sb.Append('\t');
                    else sb.Append(esc);
                }
                else if (c == '"')
                {
                    return sb.ToString();
                }
                else
                {
                    sb.Append(c);
                }
            }
            throw new FormatException("Unterminated string");
        }

        private static string ReadString(Dictionary<string, string> m, string key, string def)
        {
            string raw;
            if (!m.TryGetValue(key, out raw) || raw.Length < 2 || raw[0] != '"') return def;
            int idx = 0;
            return ReadJsonStringToken(raw, ref idx);
        }

        private static int ReadInt(Dictionary<string, string> m, string key, int def)
        {
            string raw; int v;
            if (m.TryGetValue(key, out raw) && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
            return def;
        }

        private static float ReadFloat(Dictionary<string, string> m, string key, float def)
        {
            string raw; float v;
            if (m.TryGetValue(key, out raw) && float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && MathHelpers.IsFinite(v)) return v;
            return def;
        }

        private static bool ReadBool(Dictionary<string, string> m, string key, bool def)
        {
            string raw; bool v;
            if (m.TryGetValue(key, out raw) && bool.TryParse(raw, out v)) return v;
            return def;
        }

        private static T ReadEnum<T>(Dictionary<string, string> m, string key, T def) where T : struct
        {
            string s = ReadString(m, key, def.ToString());
            T parsed;
            return Enum.TryParse<T>(s, out parsed) ? parsed : def;
        }

        private static void ReadStringList(Dictionary<string, string> m, string key, List<string> target)
        {
            string raw;
            if (!m.TryGetValue(key, out raw) || !raw.StartsWith("[") || !raw.EndsWith("]")) return;
            int i = 1;
            int end = raw.Length - 1;
            while (i < end)
            {
                while (i < end && (char.IsWhiteSpace(raw[i]) || raw[i] == ',')) i++;
                if (i >= end) break;
                if (raw[i] == '"') target.Add(ReadJsonStringToken(raw, ref i));
                else break;
            }
        }

        private static void ReadIntMap(Dictionary<string, string> m, string key, Dictionary<string, int> target)
        {
            string raw;
            if (!m.TryGetValue(key, out raw) || !raw.StartsWith("{") || !raw.EndsWith("}")) return;
            Dictionary<string, string> inner = ParseTopLevelEntries(raw);
            foreach (KeyValuePair<string, string> kv in inner)
            {
                int v;
                if (int.TryParse(kv.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                {
                    target[kv.Key] = v;
                }
            }
        }

        private static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
        }

        private static void AppendStr(StringBuilder sb, string k, string v, bool comma)
        {
            sb.AppendFormat("  \"{0}\": \"{1}\"{2}\n", k, Escape(v), comma ? "," : "");
        }

        private static void AppendInt(StringBuilder sb, string k, int v, bool comma)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "  \"{0}\": {1}{2}\n", k, v, comma ? "," : "");
        }

        private static void AppendFloat(StringBuilder sb, string k, float v, bool comma)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "  \"{0}\": {1:0.####}{2}\n", k, v, comma ? "," : "");
        }

        private static void AppendBool(StringBuilder sb, string k, bool v, bool comma)
        {
            sb.AppendFormat("  \"{0}\": {1}{2}\n", k, v ? "true" : "false", comma ? "," : "");
        }

        private static void AppendStringList(StringBuilder sb, string k, List<string> list, bool comma)
        {
            sb.AppendFormat("  \"{0}\": [", k);
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.AppendFormat("\"{0}\"", Escape(list[i]));
                }
            }
            sb.AppendFormat("]{0}\n", comma ? "," : "");
        }

        private static void AppendIntMap(StringBuilder sb, string k, Dictionary<string, int> map, bool comma)
        {
            sb.AppendFormat("  \"{0}\": {{", k);
            if (map != null)
            {
                int idx = 0;
                foreach (KeyValuePair<string, int> kv in map)
                {
                    if (idx > 0) sb.Append(", ");
                    sb.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\": {1}", Escape(kv.Key), kv.Value);
                    idx++;
                }
            }
            sb.AppendFormat("}}{0}\n", comma ? "," : "");
        }
    }
}
