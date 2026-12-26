using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Weapons
{
    public sealed class WeaponSpec
    {
        public WeaponId Id;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        public ProjectileKind ProjectileKind;
        public int DamagePerProjectile;
        public int PelletsPerShot;
        public float FireIntervalSeconds;
        public float ReloadSeconds;
        public int MagazineSize;
        public int StartingReserveAmmo;
        public int MaxReserveAmmo;
        public float ProjectileSpeed;
        public float MaxRangeMeters;
        public float SpreadDegrees;
        public float RecoilKickDegrees;
        public float RecoilRecoveryPerSec;
        public float BlastRadius;      // Used by Grenade
        public float FuseSeconds;      // Used by Grenade
        public bool IsAutomatic;
        public bool IsThrowable;
        public string SpriteResourceKey;
        public string FireSfxKey;
        public string ReloadSfxKey;
        public bool UnlockedByDefault;
        public int UnlockCoinCost;
        public int MaxUpgradeTier;
        public float DamagePerUpgradeTierPct;
    }

    /// <summary>Generic original weapon balance specs for all six required weapon categories.</summary>
    public static class WeaponCatalogData
    {
        private static readonly WeaponSpec[] _all = BuildWeapons();

        public static int Count { get { return _all.Length; } }

        public static IList<WeaponSpec> GetAll() { return _all; }

        public static WeaponSpec GetById(WeaponId id)
        {
            for (int i = 0; i < _all.Length; i++)
            {
                if (_all[i].Id == id) return _all[i];
            }
            return _all[0];
        }

        public static int ComputeEffectiveDamage(WeaponSpec spec, int upgradeTier)
        {
            int tier = MathHelpers.ClampInt(upgradeTier, 0, spec.MaxUpgradeTier);
            float mult = 1f + tier * (spec.DamagePerUpgradeTierPct / 100f);
            int val = (int)(spec.DamagePerProjectile * mult + 0.5f);
            return val < 1 ? 1 : val;
        }

        private static WeaponSpec[] BuildWeapons()
        {
            return new WeaponSpec[]
            {
                new WeaponSpec
                {
                    Id = WeaponId.Pistol,
                    DisplayNameEnglish = "Sidearm Pistol",
                    DisplayNameBangla = "\u09B8\u09BE\u0987\u09A1\u0986\u09B0\u09CD\u09AE \u09AA\u09BF\u09B8\u09CD\u09A4\u09B2",
                    ProjectileKind = ProjectileKind.StandardBullet,
                    DamagePerProjectile = 16,
                    PelletsPerShot = 1,
                    FireIntervalSeconds = 0.24f,
                    ReloadSeconds = 1.15f,
                    MagazineSize = 12,
                    StartingReserveAmmo = 72,
                    MaxReserveAmmo = 120,
                    ProjectileSpeed = 24f,
                    MaxRangeMeters = 20f,
                    SpreadDegrees = 1.5f,
                    RecoilKickDegrees = 1.2f,
                    RecoilRecoveryPerSec = 9.0f,
                    BlastRadius = 0f,
                    FuseSeconds = 0f,
                    IsAutomatic = false,
                    IsThrowable = false,
                    SpriteResourceKey = "Weapons/WPN_Pistol",
                    FireSfxKey = "SFX_Weapon_Pistol_Fire",
                    ReloadSfxKey = "SFX_Weapon_Reload",
                    UnlockedByDefault = true,
                    UnlockCoinCost = 0,
                    MaxUpgradeTier = 3,
                    DamagePerUpgradeTierPct = 4f
                },
                new WeaponSpec
                {
                    Id = WeaponId.AssaultRifle,
                    DisplayNameEnglish = "Assault Rifle",
                    DisplayNameBangla = "\u0985\u09CD\u09AF\u09BE\u09B8\u09B2\u09CD\u099F \u09B0\u09BE\u0987\u09AB\u09C7\u09B2",
                    ProjectileKind = ProjectileKind.StandardBullet,
                    DamagePerProjectile = 15,
                    PelletsPerShot = 1,
                    FireIntervalSeconds = 0.12f,
                    ReloadSeconds = 1.6f,
                    MagazineSize = 30,
                    StartingReserveAmmo = 120,
                    MaxReserveAmmo = 210,
                    ProjectileSpeed = 29f,
                    MaxRangeMeters = 26f,
                    SpreadDegrees = 2.6f,
                    RecoilKickDegrees = 1.8f,
                    RecoilRecoveryPerSec = 10.5f,
                    BlastRadius = 0f,
                    FuseSeconds = 0f,
                    IsAutomatic = true,
                    IsThrowable = false,
                    SpriteResourceKey = "Weapons/WPN_AssaultRifle",
                    FireSfxKey = "SFX_Weapon_Rifle_Fire",
                    ReloadSfxKey = "SFX_Weapon_Reload",
                    UnlockedByDefault = true,
                    UnlockCoinCost = 0,
                    MaxUpgradeTier = 3,
                    DamagePerUpgradeTierPct = 4f
                },
                new WeaponSpec
                {
                    Id = WeaponId.Shotgun,
                    DisplayNameEnglish = "Scatter Shotgun",
                    DisplayNameBangla = "\u09B6\u099F\u0997\u09BE\u09A8",
                    ProjectileKind = ProjectileKind.PelletSpread,
                    DamagePerProjectile = 12,
                    PelletsPerShot = 6,
                    FireIntervalSeconds = 0.68f,
                    ReloadSeconds = 1.95f,
                    MagazineSize = 6,
                    StartingReserveAmmo = 30,
                    MaxReserveAmmo = 54,
                    ProjectileSpeed = 22f,
                    MaxRangeMeters = 10.5f,
                    SpreadDegrees = 14.0f,
                    RecoilKickDegrees = 5.0f,
                    RecoilRecoveryPerSec = 8.0f,
                    BlastRadius = 0f,
                    FuseSeconds = 0f,
                    IsAutomatic = false,
                    IsThrowable = false,
                    SpriteResourceKey = "Weapons/WPN_Shotgun",
                    FireSfxKey = "SFX_Weapon_Shotgun_Fire",
                    ReloadSfxKey = "SFX_Weapon_Reload",
                    UnlockedByDefault = true,
                    UnlockCoinCost = 0,
                    MaxUpgradeTier = 3,
                    DamagePerUpgradeTierPct = 4f
                },
                new WeaponSpec
                {
                    Id = WeaponId.SniperRifle,
                    DisplayNameEnglish = "Marksman Sniper",
                    DisplayNameBangla = "\u09B8\u09CD\u09A8\u09BE\u0987\u09AA\u09BE\u09B0 \u09B0\u09BE\u0987\u09AB\u09C7\u09B2",
                    ProjectileKind = ProjectileKind.HighVelocityRound,
                    DamagePerProjectile = 68,
                    PelletsPerShot = 1,
                    FireIntervalSeconds = 1.15f,
                    ReloadSeconds = 2.2f,
                    MagazineSize = 5,
                    StartingReserveAmmo = 20,
                    MaxReserveAmmo = 40,
                    ProjectileSpeed = 48f,
                    MaxRangeMeters = 42f,
                    SpreadDegrees = 0.35f,
                    RecoilKickDegrees = 6.5f,
                    RecoilRecoveryPerSec = 7.0f,
                    BlastRadius = 0f,
                    FuseSeconds = 0f,
                    IsAutomatic = false,
                    IsThrowable = false,
                    SpriteResourceKey = "Weapons/WPN_SniperRifle",
                    FireSfxKey = "SFX_Weapon_Sniper_Fire",
                    ReloadSfxKey = "SFX_Weapon_Reload",
                    UnlockedByDefault = false,
                    UnlockCoinCost = 350,
                    MaxUpgradeTier = 3,
                    DamagePerUpgradeTierPct = 3f
                },
                new WeaponSpec
                {
                    Id = WeaponId.MachineGun,
                    DisplayNameEnglish = "Heavy Machine Gun",
                    DisplayNameBangla = "\u09AE\u09C7\u09B6\u09BF\u09A8 \u0997\u09BE\u09A8",
                    ProjectileKind = ProjectileKind.StandardBullet,
                    DamagePerProjectile = 13,
                    PelletsPerShot = 1,
                    FireIntervalSeconds = 0.085f,
                    ReloadSeconds = 2.75f,
                    MagazineSize = 60,
                    StartingReserveAmmo = 180,
                    MaxReserveAmmo = 300,
                    ProjectileSpeed = 27f,
                    MaxRangeMeters = 24f,
                    SpreadDegrees = 4.6f,
                    RecoilKickDegrees = 2.2f,
                    RecoilRecoveryPerSec = 7.5f,
                    BlastRadius = 0f,
                    FuseSeconds = 0f,
                    IsAutomatic = true,
                    IsThrowable = false,
                    SpriteResourceKey = "Weapons/WPN_MachineGun",
                    FireSfxKey = "SFX_Weapon_MG_Fire",
                    ReloadSfxKey = "SFX_Weapon_Reload",
                    UnlockedByDefault = false,
                    UnlockCoinCost = 500,
                    MaxUpgradeTier = 3,
                    DamagePerUpgradeTierPct = 3f
                },
                new WeaponSpec
                {
                    Id = WeaponId.Grenade,
                    DisplayNameEnglish = "Frag Grenade",
                    DisplayNameBangla = "\u0997\u09CD\u09B0\u09C7\u09A8\u09C7\u09A1",
                    ProjectileKind = ProjectileKind.ExplosiveGrenade,
                    DamagePerProjectile = 78,
                    PelletsPerShot = 1,
                    FireIntervalSeconds = 1.25f,
                    ReloadSeconds = 0f,
                    MagazineSize = 1,
                    StartingReserveAmmo = 2,
                    MaxReserveAmmo = GameplayConstants.MaxGrenadesCarried,
                    ProjectileSpeed = 14.5f,
                    MaxRangeMeters = 18f,
                    SpreadDegrees = 0f,
                    RecoilKickDegrees = 0f,
                    RecoilRecoveryPerSec = 10f,
                    BlastRadius = 4.2f,
                    FuseSeconds = 2.1f,
                    IsAutomatic = false,
                    IsThrowable = true,
                    SpriteResourceKey = "Weapons/WPN_Grenade",
                    FireSfxKey = "SFX_Grenade_Throw",
                    ReloadSfxKey = "SFX_Grenade_Explosion",
                    UnlockedByDefault = true,
                    UnlockCoinCost = 0,
                    MaxUpgradeTier = 2,
                    DamagePerUpgradeTierPct = 5f
                }
            };
        }
    }
}
