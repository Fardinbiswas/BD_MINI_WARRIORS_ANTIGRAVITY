using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Progression
{
    public sealed class PlayerProfileData
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion = CurrentSchemaVersion;
        public string PlayerId = "LOCAL_DEFAULT";
        public string Nickname = "Warrior";
        public CharacterId SelectedCharacter = CharacterId.Fardin;
        public MapId LastSelectedMap = MapId.Dhaka;
        public GameLanguage UiLanguage = GameLanguage.Bangla;
        public GameLanguage VoiceLanguage = GameLanguage.Bangla;
        public bool VoiceEnabled = true;
        public bool Muted = false;
        public float MusicVolume = 0.65f;
        public float SfxVolume = 0.85f;
        public float VoiceVolume = 0.90f;
        public float AmbienceVolume = 0.55f;
        public bool AimAssist = true;
        public bool VibrationEnabled = true;
        public int TargetFps = 60;
        public float TouchButtonOpacity = 0.82f;
        public float TouchButtonScale = 1.0f;

        public int Level = 1;
        public int Xp = 0;
        public int Coins = 150;
        public int TotalKills = 0;
        public int TotalDeaths = 0;
        public int TotalMatches = 0;
        public int TotalWins = 0;

        public List<string> UnlockedCharacters = new List<string>();
        public List<string> UnlockedWeapons = new List<string>();
        public Dictionary<string, int> WeaponUpgradeTiers = new Dictionary<string, int>();
        public List<string> Achievements = new List<string>();
        public List<string> ClearedFightMaps = new List<string>();

        public static PlayerProfileData CreateDefault(string playerId)
        {
            PlayerProfileData p = new PlayerProfileData();
            p.PlayerId = string.IsNullOrEmpty(playerId) ? "LOCAL_WARRIOR" : playerId;
            p.UnlockedCharacters.Add(CharacterId.Fardin.ToString());
            p.UnlockedCharacters.Add(CharacterId.Nakib.ToString());
            p.UnlockedCharacters.Add(CharacterId.Apurba.ToString());
            p.UnlockedCharacters.Add(CharacterId.Afifa.ToString());
            p.UnlockedCharacters.Add(CharacterId.Riya.ToString());
            p.UnlockedWeapons.Add(WeaponId.Pistol.ToString());
            p.UnlockedWeapons.Add(WeaponId.AssaultRifle.ToString());
            p.UnlockedWeapons.Add(WeaponId.Shotgun.ToString());
            p.UnlockedWeapons.Add(WeaponId.Grenade.ToString());
            return p;
        }
    }

    public static class ProgressionService
    {
        public static int XpRequiredForNextLevel(int level)
        {
            int safe = level < 1 ? 1 : level;
            return 200 + (safe - 1) * 120;
        }

        public static void ApplyMatchRewards(
            PlayerProfileData profile,
            int xpEarned,
            int coinsEarned,
            int kills,
            int deaths,
            bool won,
            MapId mapId,
            GameMode mode)
        {
            if (profile == null) return;
            profile.Xp += xpEarned > 0 ? xpEarned : 0;
            profile.Coins += coinsEarned > 0 ? coinsEarned : 0;
            profile.TotalKills += kills > 0 ? kills : 0;
            profile.TotalDeaths += deaths > 0 ? deaths : 0;
            profile.TotalMatches++;
            if (won) profile.TotalWins++;

            while (profile.Xp >= XpRequiredForNextLevel(profile.Level))
            {
                profile.Xp -= XpRequiredForNextLevel(profile.Level);
                profile.Level++;
                profile.Coins += 75;
            }

            if (won && mode == GameMode.OfflineFight)
            {
                string mapKey = mapId.ToString();
                if (!profile.ClearedFightMaps.Contains(mapKey))
                {
                    profile.ClearedFightMaps.Add(mapKey);
                }
            }

            EvaluateAchievements(profile);
        }

        public static bool TryUnlockCharacter(PlayerProfileData profile, CharacterId id, int coinCost, int levelReq)
        {
            string key = id.ToString();
            if (profile.UnlockedCharacters.Contains(key)) return true;
            if (profile.Level < levelReq || profile.Coins < coinCost) return false;
            profile.Coins -= coinCost;
            profile.UnlockedCharacters.Add(key);
            return true;
        }

        public static bool TryUnlockWeapon(PlayerProfileData profile, WeaponId id, int coinCost)
        {
            string key = id.ToString();
            if (profile.UnlockedWeapons.Contains(key)) return true;
            if (profile.Coins < coinCost) return false;
            profile.Coins -= coinCost;
            profile.UnlockedWeapons.Add(key);
            return true;
        }

        public static bool TryUpgradeWeapon(PlayerProfileData profile, WeaponId id, int maxTier, int upgradeCost)
        {
            string key = id.ToString();
            if (!profile.UnlockedWeapons.Contains(key)) return false;
            int current = 0;
            profile.WeaponUpgradeTiers.TryGetValue(key, out current);
            if (current >= maxTier || profile.Coins < upgradeCost) return false;
            profile.Coins -= upgradeCost;
            profile.WeaponUpgradeTiers[key] = current + 1;
            return true;
        }

        private static void EvaluateAchievements(PlayerProfileData profile)
        {
            GrantIfMissing(profile, "ach_first_match", profile.TotalMatches >= 1);
            GrantIfMissing(profile, "ach_first_win", profile.TotalWins >= 1);
            GrantIfMissing(profile, "ach_10_kills", profile.TotalKills >= 10);
            GrantIfMissing(profile, "ach_50_kills", profile.TotalKills >= 50);
            GrantIfMissing(profile, "ach_all_8_maps", profile.ClearedFightMaps.Count >= 8);
            GrantIfMissing(profile, "ach_level_5", profile.Level >= 5);
        }

        private static void GrantIfMissing(PlayerProfileData profile, string key, bool condition)
        {
            if (condition && !profile.Achievements.Contains(key))
            {
                profile.Achievements.Add(key);
            }
        }
    }
}
