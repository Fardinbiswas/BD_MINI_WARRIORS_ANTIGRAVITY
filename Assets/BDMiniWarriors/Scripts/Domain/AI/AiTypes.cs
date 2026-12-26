using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.AI
{
    public enum AiBehaviorState
    {
        Patrol,
        Detect,
        Approach,
        SeekCover,
        Attack,
        Retreat,
        Flank,
        BossBarrage
    }

    public sealed class EnemyArchetypeSpec
    {
        public AiArchetype Archetype;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        public int BaseHealth;
        public float DetectionRange;
        public float PreferredCombatRange;
        public float RetreatHealthFraction;
        public WeaponId PreferredWeapon;
        public bool UsesGrenades;
    }

    public sealed class AiDifficultyProfile
    {
        public AiDifficulty Difficulty;
        public float HealthMultiplier;
        public float ReactionSeconds;
        public float AimErrorDegrees;
        public float FireBurstDutyCycle;
        public float GrenadeChance;
    }

    public static class AiCatalogData
    {
        private static readonly EnemyArchetypeSpec[] _archetypes = new EnemyArchetypeSpec[]
        {
            new EnemyArchetypeSpec { Archetype = AiArchetype.Patrol, DisplayNameEnglish = "Scout Patrol", DisplayNameBangla = "\u099F\u09B9\u09B2 \u09B8\u09CD\u0995\u09BE\u0989\u099F", BaseHealth = 70, DetectionRange = 16f, PreferredCombatRange = 9f, RetreatHealthFraction = 0.25f, PreferredWeapon = WeaponId.Pistol, UsesGrenades = false },
            new EnemyArchetypeSpec { Archetype = AiArchetype.Aggressive, DisplayNameEnglish = "Assault Rusher", DisplayNameBangla = "\u0986\u0995\u09CD\u09B0\u09AE\u09A3\u0995\u09BE\u09B0\u09C0", BaseHealth = 88, DetectionRange = 18f, PreferredCombatRange = 6f, RetreatHealthFraction = 0.12f, PreferredWeapon = WeaponId.Shotgun, UsesGrenades = true },
            new EnemyArchetypeSpec { Archetype = AiArchetype.CoverSeeking, DisplayNameEnglish = "Tactical Guard", DisplayNameBangla = "\u0995\u09CC\u09B6\u09B2\u09C0 \u09AA\u09CD\u09B0\u09B9\u09B0\u09C0", BaseHealth = 92, DetectionRange = 17f, PreferredCombatRange = 11f, RetreatHealthFraction = 0.35f, PreferredWeapon = WeaponId.AssaultRifle, UsesGrenades = true },
            new EnemyArchetypeSpec { Archetype = AiArchetype.LongRange, DisplayNameEnglish = "Rooftop Marksman", DisplayNameBangla = "\u09A6\u09C2\u09B0\u09AA\u09BE\u09B2\u09CD\u09B2\u09BE\u09B0 \u09B6\u09C1\u099F\u09BE\u09B0", BaseHealth = 75, DetectionRange = 26f, PreferredCombatRange = 17f, RetreatHealthFraction = 0.30f, PreferredWeapon = WeaponId.SniperRifle, UsesGrenades = false },
            new EnemyArchetypeSpec { Archetype = AiArchetype.Flanker, DisplayNameEnglish = "Jet Flanker", DisplayNameBangla = "\u099C\u09C7\u099F \u09AB\u09CD\u09B2\u09CD\u09AF\u09BE\u0999\u09CD\u0995\u09BE\u09B0", BaseHealth = 82, DetectionRange = 20f, PreferredCombatRange = 8f, RetreatHealthFraction = 0.25f, PreferredWeapon = WeaponId.AssaultRifle, UsesGrenades = true },
            new EnemyArchetypeSpec { Archetype = AiArchetype.Boss, DisplayNameEnglish = "Arena Commander", DisplayNameBangla = "\u09AE\u09BE\u09A0 \u0995\u09AE\u09BE\u09A8\u09CD\u09A1\u09BE\u09B0", BaseHealth = 240, DetectionRange = 24f, PreferredCombatRange = 10f, RetreatHealthFraction = 0.05f, PreferredWeapon = WeaponId.MachineGun, UsesGrenades = true }
        };

        private static readonly AiDifficultyProfile[] _difficulties = new AiDifficultyProfile[]
        {
            new AiDifficultyProfile { Difficulty = AiDifficulty.Easy, HealthMultiplier = 0.8f, ReactionSeconds = 0.72f, AimErrorDegrees = 10.5f, FireBurstDutyCycle = 0.42f, GrenadeChance = 0.02f },
            new AiDifficultyProfile { Difficulty = AiDifficulty.Normal, HealthMultiplier = 1.0f, ReactionSeconds = 0.44f, AimErrorDegrees = 6.0f, FireBurstDutyCycle = 0.62f, GrenadeChance = 0.06f },
            new AiDifficultyProfile { Difficulty = AiDifficulty.Hard, HealthMultiplier = 1.25f, ReactionSeconds = 0.24f, AimErrorDegrees = 3.2f, FireBurstDutyCycle = 0.78f, GrenadeChance = 0.11f },
            new AiDifficultyProfile { Difficulty = AiDifficulty.Extreme, HealthMultiplier = 1.45f, ReactionSeconds = 0.14f, AimErrorDegrees = 1.6f, FireBurstDutyCycle = 0.90f, GrenadeChance = 0.16f }
        };

        public static EnemyArchetypeSpec GetArchetype(AiArchetype type)
        {
            for (int i = 0; i < _archetypes.Length; i++)
            {
                if (_archetypes[i].Archetype == type) return _archetypes[i];
            }
            return _archetypes[0];
        }

        public static AiDifficultyProfile GetDifficulty(AiDifficulty difficulty)
        {
            for (int i = 0; i < _difficulties.Length; i++)
            {
                if (_difficulties[i].Difficulty == difficulty) return _difficulties[i];
            }
            return _difficulties[1];
        }
    }
}
