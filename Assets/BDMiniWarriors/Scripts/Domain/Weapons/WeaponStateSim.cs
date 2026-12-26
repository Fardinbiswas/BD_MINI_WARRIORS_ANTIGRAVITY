using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Weapons
{
    public sealed class WeaponSlotState
    {
        public WeaponId Id;
        public int AmmoInMag;
        public int ReserveAmmo;
        public int UpgradeTier;
    }

    /// <summary>Per-actor weapon loadout, magazine/reload timers, recoil accumulation, and grenade inventory.</summary>
    public sealed class WeaponLoadoutState
    {
        public const int MaxPrimarySlots = 3;
        public WeaponSlotState[] PrimarySlots = new WeaponSlotState[MaxPrimarySlots];
        public int ActiveSlotIndex;
        public int GrenadeCount = 2;
        public float FireCooldown;
        public float GrenadeCooldown;
        public float ReloadTimer;
        public float RecoilDegrees;
        public float SwitchCooldown;
        public bool OutOfAmmoEventTriggered;

        public WeaponSlotState ActiveSlot
        {
            get { return PrimarySlots[ActiveSlotIndex]; }
        }

        public bool IsReloading
        {
            get { return ReloadTimer > 0f; }
        }

        public void Initialize(WeaponId starterPrimary, WeaponId secondarySidearm)
        {
            PrimarySlots[0] = CreateSlot(starterPrimary == WeaponId.Grenade ? WeaponId.AssaultRifle : starterPrimary);
            PrimarySlots[1] = CreateSlot(secondarySidearm == WeaponId.Grenade ? WeaponId.Pistol : secondarySidearm);
            PrimarySlots[2] = null;
            ActiveSlotIndex = 0;
            GrenadeCount = 2;
            FireCooldown = 0f;
            GrenadeCooldown = 0f;
            ReloadTimer = 0f;
            RecoilDegrees = 0f;
            SwitchCooldown = 0f;
            OutOfAmmoEventTriggered = false;
        }

        public static WeaponSlotState CreateSlot(WeaponId id)
        {
            WeaponSpec spec = WeaponCatalogData.GetById(id);
            return new WeaponSlotState
            {
                Id = id,
                AmmoInMag = spec.MagazineSize,
                ReserveAmmo = spec.StartingReserveAmmo,
                UpgradeTier = 0
            };
        }

        public void Tick(float dt)
        {
            if (FireCooldown > 0f) FireCooldown = MathHelpers.Max(0f, FireCooldown - dt);
            if (GrenadeCooldown > 0f) GrenadeCooldown = MathHelpers.Max(0f, GrenadeCooldown - dt);
            if (SwitchCooldown > 0f) SwitchCooldown = MathHelpers.Max(0f, SwitchCooldown - dt);

            WeaponSlotState slot = ActiveSlot;
            if (slot != null)
            {
                WeaponSpec spec = WeaponCatalogData.GetById(slot.Id);
                RecoilDegrees = MathHelpers.MoveTowards(RecoilDegrees, 0f, spec.RecoilRecoveryPerSec * dt);

                if (ReloadTimer > 0f)
                {
                    ReloadTimer -= dt;
                    if (ReloadTimer <= 0f)
                    {
                        ReloadTimer = 0f;
                        CompleteReload(slot, spec);
                    }
                }
            }
        }

        public bool TrySwitchTo(int index)
        {
            if (index < 0 || index >= MaxPrimarySlots) return false;
            if (index == ActiveSlotIndex || PrimarySlots[index] == null || SwitchCooldown > 0f) return false;
            ActiveSlotIndex = index;
            ReloadTimer = 0f;
            SwitchCooldown = 0.22f;
            OutOfAmmoEventTriggered = false;
            return true;
        }

        public void CycleWeapon(int delta)
        {
            if (delta == 0) return;
            int step = delta > 0 ? 1 : -1;
            int idx = ActiveSlotIndex;
            for (int tries = 0; tries < MaxPrimarySlots; tries++)
            {
                idx = (idx + step + MaxPrimarySlots) % MaxPrimarySlots;
                if (PrimarySlots[idx] != null && idx != ActiveSlotIndex)
                {
                    TrySwitchTo(idx);
                    return;
                }
            }
        }

        public bool TryStartReload()
        {
            WeaponSlotState slot = ActiveSlot;
            if (slot == null || IsReloading) return false;
            WeaponSpec spec = WeaponCatalogData.GetById(slot.Id);
            if (spec.IsThrowable) return false;
            if (slot.AmmoInMag >= spec.MagazineSize || slot.ReserveAmmo <= 0) return false;
            ReloadTimer = spec.ReloadSeconds;
            return true;
        }

        public bool TryConsumeShot(out WeaponSpec spec, out bool justHitEmpty)
        {
            spec = null;
            justHitEmpty = false;
            WeaponSlotState slot = ActiveSlot;
            if (slot == null || IsReloading || FireCooldown > 0f || SwitchCooldown > 0f) return false;

            spec = WeaponCatalogData.GetById(slot.Id);
            if (spec.IsThrowable) return false;

            if (slot.AmmoInMag <= 0)
            {
                if (!OutOfAmmoEventTriggered)
                {
                    OutOfAmmoEventTriggered = true;
                    justHitEmpty = true;
                }
                if (slot.ReserveAmmo > 0)
                {
                    ReloadTimer = spec.ReloadSeconds;
                }
                return false;
            }

            slot.AmmoInMag--;
            FireCooldown = spec.FireIntervalSeconds;
            RecoilDegrees = MathHelpers.Min(12f, RecoilDegrees + spec.RecoilKickDegrees);

            if (slot.AmmoInMag == 0 && slot.ReserveAmmo == 0 && !OutOfAmmoEventTriggered)
            {
                OutOfAmmoEventTriggered = true;
                justHitEmpty = true;
            }
            return true;
        }

        public bool TryConsumeGrenade(out WeaponSpec grenadeSpec)
        {
            grenadeSpec = WeaponCatalogData.GetById(WeaponId.Grenade);
            if (GrenadeCount <= 0 || GrenadeCooldown > 0f) return false;
            GrenadeCount--;
            GrenadeCooldown = grenadeSpec.FireIntervalSeconds;
            return true;
        }

        public void EquipOrRefillWeapon(WeaponId id)
        {
            if (id == WeaponId.Grenade)
            {
                GrenadeCount = MathHelpers.ClampInt(GrenadeCount + 1, 0, GameplayConstants.MaxGrenadesCarried);
                return;
            }

            WeaponSpec spec = WeaponCatalogData.GetById(id);
            for (int i = 0; i < MaxPrimarySlots; i++)
            {
                if (PrimarySlots[i] != null && PrimarySlots[i].Id == id)
                {
                    PrimarySlots[i].ReserveAmmo = MathHelpers.ClampInt(
                        PrimarySlots[i].ReserveAmmo + spec.MagazineSize,
                        0,
                        spec.MaxReserveAmmo);
                    OutOfAmmoEventTriggered = false;
                    return;
                }
            }

            for (int i = 0; i < MaxPrimarySlots; i++)
            {
                if (PrimarySlots[i] == null)
                {
                    PrimarySlots[i] = CreateSlot(id);
                    ActiveSlotIndex = i;
                    ReloadTimer = 0f;
                    OutOfAmmoEventTriggered = false;
                    return;
                }
            }

            // Replace current slot if all three slots are occupied.
            PrimarySlots[ActiveSlotIndex] = CreateSlot(id);
            ReloadTimer = 0f;
            OutOfAmmoEventTriggered = false;
        }

        public void RefillAmmoCrate()
        {
            for (int i = 0; i < MaxPrimarySlots; i++)
            {
                WeaponSlotState slot = PrimarySlots[i];
                if (slot == null) continue;
                WeaponSpec spec = WeaponCatalogData.GetById(slot.Id);
                slot.ReserveAmmo = MathHelpers.ClampInt(slot.ReserveAmmo + spec.MagazineSize * 2, 0, spec.MaxReserveAmmo);
            }
            GrenadeCount = MathHelpers.ClampInt(GrenadeCount + 1, 0, GameplayConstants.MaxGrenadesCarried);
            OutOfAmmoEventTriggered = false;
        }

        private void CompleteReload(WeaponSlotState slot, WeaponSpec spec)
        {
            int needed = spec.MagazineSize - slot.AmmoInMag;
            if (needed <= 0) return;
            int loaded = needed < slot.ReserveAmmo ? needed : slot.ReserveAmmo;
            slot.AmmoInMag += loaded;
            slot.ReserveAmmo -= loaded;
            if (slot.AmmoInMag > 0) OutOfAmmoEventTriggered = false;
        }
    }
}
