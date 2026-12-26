using System;
using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Characters
{
    public sealed class CharacterSpec
    {
        public CharacterId Id;
        public bool IsFemale;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        public string RoleTitleEnglish;
        public string RoleTitleBangla;
        public string DescriptionEnglish;
        public string DescriptionBangla;

        // Distinct silhouette / art pipeline descriptors (original stylized characters).
        public float HeightScale;
        public float ShoulderWidthScale;
        public string HairStyleId;
        public string AccessoryId;
        public string OutfitArchetype;
        public string PrimaryColorHex;
        public string SecondaryColorHex;
        public string AccentColorHex;
        public string SkinToneHex;
        public string HairColorHex;

        // Balanced non-pay-to-win gameplay parameters (tightly normalized around baseline).
        public int MaxHealth;
        public float MoveSpeed;
        public float JumpForce;
        public float JetpackFuelSeconds;
        public WeaponId StarterWeapon;

        // Local offline progression unlock (no paid currencies).
        public bool UnlockedByDefault;
        public int UnlockCoinCost;
        public int UnlockLevelReq;

        public string PortraitResourceKey;
        public string SpriteSheetPrefix;

        /// <summary>Normalized combat utility index used in balance tests (should stay near 1.0).</summary>
        public float ComputeNormalizedPowerIndex()
        {
            float hpTerm = MaxHealth / 100f;
            float spdTerm = MoveSpeed / 6.0f;
            float jmpTerm = JumpForce / 10.4f;
            float jetTerm = JetpackFuelSeconds / 3.0f;
            return (hpTerm * 0.40f) + (spdTerm * 0.25f) + (jmpTerm * 0.15f) + (jetTerm * 0.20f);
        }
    }

    public sealed class AnimationStateSpec
    {
        public CharacterAnimState State;
        public string ClipSuffix;
        public bool Loop;
        public float NominalFps;
        public int FrameCount;
    }

    /// <summary>Authoritative catalog for exactly the nine playable characters of BD MINI WARRIORS.</summary>
    public static class CharacterRosterData
    {
        private static readonly CharacterSpec[] _all = BuildRoster();
        private static readonly AnimationStateSpec[] _requiredAnimStates = BuildAnimStates();

        public static int Count { get { return _all.Length; } }

        public static IList<CharacterSpec> GetAll()
        {
            return _all;
        }

        public static IList<AnimationStateSpec> GetRequiredAnimationStates()
        {
            return _requiredAnimStates;
        }

        public static CharacterSpec GetById(CharacterId id)
        {
            for (int i = 0; i < _all.Length; i++)
            {
                if (_all[i].Id == id) return _all[i];
            }
            return _all[0];
        }

        private static AnimationStateSpec[] BuildAnimStates()
        {
            return new AnimationStateSpec[]
            {
                new AnimationStateSpec { State = CharacterAnimState.Idle, ClipSuffix = "Idle", Loop = true, NominalFps = 8f, FrameCount = 4 },
                new AnimationStateSpec { State = CharacterAnimState.Run, ClipSuffix = "Run", Loop = true, NominalFps = 12f, FrameCount = 6 },
                new AnimationStateSpec { State = CharacterAnimState.Turn, ClipSuffix = "Turn", Loop = false, NominalFps = 14f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Jump, ClipSuffix = "Jump", Loop = false, NominalFps = 10f, FrameCount = 3 },
                new AnimationStateSpec { State = CharacterAnimState.Fall, ClipSuffix = "Fall", Loop = true, NominalFps = 8f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Land, ClipSuffix = "Land", Loop = false, NominalFps = 14f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Aim, ClipSuffix = "Aim", Loop = true, NominalFps = 8f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Shoot, ClipSuffix = "Shoot", Loop = false, NominalFps = 16f, FrameCount = 3 },
                new AnimationStateSpec { State = CharacterAnimState.Reload, ClipSuffix = "Reload", Loop = false, NominalFps = 10f, FrameCount = 4 },
                new AnimationStateSpec { State = CharacterAnimState.JetpackOn, ClipSuffix = "JetpackOn", Loop = true, NominalFps = 14f, FrameCount = 3 },
                new AnimationStateSpec { State = CharacterAnimState.JetpackOff, ClipSuffix = "JetpackOff", Loop = false, NominalFps = 12f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Hurt, ClipSuffix = "Hurt", Loop = false, NominalFps = 14f, FrameCount = 2 },
                new AnimationStateSpec { State = CharacterAnimState.Death, ClipSuffix = "Death", Loop = false, NominalFps = 10f, FrameCount = 4 },
                new AnimationStateSpec { State = CharacterAnimState.Respawn, ClipSuffix = "Respawn", Loop = false, NominalFps = 12f, FrameCount = 3 },
                new AnimationStateSpec { State = CharacterAnimState.Victory, ClipSuffix = "Victory", Loop = true, NominalFps = 10f, FrameCount = 4 }
            };
        }

        private static CharacterSpec[] BuildRoster()
        {
            return new CharacterSpec[]
            {
                // Male (4): Fardin, Nakib, Apurba, Riddhi
                new CharacterSpec
                {
                    Id = CharacterId.Fardin,
                    IsFemale = false,
                    DisplayNameEnglish = "Fardin",
                    DisplayNameBangla = "\u09AB\u09BE\u09B0\u09A6\u09BF\u09A8",
                    RoleTitleEnglish = "Balanced Striker",
                    RoleTitleBangla = "\u09AD\u09BE\u09B0\u09B8\u09BE\u09AE\u09CD\u09AF\u09AA\u09C2\u09B0\u09CD\u09A3 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE",
                    DescriptionEnglish = "All-rounder urban tactician wearing a crimson hooded utility jacket and cargo boots.",
                    DescriptionBangla = "\u09B2\u09BE\u09B2 \u09B9\u09C1\u09A1\u09BF \u099C\u09CD\u09AF\u09BE\u0995\u09C7\u099F \u09AA\u09B0\u09BE \u09B8\u09AC \u09A7\u09B0\u09A8\u09C7\u09B0 \u09B2\u09DC\u09BE\u0987\u09DF\u09C7 \u09A6\u0995\u09CD\u09B7 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 1.02f, ShoulderWidthScale = 1.04f,
                    HairStyleId = "TousledWaves", AccessoryId = "SportWatch", OutfitArchetype = "CrimsonHoodieCargo",
                    PrimaryColorHex = "#C92A2A", SecondaryColorHex = "#1E293B", AccentColorHex = "#F4A261",
                    SkinToneHex = "#C9936D", HairColorHex = "#18181B",
                    MaxHealth = 100, MoveSpeed = 6.0f, JumpForce = 10.4f, JetpackFuelSeconds = 3.0f,
                    StarterWeapon = WeaponId.AssaultRifle, UnlockedByDefault = true, UnlockCoinCost = 0, UnlockLevelReq = 1,
                    PortraitResourceKey = "Portraits/CHR_Fardin_Portrait", SpriteSheetPrefix = "CHR_Fardin"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Nakib,
                    IsFemale = false,
                    DisplayNameEnglish = "Nakib",
                    DisplayNameBangla = "\u09A8\u09BE\u0995\u09BF\u09AC",
                    RoleTitleEnglish = "Aerial Scout",
                    RoleTitleBangla = "\u0986\u0995\u09BE\u09B6 \u09B8\u09CD\u0995\u09BE\u0989\u099F",
                    DescriptionEnglish = "Fast rooftop scout in a river-blue varsity jacket with aviator shades and extended jetpack cells.",
                    DescriptionBangla = "\u09A8\u09C0\u09B2 \u09AD\u09BE\u09B0\u09CD\u09B8\u09BF\u099F\u09BF \u099C\u09CD\u09AF\u09BE\u0995\u09C7\u099F \u0993 \u09B8\u09BE\u09A8\u0997\u09CD\u09B2\u09BE\u09B8 \u09AA\u09B0\u09BE \u09A6\u09CD\u09B0\u09C1\u09A4\u0997\u09A4\u09BF\u09B0 \u09B8\u09CD\u0995\u09BE\u0989\u099F\u0964",
                    HeightScale = 1.00f, ShoulderWidthScale = 0.98f,
                    HairStyleId = "SweptFringe", AccessoryId = "DarkShades", OutfitArchetype = "CobaltVarsityJacket",
                    PrimaryColorHex = "#1D4ED8", SecondaryColorHex = "#E2E8F0", AccentColorHex = "#38BDF8",
                    SkinToneHex = "#C28A65", HairColorHex = "#141418",
                    MaxHealth = 95, MoveSpeed = 6.3f, JumpForce = 10.6f, JetpackFuelSeconds = 3.25f,
                    StarterWeapon = WeaponId.AssaultRifle, UnlockedByDefault = true, UnlockCoinCost = 0, UnlockLevelReq = 1,
                    PortraitResourceKey = "Portraits/CHR_Nakib_Portrait", SpriteSheetPrefix = "CHR_Nakib"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Apurba,
                    IsFemale = false,
                    DisplayNameEnglish = "Apurba",
                    DisplayNameBangla = "\u0985\u09AA\u09C2\u09B0\u09CD\u09AC",
                    RoleTitleEnglish = "Field Recon",
                    RoleTitleBangla = "\u09AE\u09BE\u09A0 \u0997\u09CB\u09DF\u09C7\u09A8\u09CD\u09A6\u09BE",
                    DescriptionEnglish = "Steady observer in olive field attire with angled satchel and reliable cover-to-cover stamina.",
                    DescriptionBangla = "\u099C\u09B2\u09AA\u09BE\u0987 \u09B0\u0999\u09C7\u09B0 \u09AA\u09CB\u09B6\u09BE\u0995\u09C7 \u09A7\u09C8\u09B0\u09CD\u09AF\u09B6\u09C0\u09B2 \u0993 \u09A8\u09BF\u09B0\u09CD\u09AD\u09B0\u09AF\u09CB\u0997\u09CD\u09AF \u09B0\u09BF\u0995\u09A8 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 0.99f, ShoulderWidthScale = 1.02f,
                    HairStyleId = "CurlyCrop", AccessoryId = "CanvasSatchel", OutfitArchetype = "OliveFieldHoodie",
                    PrimaryColorHex = "#4D7C0F", SecondaryColorHex = "#334155", AccentColorHex = "#A3E635",
                    SkinToneHex = "#C68F68", HairColorHex = "#1C1917",
                    MaxHealth = 104, MoveSpeed = 5.9f, JumpForce = 10.3f, JetpackFuelSeconds = 2.95f,
                    StarterWeapon = WeaponId.Pistol, UnlockedByDefault = true, UnlockCoinCost = 0, UnlockLevelReq = 1,
                    PortraitResourceKey = "Portraits/CHR_Apurba_Portrait", SpriteSheetPrefix = "CHR_Apurba"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Riddhi,
                    IsFemale = false,
                    DisplayNameEnglish = "Riddhi",
                    DisplayNameBangla = "\u098B\u09A6\u09CD\u09A7\u09BF",
                    RoleTitleEnglish = "Heavy Anchor",
                    RoleTitleBangla = "\u09B0\u0995\u09CD\u09B7\u09A3 \u09AD\u09BF\u09A4\u09CD\u09A4\u09BF",
                    DescriptionEnglish = "Composed defender in a charcoal-and-olive tactical parka and visor goggles built to hold ledges.",
                    DescriptionBangla = "\u0997\u09BE\u09DD \u09B8\u09AC\u09C1\u099C \u0993 \u0995\u09BE\u09B2\u09CB \u09AA\u09BE\u09B0\u09CD\u0995\u09BE \u09AA\u09B0\u09BE \u09B6\u0995\u09CD\u09A4 \u09B0\u0995\u09CD\u09B7\u09A3\u09B6\u09C0\u09B2 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 1.03f, ShoulderWidthScale = 1.10f,
                    HairStyleId = "ShortSpiked", AccessoryId = "TacticalGoggles", OutfitArchetype = "CharcoalUtilityParka",
                    PrimaryColorHex = "#3F6212", SecondaryColorHex = "#111827", AccentColorHex = "#F59E0B",
                    SkinToneHex = "#B9805C", HairColorHex = "#0F172A",
                    MaxHealth = 108, MoveSpeed = 5.75f, JumpForce = 10.1f, JetpackFuelSeconds = 2.85f,
                    StarterWeapon = WeaponId.Shotgun, UnlockedByDefault = false, UnlockCoinCost = 350, UnlockLevelReq = 2,
                    PortraitResourceKey = "Portraits/CHR_Riddhi_Portrait", SpriteSheetPrefix = "CHR_Riddhi"
                },

                // Female (5): Afifa, Riya, Raka, Sharmila, Arisha
                new CharacterSpec
                {
                    Id = CharacterId.Afifa,
                    IsFemale = true,
                    DisplayNameEnglish = "Afifa",
                    DisplayNameBangla = "\u0986\u09AB\u09BF\u09AB\u09BE",
                    RoleTitleEnglish = "Swift Flanker",
                    RoleTitleBangla = "\u0995\u09CD\u09B7\u09BF\u09AA\u09CD\u09B0 \u09AB\u09CD\u09B2\u09CD\u09AF\u09BE\u0999\u09CD\u0995\u09BE\u09B0",
                    DescriptionEnglish = "Crisp agile runner wearing an ivory-and-cerulean patterned tunic with flowing river-blue scarf.",
                    DescriptionBangla = "\u09B8\u09BE\u09A6\u09BE-\u09A8\u09C0\u09B2 \u0995\u09BE\u09AE\u09BF\u099C \u0993 \u0993\u09DC\u09A8\u09BE \u09AA\u09B0\u09BE \u09A6\u09CD\u09B0\u09C1\u09A4 \u099A\u09B2\u09AE\u09BE\u09A8 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 0.97f, ShoulderWidthScale = 0.92f,
                    HairStyleId = "LongFlowing", AccessoryId = "BlueDupatta", OutfitArchetype = "IvoryBlueKameez",
                    PrimaryColorHex = "#E0F2FE", SecondaryColorHex = "#0369A1", AccentColorHex = "#38BDF8",
                    SkinToneHex = "#D29B75", HairColorHex = "#18181B",
                    MaxHealth = 96, MoveSpeed = 6.25f, JumpForce = 10.6f, JetpackFuelSeconds = 3.2f,
                    StarterWeapon = WeaponId.AssaultRifle, UnlockedByDefault = true, UnlockCoinCost = 0, UnlockLevelReq = 1,
                    PortraitResourceKey = "Portraits/CHR_Afifa_Portrait", SpriteSheetPrefix = "CHR_Afifa"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Riya,
                    IsFemale = true,
                    DisplayNameEnglish = "Riya",
                    DisplayNameBangla = "\u09B0\u09BF\u09DF\u09BE",
                    RoleTitleEnglish = "Sharpshooter",
                    RoleTitleBangla = "\u09A8\u09BF\u0996\u09C1\u0981\u09A4 \u09A8\u09BF\u09B6\u09BE\u09A8\u09BE\u09AC\u09BE\u099C",
                    DescriptionEnglish = "Poised marksman in a magenta-plum embroidered tunic with crisp side-braid and tactical cuff.",
                    DescriptionBangla = "\u09AE\u09CD\u09AF\u09BE\u099C\u09C7\u09A8\u09CD\u099F\u09BE \u09AA\u09CB\u09B6\u09BE\u0995 \u09AA\u09B0\u09BE \u09B8\u09CD\u09A5\u09BF\u09B0 \u0993 \u09A8\u09BF\u0996\u09C1\u0981\u09A4 \u09A8\u09BF\u09B6\u09BE\u09A8\u09BE\u09AC\u09BE\u099C\u0964",
                    HeightScale = 0.96f, ShoulderWidthScale = 0.90f,
                    HairStyleId = "SideWave", AccessoryId = "SilverCuff", OutfitArchetype = "MagentaEmbroideredTunic",
                    PrimaryColorHex = "#BE185D", SecondaryColorHex = "#4C1D95", AccentColorHex = "#F472B6",
                    SkinToneHex = "#CD9772", HairColorHex = "#1A1216",
                    MaxHealth = 98, MoveSpeed = 6.1f, JumpForce = 10.5f, JetpackFuelSeconds = 3.1f,
                    StarterWeapon = WeaponId.SniperRifle, UnlockedByDefault = true, UnlockCoinCost = 0, UnlockLevelReq = 1,
                    PortraitResourceKey = "Portraits/CHR_Riya_Portrait", SpriteSheetPrefix = "CHR_Riya"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Raka,
                    IsFemale = true,
                    DisplayNameEnglish = "Raka",
                    DisplayNameBangla = "\u09B0\u09BE\u0995\u09BE",
                    RoleTitleEnglish = "Tech Strategist",
                    RoleTitleBangla = "\u0995\u09CC\u09B6\u09B2\u0997\u09A4 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE",
                    DescriptionEnglish = "Analytical specialist in deep-violet patterned tunic with round spectacles and calibrated jet thrusters.",
                    DescriptionBangla = "\u099A\u09B6\u09AE\u09BE \u0993 \u09AC\u09C7\u0997\u09C1\u09A8\u09BF \u09AA\u09CB\u09B6\u09BE\u0995\u09C7 \u09AC\u09C1\u09A6\u09CD\u09A7\u09BF\u09A6\u09C0\u09AA\u09CD\u09A4 \u0995\u09CC\u09B6\u09B2\u09C0 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 0.95f, ShoulderWidthScale = 0.91f,
                    HairStyleId = "ShoulderLayered", AccessoryId = "RoundGlasses", OutfitArchetype = "RoyalVioletTunic",
                    PrimaryColorHex = "#6D28D9", SecondaryColorHex = "#1E1B4B", AccentColorHex = "#FBBF24",
                    SkinToneHex = "#C8916B", HairColorHex = "#111827",
                    MaxHealth = 99, MoveSpeed = 6.0f, JumpForce = 10.45f, JetpackFuelSeconds = 3.25f,
                    StarterWeapon = WeaponId.Pistol, UnlockedByDefault = false, UnlockCoinCost = 300, UnlockLevelReq = 2,
                    PortraitResourceKey = "Portraits/CHR_Raka_Portrait", SpriteSheetPrefix = "CHR_Raka"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Sharmila,
                    IsFemale = true,
                    DisplayNameEnglish = "Sharmila",
                    DisplayNameBangla = "\u09B6\u09B0\u09CD\u09AE\u09BF\u09B2\u09BE",
                    RoleTitleEnglish = "Vanguard Runner",
                    RoleTitleBangla = "\u0985\u0997\u09CD\u09B0\u09B8\u09BE\u09B0\u09BF \u09B0\u09BE\u09A8\u09BE\u09B0",
                    DescriptionEnglish = "Dynamic striker in a saffron-gold short kurti and charcoal utility scarf built for bold rooftop dives.",
                    DescriptionBangla = "\u09B8\u09CB\u09A8\u09BE\u09B2\u09BF \u09B9\u09B2\u09C1\u09A6 \u09AA\u09CB\u09B6\u09BE\u0995 \u0993 \u0995\u09BE\u09B2\u09CB \u09B8\u09CD\u0995\u09BE\u09B0\u09CD\u09AB \u09AA\u09B0\u09BE \u09B8\u09BE\u09B9\u09B8\u09C0 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 0.96f, ShoulderWidthScale = 0.93f,
                    HairStyleId = "HalfUpPonytail", AccessoryId = "CharcoalScarf", OutfitArchetype = "SaffronKurtiCargo",
                    PrimaryColorHex = "#D97706", SecondaryColorHex = "#1F2937", AccentColorHex = "#FEF08A",
                    SkinToneHex = "#C48D67", HairColorHex = "#18181B",
                    MaxHealth = 102, MoveSpeed = 6.15f, JumpForce = 10.55f, JetpackFuelSeconds = 2.95f,
                    StarterWeapon = WeaponId.Shotgun, UnlockedByDefault = false, UnlockCoinCost = 400, UnlockLevelReq = 3,
                    PortraitResourceKey = "Portraits/CHR_Sharmila_Portrait", SpriteSheetPrefix = "CHR_Sharmila"
                },
                new CharacterSpec
                {
                    Id = CharacterId.Arisha,
                    IsFemale = true,
                    DisplayNameEnglish = "Arisha",
                    DisplayNameBangla = "\u0986\u09B0\u09BF\u09B6\u09BE",
                    RoleTitleEnglish = "Ranger Specialist",
                    RoleTitleBangla = "\u09B0\u09C7\u099E\u09CD\u099C\u09BE\u09B0 \u09AC\u09BF\u09B6\u09C7\u09B7\u099C\u09CD\u099E",
                    DescriptionEnglish = "Resilient woodland ranger in leaf-green utility tunic, high ponytail, and sturdy pack built for long rounds.",
                    DescriptionBangla = "\u09B8\u09AC\u09C1\u099C \u09B0\u09C7\u099E\u09CD\u099C\u09BE\u09B0 \u09AA\u09CB\u09B6\u09BE\u0995 \u0993 \u09AC\u09CD\u09AF\u09BE\u0995\u09AA\u09CD\u09AF\u09BE\u0995 \u09AA\u09B0\u09BE \u09A6\u0995\u09CD\u09B7 \u09AF\u09CB\u09A6\u09CD\u09A7\u09BE\u0964",
                    HeightScale = 0.96f, ShoulderWidthScale = 0.92f,
                    HairStyleId = "HighPonytail", AccessoryId = "RangerPack", OutfitArchetype = "LeafGreenRangerTunic",
                    PrimaryColorHex = "#15803D", SecondaryColorHex = "#292524", AccentColorHex = "#86EFAC",
                    SkinToneHex = "#C9926C", HairColorHex = "#1C1917",
                    MaxHealth = 105, MoveSpeed = 5.95f, JumpForce = 10.35f, JetpackFuelSeconds = 3.05f,
                    StarterWeapon = WeaponId.MachineGun, UnlockedByDefault = false, UnlockCoinCost = 450, UnlockLevelReq = 3,
                    PortraitResourceKey = "Portraits/CHR_Arisha_Portrait", SpriteSheetPrefix = "CHR_Arisha"
                }
            };
        }
    }
}
