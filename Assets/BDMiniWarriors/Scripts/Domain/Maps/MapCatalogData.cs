using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Maps
{
    /// <summary>Eight genuinely distinct Bangladesh arena layouts with landmarks, hazards, interactables, spawns, and pickups.</summary>
    public static class MapCatalogData
    {
        private static readonly MapSpec[] _all = BuildMaps();

        public static int Count { get { return _all.Length; } }
        public static IList<MapSpec> GetAll() { return _all; }

        public static MapSpec GetById(MapId id)
        {
            for (int i = 0; i < _all.Length; i++)
            {
                if (_all[i].Id == id) return _all[i];
            }
            return _all[0];
        }

        private static MapPlatform P(string id, float x, float y, float w, float h, PlatformKind kind, string surface)
        {
            return new MapPlatform { Id = id, Bounds = new RectF(x, y, w, h), Kind = kind, SurfaceTag = surface };
        }

        private static MapLandmark L(string id, string en, string bn, float x, float y, float w, float h, string key)
        {
            return new MapLandmark { Id = id, LabelEnglish = en, LabelBangla = bn, Position = new Vec2(x, y), Size = new Vec2(w, h), PropKey = key };
        }

        private static MapSpawnPoint S(string id, float x, float y, TeamId team, bool isEnemy)
        {
            return new MapSpawnPoint { Id = id, Position = new Vec2(x, y), PreferredTeam = team, IsEnemySpawn = isEnemy };
        }

        private static MapPickupPoint K(string id, float x, float y, PickupKind kind, WeaponId weapon, float respawn)
        {
            return new MapPickupPoint { Id = id, Position = new Vec2(x, y), Kind = kind, WeaponId = weapon, RespawnSeconds = respawn };
        }

        private static MapSpec[] BuildMaps()
        {
            return new MapSpec[]
            {
                BuildDhaka(),
                BuildFaridpur(),
                BuildRajbari(),
                BuildRangamati(),
                BuildGazipur(),
                BuildChittagong(),
                BuildRangpur(),
                BuildNoakhali()
            };
        }

        // 1. DHAKA — dense Old/New Dhaka rooftops, water tanks, billboards, overhead cables, launch-terminal skyline
        private static MapSpec BuildDhaka()
        {
            return new MapSpec
            {
                Id = MapId.Dhaka,
                DisplayNameEnglish = "Dhaka",
                DisplayNameBangla = "\u09A2\u09BE\u0995\u09BE",
                EnvironmentBriefEnglish = "Multi-height Dhaka rooftops with water tanks, overhead cables, billboards, narrow stair rooms, and Buriganga launch skyline.",
                EnvironmentBriefBangla = "\u09AC\u09B9\u09C1\u09B8\u09CD\u09A4\u09B0\u09C0\u09DF \u09A2\u09BE\u0995\u09BE\u09B0 \u099B\u09BE\u09A6, \u09AA\u09BE\u09A8\u09BF\u09B0 \u099F\u09CD\u09AF\u09BE\u0999\u09CD\u0995, \u09AC\u09BF\u09B2\u09AC\u09CB\u09B0\u09CD\u09A1, \u0986\u0995\u09BE\u09B6\u09C7 \u09A4\u09BE\u09B0 \u0993 \u09AC\u09C1\u09DC\u09BF\u0997\u0999\u09CD\u0997\u09BE \u09B2\u099E\u09CD\u099A \u099F\u09BE\u09B0\u09CD\u09AE\u09BF\u09A8\u09BE\u09B2 \u09A6\u09C3\u09B6\u09CD\u09AF\u09AA\u099F\u0964",
                WorldBounds = new RectF(0f, 0f, 44f, 18f),
                RecommendedAiCount = 5,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#1E2A5E", SkyMidHex = "#6B4E8A", SkyHorizonHex = "#F4A261",
                    AmbientTintHex = "#FFE3C2",
                    FarParallaxKey = "Maps/Dhaka/MAP_Dhaka_BG_Far",
                    MidParallaxKey = "Maps/Dhaka/MAP_Dhaka_BG_Mid",
                    AmbienceAudioKey = "AMB_Dhaka_UrbanDusk",
                    WeatherKind = "ClearDusk"
                },
                Platforms = new MapPlatform[]
                {
                    P("dhk_alley_floor", 0f, 0f, 44f, 1.4f, PlatformKind.Solid, "Concrete"),
                    P("dhk_roof_w_low", 1.5f, 3.8f, 9.5f, 0.8f, PlatformKind.Solid, "Concrete"),
                    P("dhk_roof_w_high", 2.0f, 7.0f, 6.2f, 0.8f, PlatformKind.OneWay, "Concrete"),
                    P("dhk_stair_room_w", 9.0f, 5.4f, 4.5f, 0.6f, PlatformKind.OneWay, "Concrete"),
                    P("dhk_billboard_catwalk", 13.5f, 7.6f, 6.0f, 0.5f, PlatformKind.OneWay, "Steel"),
                    P("dhk_mid_bldg_base", 16.5f, 3.8f, 11.0f, 1.0f, PlatformKind.Solid, "Concrete"),
                    P("dhk_mid_room_top", 19.0f, 6.5f, 6.0f, 0.7f, PlatformKind.OneWay, "Concrete"),
                    P("dhk_water_tower_top", 20.5f, 10.6f, 3.6f, 0.55f, PlatformKind.OneWay, "Steel"),
                    P("dhk_cable_bridge", 25.0f, 8.2f, 6.5f, 0.45f, PlatformKind.OneWay, "Steel"),
                    P("dhk_roof_e_low", 32.0f, 3.8f, 10.5f, 0.8f, PlatformKind.Solid, "Concrete"),
                    P("dhk_roof_e_mid", 31.0f, 6.9f, 6.5f, 0.6f, PlatformKind.OneWay, "Concrete"),
                    P("dhk_roof_e_high", 36.2f, 9.4f, 5.5f, 0.6f, PlatformKind.OneWay, "Concrete")
                },
                Landmarks = new MapLandmark[]
                {
                    L("dhk_water_tank", "Overhead Water Tank", "\u099B\u09BE\u09A6\u09C7\u09B0 \u09AA\u09BE\u09A8\u09BF\u09B0 \u099F\u09CD\u09AF\u09BE\u0999\u09CD\u0995", 22.3f, 11.15f, 3.2f, 2.8f, "Prop_WaterTank"),
                    L("dhk_billboard", "Neon Dhaka Billboard", "\u09AC\u09BF\u09B2\u09AC\u09CB\u09B0\u09CD\u09A1", 16.5f, 8.1f, 5.4f, 2.2f, "Prop_Billboard"),
                    L("dhk_rooftop_room", "Stairwell Penthouse", "\u099B\u09BE\u09A6\u09C7\u09B0 \u09B8\u09BF\u0981\u09DC\u09BF\u0998\u09B0", 22.0f, 4.8f, 5.0f, 1.8f, "Prop_StairRoom"),
                    L("dhk_launch_skyline", "Buriganga River Skyline", "\u09AC\u09C1\u09DC\u09BF\u0997\u0999\u09CD\u0997\u09BE \u09B8\u09CD\u0995\u09BE\u0987\u09B2\u09BE\u0987\u09A8", 35.0f, 12.0f, 10f, 4f, "Prop_Skyline")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "dhk_wire_spark", Bounds = new RectF(11.4f, 1.4f, 2.6f, 0.7f), DamagePerTick = 8, TickIntervalSec = 0.8f, HazardType = "Electrified" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "dhk_drum_mid", Kind = InteractableKind.ExplosiveDrum, Bounds = new RectF(21.6f, 4.8f, 0.9f, 1.2f), Health = 40, BlastRadius = 4.0f, BlastDamage = 65 },
                    new MapInteractable { Id = "dhk_drum_east", Kind = InteractableKind.ExplosiveDrum, Bounds = new RectF(35.0f, 4.6f, 0.9f, 1.2f), Health = 40, BlastRadius = 4.0f, BlastDamage = 65 },
                    new MapInteractable { Id = "dhk_cable_bounce", Kind = InteractableKind.JumpPad, Bounds = new RectF(14.0f, 1.4f, 1.8f, 0.45f), ForceVector = new Vec2(0f, 13.8f) },
                    new MapInteractable { Id = "dhk_cover_west", Kind = InteractableKind.DestructibleCover, Bounds = new RectF(7.2f, 4.6f, 1.1f, 1.1f), Health = 70 }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("dhk_sp1", 3.5f, 4.6f, TeamId.Alpha, false),
                    S("dhk_sp2", 6.2f, 1.4f, TeamId.Alpha, false),
                    S("dhk_sp3", 39.5f, 4.6f, TeamId.Bravo, true),
                    S("dhk_sp4", 38.2f, 10.0f, TeamId.Bravo, true),
                    S("dhk_sp5", 22.0f, 7.2f, TeamId.Alpha, false),
                    S("dhk_sp6", 33.8f, 7.5f, TeamId.Bravo, true),
                    S("dhk_sp7", 17.5f, 1.4f, TeamId.None, true),
                    S("dhk_sp8", 29.5f, 1.4f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("dhk_pk_sniper", 22.2f, 11.6f, PickupKind.WeaponDrop, WeaponId.SniperRifle, 16f),
                    K("dhk_pk_mg", 16.5f, 8.6f, PickupKind.WeaponDrop, WeaponId.MachineGun, 18f),
                    K("dhk_pk_hp_w", 5.0f, 8.1f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("dhk_pk_ammo_mid", 22.0f, 1.9f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("dhk_pk_jet_e", 38.5f, 10.5f, PickupKind.JetpackCell, WeaponId.Pistol, 14f),
                    K("dhk_pk_shotgun", 33.0f, 4.9f, PickupKind.WeaponDrop, WeaponId.Shotgun, 14f)
                }
            };
        }

        // 2. FARIDPUR — paddy edges, village courtyards, railway crossing, ponds/canals, raised rural paths
        private static MapSpec BuildFaridpur()
        {
            return new MapSpec
            {
                Id = MapId.Faridpur,
                DisplayNameEnglish = "Faridpur",
                DisplayNameBangla = "\u09AB\u09B0\u09BF\u09A6\u09AA\u09C1\u09B0",
                EnvironmentBriefEnglish = "Open paddy-field sightlines broken by tin-roofed village huts, pond bridge, and a raised railway crossing embankment.",
                EnvironmentBriefBangla = "\u09A7\u09BE\u09A8\u0996\u09C7\u09A4, \u0997\u09CD\u09B0\u09BE\u09AE\u09C7\u09B0 \u0989\u09A0\u09BE\u09A8, \u09AA\u09C1\u0995\u09C1\u09B0\u09AA\u09BE\u09DC\u09C7\u09B0 \u09B8\u09BE\u0981\u0995\u09CB \u098F\u09AC\u0982 \u0989\u0981\u099A\u09C1 \u09B0\u09C7\u09B2\u09B2\u09BE\u0987\u09A8 \u0995\u09CD\u09B0\u09B8\u09BF\u0982\u0964",
                WorldBounds = new RectF(0f, 0f, 48f, 16f),
                RecommendedAiCount = 4,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#2563EB", SkyMidHex = "#60A5FA", SkyHorizonHex = "#FEF3C7",
                    AmbientTintHex = "#FFFBEB",
                    FarParallaxKey = "Maps/Faridpur/MAP_Faridpur_BG_Far",
                    MidParallaxKey = "Maps/Faridpur/MAP_Faridpur_BG_Mid",
                    AmbienceAudioKey = "AMB_Faridpur_RuralFields",
                    WeatherKind = "MonsoonClouds"
                },
                Platforms = new MapPlatform[]
                {
                    P("frd_ground_w", 0f, 0f, 17.5f, 1.5f, PlatformKind.Solid, "Earth"),
                    P("frd_canal_bridge", 17.5f, 1.6f, 8.0f, 0.55f, PlatformKind.Solid, "Wood"),
                    P("frd_ground_e", 25.5f, 0f, 22.5f, 1.5f, PlatformKind.Solid, "Earth"),
                    P("frd_hut_w", 3.2f, 3.8f, 6.2f, 0.7f, PlatformKind.OneWay, "TinRoof"),
                    P("frd_embankment_mid", 12.0f, 3.4f, 6.0f, 0.8f, PlatformKind.Solid, "Earth"),
                    P("frd_rail_overpass", 19.0f, 5.2f, 11.0f, 0.65f, PlatformKind.OneWay, "Steel"),
                    P("frd_signal_post", 28.0f, 7.8f, 3.6f, 0.55f, PlatformKind.OneWay, "Wood"),
                    P("frd_hut_e", 34.0f, 3.9f, 7.2f, 0.7f, PlatformKind.OneWay, "TinRoof"),
                    P("frd_hay_loft", 39.5f, 6.8f, 5.0f, 0.55f, PlatformKind.OneWay, "Wood")
                },
                Landmarks = new MapLandmark[]
                {
                    L("frd_rail_gate", "Railway Crossing Gate", "\u09B0\u09C7\u09B2\u0995\u09CD\u09B0\u09B8\u09BF\u0982 \u0997\u09C7\u099F", 24.5f, 5.85f, 4.5f, 3.0f, "Prop_RailGate"),
                    L("frd_village_hut", "Tin-Roof Courtyard Home", "\u099F\u09BF\u09A8\u09C7\u09B0 \u099B\u09BE\u09A6\u09C7\u09B0 \u0997\u09CD\u09B0\u09BE\u09AE\u09C7\u09B0 \u09AC\u09BE\u09DC\u09BF", 6.3f, 1.5f, 6.0f, 2.5f, "Prop_VillageHut"),
                    L("frd_bamboo_bridge", "Canal Footbridge", "\u0996\u09BE\u09B2\u09C7\u09B0 \u09B8\u09BE\u0981\u0995\u09CB", 21.5f, 2.15f, 8.0f, 1.2f, "Prop_Footbridge")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "frd_canal_water", Bounds = new RectF(17.5f, 0f, 8.0f, 0.9f), DamagePerTick = 6, TickIntervalSec = 0.7f, HazardType = "DeepWater" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "frd_rail_cart", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(14.5f, 6.6f, 3.2f, 0.45f), TravelOffset = new Vec2(9.5f, 0f), CycleSeconds = 6.0f },
                    new MapInteractable { Id = "frd_hay_cover", Kind = InteractableKind.DestructibleCover, Bounds = new RectF(11.0f, 1.5f, 1.3f, 1.2f), Health = 55 }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("frd_sp1", 2.5f, 1.5f, TeamId.Alpha, false),
                    S("frd_sp2", 6.0f, 4.5f, TeamId.Alpha, false),
                    S("frd_sp3", 14.5f, 4.2f, TeamId.Alpha, false),
                    S("frd_sp4", 44.5f, 1.5f, TeamId.Bravo, true),
                    S("frd_sp5", 37.5f, 4.6f, TeamId.Bravo, true),
                    S("frd_sp6", 42.0f, 7.35f, TeamId.Bravo, true),
                    S("frd_sp7", 23.0f, 5.85f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("frd_pk_sniper", 29.8f, 8.8f, PickupKind.WeaponDrop, WeaponId.SniperRifle, 16f),
                    K("frd_pk_hp", 21.5f, 2.7f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("frd_pk_ammo", 15.0f, 4.7f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 12f),
                    K("frd_pk_shotgun", 36.8f, 4.9f, PickupKind.WeaponDrop, WeaponId.Shotgun, 14f),
                    K("frd_pk_jet", 4.5f, 4.9f, PickupKind.JetpackCell, WeaponId.Pistol, 14f)
                }
            };
        }

        // 3. RAJBARI — Padma river chars, ferry/launch ghat, embankments, moored boats, ferry decks
        private static MapSpec BuildRajbari()
        {
            return new MapSpec
            {
                Id = MapId.Rajbari,
                DisplayNameEnglish = "Rajbari",
                DisplayNameBangla = "\u09B0\u09BE\u099C\u09AC\u09BE\u09DC\u09C0",
                EnvironmentBriefEnglish = "Padma river sandbar chars, sloped ferry ghat embankments, country boats, and multi-deck launch platforms over open water.",
                EnvironmentBriefBangla = "\u09AA\u09A6\u09CD\u09AE\u09BE\u09B0 \u099A\u09B0, \u09AB\u09C7\u09B0\u09BF \u0998\u09BE\u099F, \u09A8\u09A6\u09C0 \u09AC\u09BE\u0981\u09A7, \u09A8\u09CC\u0995\u09BE \u098F\u09AC\u0982 \u09A6\u09CB\u09A4\u09B2\u09BE \u09B2\u099E\u09CD\u099A \u09A1\u09C7\u0995\u09C7\u09B0 \u09B2\u09DC\u09BE\u0987\u0964",
                WorldBounds = new RectF(0f, 0f, 46f, 17f),
                RecommendedAiCount = 5,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#0E7490", SkyMidHex = "#67E8F9", SkyHorizonHex = "#FDE68A",
                    AmbientTintHex = "#E0F2FE",
                    FarParallaxKey = "Maps/Rajbari/MAP_Rajbari_BG_Far",
                    MidParallaxKey = "Maps/Rajbari/MAP_Rajbari_BG_Mid",
                    AmbienceAudioKey = "AMB_Rajbari_PadmaRiver",
                    WeatherKind = "RiverMist"
                },
                Platforms = new MapPlatform[]
                {
                    P("rjb_char_west", 0f, 0f, 11.5f, 1.8f, PlatformKind.Solid, "Earth"),
                    P("rjb_ghat_step", 10.5f, 2.8f, 5.2f, 0.7f, PlatformKind.Solid, "Concrete"),
                    P("rjb_boat_west", 13.0f, 1.5f, 4.5f, 0.6f, PlatformKind.OneWay, "Boat"),
                    P("rjb_ferry_lower", 18.5f, 2.6f, 11.5f, 0.75f, PlatformKind.Solid, "Steel"),
                    P("rjb_ferry_mid", 19.5f, 5.4f, 9.5f, 0.65f, PlatformKind.OneWay, "Steel"),
                    P("rjb_ferry_bridge", 22.0f, 8.2f, 4.8f, 0.6f, PlatformKind.OneWay, "Steel"),
                    P("rjb_boat_east", 31.5f, 1.8f, 4.8f, 0.6f, PlatformKind.OneWay, "Boat"),
                    P("rjb_char_east", 35.5f, 0f, 10.5f, 2.0f, PlatformKind.Solid, "Earth"),
                    P("rjb_embank_ramp_e", 38.0f, 4.4f, 6.2f, 0.7f, PlatformKind.OneWay, "Concrete")
                },
                Landmarks = new MapLandmark[]
                {
                    L("rjb_ferry", "Padma Double-Deck Launch", "\u09AA\u09A6\u09CD\u09AE\u09BE\u09B0 \u09A6\u09CB\u09A4\u09B2\u09BE \u09B2\u099E\u09CD\u099A", 24.2f, 3.35f, 11.5f, 5.4f, "Prop_LaunchFerry"),
                    L("rjb_ghat_sign", "Ferry Ghat Terminal", "\u09AB\u09C7\u09B0\u09BF \u0998\u09BE\u099F", 12.2f, 3.5f, 3.6f, 2.4f, "Prop_GhatBooth"),
                    L("rjb_country_boat", "Moored Country Boats", "\u09AC\u09BE\u0981\u09A7\u09BE \u09A8\u09CC\u0995\u09BE", 33.9f, 2.4f, 4.8f, 1.5f, "Prop_CountryBoat")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "rjb_padma_river", Bounds = new RectF(11.5f, 0f, 24.0f, 0.85f), DamagePerTick = 10, TickIntervalSec = 0.6f, HazardType = "DeepWater" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "rjb_ferry_shuttle", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(13.5f, 6.4f, 3.2f, 0.45f), TravelOffset = new Vec2(16.0f, 0f), CycleSeconds = 7.5f },
                    new MapInteractable { Id = "rjb_drum_deck", Kind = InteractableKind.ExplosiveDrum, Bounds = new RectF(26.5f, 3.35f, 0.9f, 1.2f), Health = 40, BlastRadius = 3.8f, BlastDamage = 60 }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("rjb_sp1", 3.0f, 1.8f, TeamId.Alpha, false),
                    S("rjb_sp2", 8.2f, 1.8f, TeamId.Alpha, false),
                    S("rjb_sp3", 12.6f, 3.5f, TeamId.Alpha, false),
                    S("rjb_sp4", 42.5f, 2.0f, TeamId.Bravo, true),
                    S("rjb_sp5", 41.0f, 5.1f, TeamId.Bravo, true),
                    S("rjb_sp6", 24.4f, 8.8f, TeamId.Bravo, true),
                    S("rjb_sp7", 20.5f, 3.35f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("rjb_pk_mg", 24.4f, 9.3f, PickupKind.WeaponDrop, WeaponId.MachineGun, 17f),
                    K("rjb_pk_hp_mid", 24.0f, 6.5f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("rjb_pk_jet_w", 14.8f, 2.6f, PickupKind.JetpackCell, WeaponId.Pistol, 13f),
                    K("rjb_pk_ammo_e", 33.9f, 2.9f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("rjb_pk_gren", 40.5f, 5.6f, PickupKind.WeaponDrop, WeaponId.Grenade, 15f)
                }
            };
        }

        // 4. RANGAMATI — Kaptai Lake, layered green hills, wooden jetties, hillside homes, bridges, vertical routes
        private static MapSpec BuildRangamati()
        {
            return new MapSpec
            {
                Id = MapId.Rangamati,
                DisplayNameEnglish = "Rangamati",
                DisplayNameBangla = "\u09B0\u09BE\u0999\u09BE\u09AE\u09BE\u099F\u09BF",
                EnvironmentBriefEnglish = "Kaptai Lake wooden jetties, steep layered hillside homes, high suspension bridge, and vertical lookout ledges.",
                EnvironmentBriefBangla = "\u0995\u09BE\u09AA\u09CD\u09A4\u09BE\u0987 \u09B9\u09CD\u09B0\u09A6, \u0995\u09BE\u09A0\u09C7\u09B0 \u099C\u09C7\u099F\u09BF, \u09AA\u09BE\u09B9\u09BE\u09DC\u09BF \u0998\u09B0, \u099D\u09C1\u09B2\u09A8\u09CD\u09A4 \u09B8\u09C7\u09A4\u09C1 \u0993 \u0989\u09B2\u09CD\u09B2\u09AE\u09CD\u09AC \u099F\u09BF\u09B2\u09BE\u0964",
                WorldBounds = new RectF(0f, 0f, 42f, 22f),
                RecommendedAiCount = 5,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#0F766E", SkyMidHex = "#5EEAD4", SkyHorizonHex = "#CCFBF1",
                    AmbientTintHex = "#ECFEFF",
                    FarParallaxKey = "Maps/Rangamati/MAP_Rangamati_BG_Far",
                    MidParallaxKey = "Maps/Rangamati/MAP_Rangamati_BG_Mid",
                    AmbienceAudioKey = "AMB_Rangamati_LakeHills",
                    WeatherKind = "HighlandMist"
                },
                Platforms = new MapPlatform[]
                {
                    P("rgm_shore_w", 0f, 0f, 10.5f, 2.0f, PlatformKind.Solid, "Earth"),
                    P("rgm_jetty_mid", 10.5f, 1.8f, 21.0f, 0.55f, PlatformKind.Solid, "Wood"),
                    P("rgm_shore_e", 31.5f, 0f, 10.5f, 2.0f, PlatformKind.Solid, "Earth"),
                    P("rgm_hill_w1", 2.0f, 5.0f, 7.5f, 0.8f, PlatformKind.OneWay, "Wood"),
                    P("rgm_hill_w2", 3.5f, 8.8f, 6.2f, 0.8f, PlatformKind.OneWay, "Wood"),
                    P("rgm_hill_w_peak", 1.5f, 13.0f, 6.0f, 0.7f, PlatformKind.OneWay, "Earth"),
                    P("rgm_suspension_bridge", 10.5f, 10.4f, 21.0f, 0.5f, PlatformKind.OneWay, "Wood"),
                    P("rgm_lookout_center", 18.2f, 14.5f, 5.6f, 0.6f, PlatformKind.OneWay, "Wood"),
                    P("rgm_hill_e1", 32.5f, 5.2f, 7.5f, 0.8f, PlatformKind.OneWay, "Wood"),
                    P("rgm_hill_e2", 32.0f, 9.0f, 6.5f, 0.8f, PlatformKind.OneWay, "Wood"),
                    P("rgm_hill_e_peak", 34.5f, 13.2f, 6.0f, 0.7f, PlatformKind.OneWay, "Earth")
                },
                Landmarks = new MapLandmark[]
                {
                    L("rgm_bridge", "Hanging Lake Bridge", "\u099D\u09C1\u09B2\u09A8\u09CD\u09A4 \u09B8\u09C7\u09A4\u09C1", 21.0f, 10.9f, 21.0f, 2.4f, "Prop_HangingBridge"),
                    L("rgm_stilt_house", "Hillside Stilt Home", "\u09AA\u09BE\u09B9\u09BE\u09DC\u09BF \u09AE\u09BE\u099A\u09BE\u0998\u09B0", 5.5f, 5.8f, 4.8f, 2.6f, "Prop_StiltHouse"),
                    L("rgm_wooden_jetty", "Kaptai Wooden Jetty", "\u0995\u09BE\u09AA\u09CD\u09A4\u09BE\u0987 \u0995\u09BE\u09A0\u09C7\u09B0 \u099C\u09C7\u099F\u09BF", 21.0f, 2.35f, 16.0f, 1.4f, "Prop_WoodJetty")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "rgm_lake_deep", Bounds = new RectF(10.5f, 0f, 21.0f, 0.8f), DamagePerTick = 8, TickIntervalSec = 0.75f, HazardType = "DeepWater" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "rgm_hill_lift_w", Kind = InteractableKind.JumpPad, Bounds = new RectF(12.0f, 2.35f, 2.0f, 0.45f), ForceVector = new Vec2(0f, 16.0f) },
                    new MapInteractable { Id = "rgm_hill_lift_e", Kind = InteractableKind.JumpPad, Bounds = new RectF(28.0f, 2.35f, 2.0f, 0.45f), ForceVector = new Vec2(0f, 16.0f) },
                    new MapInteractable { Id = "rgm_breeze_up", Kind = InteractableKind.WindGustZone, Bounds = new RectF(19.0f, 10.9f, 4.0f, 3.6f), ForceVector = new Vec2(0f, 12.0f) }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("rgm_sp1", 4.0f, 2.0f, TeamId.Alpha, false),
                    S("rgm_sp2", 6.2f, 5.8f, TeamId.Alpha, false),
                    S("rgm_sp3", 4.2f, 13.7f, TeamId.Alpha, false),
                    S("rgm_sp4", 37.5f, 2.0f, TeamId.Bravo, true),
                    S("rgm_sp5", 35.8f, 6.0f, TeamId.Bravo, true),
                    S("rgm_sp6", 37.2f, 13.9f, TeamId.Bravo, true),
                    S("rgm_sp7", 21.0f, 2.35f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("rgm_pk_sniper", 21.0f, 15.6f, PickupKind.WeaponDrop, WeaponId.SniperRifle, 16f),
                    K("rgm_pk_jet_c", 21.0f, 11.4f, PickupKind.JetpackCell, WeaponId.Pistol, 12f),
                    K("rgm_pk_hp_w", 4.5f, 9.9f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("rgm_pk_ammo_e", 35.0f, 10.1f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("rgm_pk_rifle", 16.0f, 3.1f, PickupKind.WeaponDrop, WeaponId.AssaultRifle, 14f)
                }
            };
        }

        // 5. GAZIPUR — industrial sheds, factory yard, warehouse, steel catwalks, conveyor belt, forest fringe
        private static MapSpec BuildGazipur()
        {
            return new MapSpec
            {
                Id = MapId.Gazipur,
                DisplayNameEnglish = "Gazipur",
                DisplayNameBangla = "\u0997\u09BE\u099C\u09C0\u09AA\u09C1\u09B0",
                EnvironmentBriefEnglish = "Factory yard with industrial sheds, interior warehouse catwalks, moving conveyor belt, service road, and forest fringe.",
                EnvironmentBriefBangla = "\u09B6\u09BF\u09B2\u09CD\u09AA \u09B6\u09C7\u09A1, \u0997\u09C1\u09A6\u09BE\u09AE\u0998\u09B0, \u0995\u09A8\u09AD\u09C7\u09DF\u09B0 \u09AC\u09C7\u09B2\u09CD\u099F, \u09B8\u09BE\u09B0\u09CD\u09AD\u09BF\u09B8 \u09B0\u09CB\u09A1 \u0993 \u099C\u0999\u09CD\u0997\u09B2\u09C7\u09B0 \u09AA\u09CD\u09B0\u09BE\u09A8\u09CD\u09A4\u0964",
                WorldBounds = new RectF(0f, 0f, 46f, 17f),
                RecommendedAiCount = 5,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#334155", SkyMidHex = "#64748B", SkyHorizonHex = "#CBD5E1",
                    AmbientTintHex = "#E2E8F0",
                    FarParallaxKey = "Maps/Gazipur/MAP_Gazipur_BG_Far",
                    MidParallaxKey = "Maps/Gazipur/MAP_Gazipur_BG_Mid",
                    AmbienceAudioKey = "AMB_Gazipur_IndustrialYard",
                    WeatherKind = "Overcast"
                },
                Platforms = new MapPlatform[]
                {
                    P("gzp_road_floor", 0f, 0f, 46f, 1.4f, PlatformKind.Solid, "Concrete"),
                    P("gzp_forest_ridge", 0.5f, 3.6f, 7.0f, 0.8f, PlatformKind.OneWay, "Earth"),
                    P("gzp_shed_w_roof", 8.5f, 5.4f, 10.5f, 0.7f, PlatformKind.Solid, "Steel"),
                    P("gzp_conveyor_deck", 16.0f, 2.8f, 14.0f, 0.6f, PlatformKind.Solid, "Steel"),
                    P("gzp_catwalk_mid", 19.5f, 8.6f, 7.5f, 0.5f, PlatformKind.OneWay, "Steel"),
                    P("gzp_warehouse_mid", 29.0f, 5.2f, 10.0f, 0.7f, PlatformKind.Solid, "Steel"),
                    P("gzp_warehouse_roof", 30.0f, 9.2f, 8.0f, 0.6f, PlatformKind.OneWay, "Steel"),
                    P("gzp_loading_bay", 39.5f, 3.8f, 5.8f, 0.7f, PlatformKind.OneWay, "Concrete")
                },
                Landmarks = new MapLandmark[]
                {
                    L("gzp_factory_shed", "Industrial Shed Complex", "\u0995\u09BE\u09B0\u0996\u09BE\u09A8\u09BE\u09B0 \u09B6\u09C7\u09A1", 13.7f, 1.4f, 10.5f, 4.0f, "Prop_FactoryShed"),
                    L("gzp_chimney", "Brick Factory Chimney", "\u0987\u099F\u09C7\u09B0 \u099A\u09BF\u09AE\u09A8\u09BF", 23.0f, 1.4f, 2.0f, 12.0f, "Prop_Chimney"),
                    L("gzp_warehouse", "Distribution Warehouse", "\u0997\u09C1\u09A6\u09BE\u09AE\u0998\u09B0", 34.0f, 1.4f, 10.0f, 4.2f, "Prop_Warehouse")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "gzp_steam_mid", Bounds = new RectF(22.0f, 1.4f, 2.2f, 1.2f), DamagePerTick = 9, TickIntervalSec = 0.7f, HazardType = "Steam" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "gzp_conveyor", Kind = InteractableKind.ConveyorBelt, Bounds = new RectF(16.0f, 3.4f, 14.0f, 0.5f), ForceVector = new Vec2(3.6f, 0f) },
                    new MapInteractable { Id = "gzp_crane_lift", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(22.0f, 6.2f, 3.4f, 0.45f), TravelOffset = new Vec2(0f, 4.5f), CycleSeconds = 5.0f },
                    new MapInteractable { Id = "gzp_drum_1", Kind = InteractableKind.ExplosiveDrum, Bounds = new RectF(12.2f, 6.1f, 0.9f, 1.2f), Health = 40, BlastRadius = 4.0f, BlastDamage = 65 },
                    new MapInteractable { Id = "gzp_steam_vent", Kind = InteractableKind.SteamHazardVent, Bounds = new RectF(22.0f, 1.4f, 2.2f, 1.4f), CycleSeconds = 4.0f }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("gzp_sp1", 3.0f, 1.4f, TeamId.Alpha, false),
                    S("gzp_sp2", 4.5f, 4.4f, TeamId.Alpha, false),
                    S("gzp_sp3", 10.5f, 6.1f, TeamId.Alpha, false),
                    S("gzp_sp4", 42.5f, 1.4f, TeamId.Bravo, true),
                    S("gzp_sp5", 42.5f, 4.5f, TeamId.Bravo, true),
                    S("gzp_sp6", 34.0f, 9.8f, TeamId.Bravo, true),
                    S("gzp_sp7", 23.0f, 9.1f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("gzp_pk_mg", 23.2f, 9.6f, PickupKind.WeaponDrop, WeaponId.MachineGun, 18f),
                    K("gzp_pk_shotgun", 13.5f, 2.2f, PickupKind.WeaponDrop, WeaponId.Shotgun, 14f),
                    K("gzp_pk_hp", 34.0f, 6.3f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("gzp_pk_ammo", 25.0f, 3.9f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("gzp_pk_gren", 41.5f, 5.0f, PickupKind.WeaponDrop, WeaponId.Grenade, 15f)
                }
            };
        }

        // 6. CHITTAGONG — cargo port, stacked containers, crane silhouettes, ship deck, coastal hills
        private static MapSpec BuildChittagong()
        {
            return new MapSpec
            {
                Id = MapId.Chittagong,
                DisplayNameEnglish = "Chittagong",
                DisplayNameBangla = "\u099A\u099F\u09CD\u099F\u0997\u09CD\u09B0\u09BE\u09AE",
                EnvironmentBriefEnglish = "Cargo port maze of stacked shipping containers, elevated gantry cranes, moored cargo ship deck, and coastal hills beyond.",
                EnvironmentBriefBangla = "\u0995\u09A8\u09CD\u099F\u09C7\u0987\u09A8\u09BE\u09B0 \u09B8\u09CD\u09A4\u09C2\u09AA, \u0995\u09CD\u09B0\u09C7\u09A8 \u09AA\u09CD\u09B2\u09CD\u09AF\u09BE\u099F\u09AB\u09B0\u09CD\u09AE, \u09AC\u09A8\u09CD\u09A6\u09B0\u09C7\u09B0 \u099C\u09BE\u09B9\u09BE\u099C\u09C7\u09B0 \u09A1\u09C7\u0995 \u098F\u09AC\u0982 \u0989\u09AA\u0995\u09C2\u09B2\u09C0\u09DF \u09AA\u09BE\u09B9\u09BE\u09DC\u0964",
                WorldBounds = new RectF(0f, 0f, 48f, 19f),
                RecommendedAiCount = 6,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#1E3A8A", SkyMidHex = "#3B82F6", SkyHorizonHex = "#FDBA74",
                    AmbientTintHex = "#FEF3C7",
                    FarParallaxKey = "Maps/Chittagong/MAP_Chittagong_BG_Far",
                    MidParallaxKey = "Maps/Chittagong/MAP_Chittagong_BG_Mid",
                    AmbienceAudioKey = "AMB_Chittagong_CargoPort",
                    WeatherKind = "MaritimeSun"
                },
                Platforms = new MapPlatform[]
                {
                    P("ctg_quay_floor", 0f, 0f, 32f, 1.5f, PlatformKind.Solid, "Concrete"),
                    P("ctg_ship_hull", 32.5f, 1.2f, 15.5f, 1.1f, PlatformKind.Solid, "Steel"),
                    P("ctg_container_a1", 2.0f, 3.8f, 6.0f, 0.8f, PlatformKind.Solid, "Container"),
                    P("ctg_container_a2", 4.0f, 6.8f, 5.8f, 0.8f, PlatformKind.OneWay, "Container"),
                    P("ctg_container_b1", 11.0f, 3.8f, 6.5f, 0.8f, PlatformKind.Solid, "Container"),
                    P("ctg_container_b2", 12.0f, 6.9f, 5.5f, 0.8f, PlatformKind.OneWay, "Container"),
                    P("ctg_crane_beam", 15.0f, 11.2f, 14.0f, 0.6f, PlatformKind.OneWay, "Steel"),
                    P("ctg_container_c1", 21.0f, 3.9f, 6.2f, 0.8f, PlatformKind.Solid, "Container"),
                    P("ctg_ship_deck2", 34.5f, 4.8f, 11.5f, 0.7f, PlatformKind.OneWay, "Steel"),
                    P("ctg_ship_bridge", 39.5f, 8.6f, 6.0f, 0.7f, PlatformKind.OneWay, "Steel")
                },
                Landmarks = new MapLandmark[]
                {
                    L("ctg_gantry_crane", "Red Port Gantry Crane", "\u09AC\u09A8\u09CD\u09A6\u09B0\u09C7\u09B0 \u0997\u09CD\u09AF\u09BE\u09A8\u09CD\u099F\u09CD\u09B0\u09BF \u0995\u09CD\u09B0\u09C7\u09A8", 22.0f, 11.8f, 14.0f, 6.5f, "Prop_GantryCrane"),
                    L("ctg_container_stack", "Stacked Cargo Containers", "\u09AA\u09A3\u09CD\u09AF\u09AC\u09BE\u09B9\u09C0 \u0995\u09A8\u09CD\u099F\u09C7\u0987\u09A8\u09BE\u09B0", 14.2f, 1.5f, 6.5f, 5.4f, "Prop_ContainerStack"),
                    L("ctg_cargo_ship", "Container Cargo Ship", "\u0995\u09BE\u09B0\u09CD\u0997\u09CB \u099C\u09BE\u09B9\u09BE\u099C", 40.2f, 2.3f, 15.0f, 6.3f, "Prop_CargoShip")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "ctg_harbor_gap", Bounds = new RectF(31.8f, 0f, 1.0f, 0.9f), DamagePerTick = 8, TickIntervalSec = 0.7f, HazardType = "DeepWater" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "ctg_crane_hook", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(18.0f, 7.6f, 3.6f, 0.5f), TravelOffset = new Vec2(12.5f, 0f), CycleSeconds = 6.5f },
                    new MapInteractable { Id = "ctg_drum_quay", Kind = InteractableKind.ExplosiveDrum, Bounds = new RectF(24.2f, 4.7f, 0.9f, 1.2f), Health = 40, BlastRadius = 4.2f, BlastDamage = 68 },
                    new MapInteractable { Id = "ctg_steam_ship", Kind = InteractableKind.SteamHazardVent, Bounds = new RectF(35.0f, 2.3f, 1.8f, 1.2f), CycleSeconds = 3.6f }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("ctg_sp1", 3.5f, 1.5f, TeamId.Alpha, false),
                    S("ctg_sp2", 6.5f, 7.6f, TeamId.Alpha, false),
                    S("ctg_sp3", 14.0f, 4.6f, TeamId.Alpha, false),
                    S("ctg_sp4", 44.0f, 2.3f, TeamId.Bravo, true),
                    S("ctg_sp5", 42.2f, 9.3f, TeamId.Bravo, true),
                    S("ctg_sp6", 36.5f, 5.5f, TeamId.Bravo, true),
                    S("ctg_sp7", 22.0f, 11.8f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("ctg_pk_sniper", 22.0f, 12.2f, PickupKind.WeaponDrop, WeaponId.SniperRifle, 16f),
                    K("ctg_pk_mg", 42.5f, 9.8f, PickupKind.WeaponDrop, WeaponId.MachineGun, 18f),
                    K("ctg_pk_hp", 14.0f, 8.2f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("ctg_pk_ammo", 24.0f, 2.0f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("ctg_pk_shotgun", 38.0f, 5.8f, PickupKind.WeaponDrop, WeaponId.Shotgun, 14f)
                }
            };
        }

        // 7. RANGPUR — crop plots, rural bazaar stalls, irrigation channels, farm equipment, broad sightlines
        private static MapSpec BuildRangpur()
        {
            return new MapSpec
            {
                Id = MapId.Rangpur,
                DisplayNameEnglish = "Rangpur",
                DisplayNameBangla = "\u09B0\u0982\u09AA\u09C1\u09B0",
                EnvironmentBriefEnglish = "Sunlit northern agricultural plots, bustling rural bazaar awnings, irrigation channels, and wide low-cover sightlines.",
                EnvironmentBriefBangla = "\u09AB\u09B8\u09B2\u09BF \u099C\u09AE\u09BF, \u0997\u09CD\u09B0\u09BE\u09AE\u09CD\u09AF \u09AC\u09BE\u099C\u09BE\u09B0, \u09B8\u09C7\u099A \u09A8\u09BE\u09B2\u09BE, \u0995\u09C3\u09B7\u09BF \u09AF\u09A8\u09CD\u09A4\u09CD\u09B0 \u0993 \u09AC\u09BF\u09B8\u09CD\u09A4\u09C3\u09A4 \u0996\u09CB\u09B2\u09BE \u09AE\u09BE\u09A0\u0964",
                WorldBounds = new RectF(0f, 0f, 50f, 15f),
                RecommendedAiCount = 4,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#0284C7", SkyMidHex = "#7DD3FC", SkyHorizonHex = "#FDE68A",
                    AmbientTintHex = "#FFF7ED",
                    FarParallaxKey = "Maps/Rangpur/MAP_Rangpur_BG_Far",
                    MidParallaxKey = "Maps/Rangpur/MAP_Rangpur_BG_Mid",
                    AmbienceAudioKey = "AMB_Rangpur_OpenPlains",
                    WeatherKind = "CrispPlain"
                },
                Platforms = new MapPlatform[]
                {
                    P("rnp_field_w", 0f, 0f, 14.5f, 1.4f, PlatformKind.Solid, "Earth"),
                    P("rnp_culvert_1", 14.5f, 1.4f, 4.0f, 0.5f, PlatformKind.Solid, "Concrete"),
                    P("rnp_bazaar_mid", 18.5f, 0f, 13.0f, 1.4f, PlatformKind.Solid, "Earth"),
                    P("rnp_culvert_2", 31.5f, 1.4f, 4.0f, 0.5f, PlatformKind.Solid, "Concrete"),
                    P("rnp_field_e", 35.5f, 0f, 14.5f, 1.4f, PlatformKind.Solid, "Earth"),
                    P("rnp_shed_w", 5.5f, 3.6f, 6.2f, 0.6f, PlatformKind.OneWay, "TinRoof"),
                    P("rnp_stall_left", 19.5f, 3.5f, 4.5f, 0.5f, PlatformKind.OneWay, "Wood"),
                    P("rnp_stall_right", 26.0f, 3.5f, 4.5f, 0.5f, PlatformKind.OneWay, "Wood"),
                    P("rnp_bazaar_arch", 21.8f, 6.4f, 6.4f, 0.55f, PlatformKind.OneWay, "TinRoof"),
                    P("rnp_barn_e", 38.5f, 3.8f, 6.8f, 0.6f, PlatformKind.OneWay, "TinRoof")
                },
                Landmarks = new MapLandmark[]
                {
                    L("rnp_bazaar", "Rural Haat Bazaar Stalls", "\u0997\u09CD\u09B0\u09BE\u09AE\u09C7\u09B0 \u09B9\u09BE\u099F\u09AC\u09BE\u099C\u09BE\u09B0", 25.0f, 1.4f, 11.5f, 5.2f, "Prop_BazaarStalls"),
                    L("rnp_tractor", "Green Farm Tractor", "\u0995\u09C3\u09B7\u09BF \u099F\u09CD\u09B0\u09CD\u09AF\u09BE\u0995\u09CD\u099F\u09B0", 8.5f, 1.4f, 3.6f, 2.0f, "Prop_Tractor"),
                    L("rnp_irrigation", "Irrigation Pump Culvert", "\u09B8\u09C7\u099A \u0995\u09BE\u09B2\u09AD\u09BE\u09B0\u09CD\u099F", 33.5f, 1.9f, 4.0f, 1.2f, "Prop_Irrigation")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "rnp_channel_w", Bounds = new RectF(14.5f, 0f, 4.0f, 0.8f), DamagePerTick = 5, TickIntervalSec = 0.8f, HazardType = "DeepWater" },
                    new MapHazard { Id = "rnp_channel_e", Bounds = new RectF(31.5f, 0f, 4.0f, 0.8f), DamagePerTick = 5, TickIntervalSec = 0.8f, HazardType = "DeepWater" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "rnp_pump_boost", Kind = InteractableKind.JumpPad, Bounds = new RectF(24.2f, 1.4f, 1.6f, 0.45f), ForceVector = new Vec2(0f, 13.5f) },
                    new MapInteractable { Id = "rnp_crate_w", Kind = InteractableKind.DestructibleCover, Bounds = new RectF(12.2f, 1.4f, 1.2f, 1.2f), Health = 50 },
                    new MapInteractable { Id = "rnp_crate_e", Kind = InteractableKind.DestructibleCover, Bounds = new RectF(36.8f, 1.4f, 1.2f, 1.2f), Health = 50 }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("rnp_sp1", 3.0f, 1.4f, TeamId.Alpha, false),
                    S("rnp_sp2", 8.6f, 4.2f, TeamId.Alpha, false),
                    S("rnp_sp3", 11.5f, 1.4f, TeamId.Alpha, false),
                    S("rnp_sp4", 47.0f, 1.4f, TeamId.Bravo, true),
                    S("rnp_sp5", 41.8f, 4.4f, TeamId.Bravo, true),
                    S("rnp_sp6", 38.0f, 1.4f, TeamId.Bravo, true),
                    S("rnp_sp7", 25.0f, 6.95f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("rnp_pk_sniper", 25.0f, 7.5f, PickupKind.WeaponDrop, WeaponId.SniperRifle, 16f),
                    K("rnp_pk_hp", 25.0f, 2.3f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("rnp_pk_ammo_w", 8.6f, 4.8f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("rnp_pk_ammo_e", 41.8f, 5.0f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("rnp_pk_gren", 21.8f, 4.4f, PickupKind.WeaponDrop, WeaponId.Grenade, 14f)
                }
            };
        }

        // 8. NOAKHALI — coastal embankment, tidal canals, fishing boats, village docks, wind-shaped vegetation
        private static MapSpec BuildNoakhali()
        {
            return new MapSpec
            {
                Id = MapId.Noakhali,
                DisplayNameEnglish = "Noakhali",
                DisplayNameBangla = "\u09A8\u09CB\u09DF\u09BE\u0996\u09BE\u09B2\u09C0",
                EnvironmentBriefEnglish = "Coastal embankment levees, tidal canals, bobbing wooden fishing boats, village docks, and brisk sea-wind gusts.",
                EnvironmentBriefBangla = "\u0989\u09AA\u0995\u09C2\u09B2\u09C0\u09DF \u09AC\u09C7\u09DC\u09BF\u09AC\u09BE\u0981\u09A7, \u099C\u09CB\u09DF\u09BE\u09B0\u09C7\u09B0 \u0996\u09BE\u09B2, \u09AE\u09BE\u099B \u09A7\u09B0\u09BE\u09B0 \u09A8\u09CC\u0995\u09BE, \u0998\u09BE\u099F \u0993 \u09B8\u09BE\u09AE\u09C1\u09A6\u09CD\u09B0\u09BF\u0995 \u09B9\u09BE\u0993\u09DF\u09BE\u0964",
                WorldBounds = new RectF(0f, 0f, 46f, 17f),
                RecommendedAiCount = 5,
                Atmosphere = new MapAtmosphereSpec
                {
                    SkyTopHex = "#155E75", SkyMidHex = "#0891B2", SkyHorizonHex = "#BAE6FD",
                    AmbientTintHex = "#E0F2FE",
                    FarParallaxKey = "Maps/Noakhali/MAP_Noakhali_BG_Far",
                    MidParallaxKey = "Maps/Noakhali/MAP_Noakhali_BG_Mid",
                    AmbienceAudioKey = "AMB_Noakhali_CoastalWind",
                    WeatherKind = "CoastalWind"
                },
                Platforms = new MapPlatform[]
                {
                    P("nkh_levee_w", 0f, 0f, 12.0f, 2.2f, PlatformKind.Solid, "Earth"),
                    P("nkh_dock_w", 12.0f, 2.0f, 5.5f, 0.55f, PlatformKind.OneWay, "Wood"),
                    P("nkh_sandbar_mid", 20.5f, 0f, 6.0f, 1.8f, PlatformKind.Solid, "Earth"),
                    P("nkh_dock_e", 29.0f, 2.0f, 5.5f, 0.55f, PlatformKind.OneWay, "Wood"),
                    P("nkh_levee_e", 34.5f, 0f, 11.5f, 2.4f, PlatformKind.Solid, "Earth"),
                    P("nkh_watch_hut_w", 2.5f, 5.2f, 6.2f, 0.65f, PlatformKind.OneWay, "Wood"),
                    P("nkh_high_sail_deck", 19.5f, 5.4f, 8.0f, 0.6f, PlatformKind.OneWay, "Boat"),
                    P("nkh_watch_hut_e", 37.5f, 5.4f, 6.0f, 0.65f, PlatformKind.OneWay, "Wood"),
                    P("nkh_cyclone_tower", 21.0f, 9.2f, 5.0f, 0.6f, PlatformKind.OneWay, "Concrete")
                },
                Landmarks = new MapLandmark[]
                {
                    L("nkh_levee", "Coastal Embankment Levee", "\u0989\u09AA\u0995\u09C2\u09B2\u09C0\u09DF \u09AC\u09C7\u09DC\u09BF\u09AC\u09BE\u0981\u09A7", 6.0f, 2.2f, 12.0f, 2.0f, "Prop_Embankment"),
                    L("nkh_fishing_boats", "Coastal Fishing Boats", "\u09AE\u09BE\u099B \u09A7\u09B0\u09BE\u09B0 \u09A8\u09CC\u0995\u09BE", 17.5f, 1.5f, 4.5f, 1.6f, "Prop_FishingBoat"),
                    L("nkh_shelter_tower", "Coastal Beacon Tower", "\u0989\u09AA\u0995\u09C2\u09B2\u09C0\u09DF \u09AC\u09BE\u09A4\u09BF\u0998\u09B0 \u099F\u09BE\u0993\u09DF\u09BE\u09B0", 23.5f, 9.8f, 3.0f, 3.6f, "Prop_BeaconTower")
                },
                Hazards = new MapHazard[]
                {
                    new MapHazard { Id = "nkh_tide_w", Bounds = new RectF(12.0f, 0f, 8.5f, 0.9f), DamagePerTick = 9, TickIntervalSec = 0.65f, HazardType = "Tide" },
                    new MapHazard { Id = "nkh_tide_e", Bounds = new RectF(26.5f, 0f, 8.0f, 0.9f), DamagePerTick = 9, TickIntervalSec = 0.65f, HazardType = "Tide" }
                },
                Interactables = new MapInteractable[]
                {
                    new MapInteractable { Id = "nkh_boat_bob_w", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(16.0f, 2.8f, 3.8f, 0.5f), TravelOffset = new Vec2(0f, 1.6f), CycleSeconds = 3.2f },
                    new MapInteractable { Id = "nkh_boat_bob_e", Kind = InteractableKind.MovingPlatform, Bounds = new RectF(27.0f, 2.8f, 3.8f, 0.5f), TravelOffset = new Vec2(0f, 1.6f), CycleSeconds = 3.6f },
                    new MapInteractable { Id = "nkh_coastal_wind", Kind = InteractableKind.WindGustZone, Bounds = new RectF(15.0f, 5.4f, 16.0f, 4.5f), ForceVector = new Vec2(3.2f, 2.0f) }
                },
                SpawnPoints = new MapSpawnPoint[]
                {
                    S("nkh_sp1", 3.5f, 2.2f, TeamId.Alpha, false),
                    S("nkh_sp2", 5.5f, 5.85f, TeamId.Alpha, false),
                    S("nkh_sp3", 10.0f, 2.2f, TeamId.Alpha, false),
                    S("nkh_sp4", 42.5f, 2.4f, TeamId.Bravo, true),
                    S("nkh_sp5", 40.5f, 6.05f, TeamId.Bravo, true),
                    S("nkh_sp6", 36.2f, 2.4f, TeamId.Bravo, true),
                    S("nkh_sp7", 23.5f, 1.8f, TeamId.None, true)
                },
                PickupPoints = new MapPickupPoint[]
                {
                    K("nkh_pk_mg", 23.5f, 10.2f, PickupKind.WeaponDrop, WeaponId.MachineGun, 18f),
                    K("nkh_pk_hp_mid", 23.5f, 6.5f, PickupKind.HealthPack, WeaponId.Pistol, 12f),
                    K("nkh_pk_jet_w", 14.5f, 3.1f, PickupKind.JetpackCell, WeaponId.Pistol, 13f),
                    K("nkh_pk_ammo_e", 31.5f, 3.1f, PickupKind.AmmoCrate, WeaponId.AssaultRifle, 11f),
                    K("nkh_pk_shotgun", 40.5f, 6.6f, PickupKind.WeaponDrop, WeaponId.Shotgun, 14f)
                }
            };
        }
    }
}
