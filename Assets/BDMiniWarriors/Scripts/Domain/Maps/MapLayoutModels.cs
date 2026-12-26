using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Maps
{
    public enum PlatformKind
    {
        Solid,
        OneWay
    }

    public sealed class MapPlatform
    {
        public string Id;
        public RectF Bounds;
        public PlatformKind Kind;
        public string SurfaceTag; // Concrete, Wood, Steel, Earth, Container, Boat, Tile
    }

    public sealed class MapLandmark
    {
        public string Id;
        public string LabelEnglish;
        public string LabelBangla;
        public Vec2 Position;
        public Vec2 Size;
        public string PropKey;
    }

    public sealed class MapHazard
    {
        public string Id;
        public RectF Bounds;
        public int DamagePerTick;
        public float TickIntervalSec;
        public string HazardType; // DeepWater, Steam, Electrified, Rail, Tide
    }

    public sealed class MapInteractable
    {
        public string Id;
        public InteractableKind Kind;
        public RectF Bounds;
        public Vec2 TravelOffset;    // Moving platform oscillation delta
        public float CycleSeconds;   // Moving platform / steam interval
        public Vec2 ForceVector;     // JumpPad velocity boost / Conveyor speed / Wind force
        public int Health;           // ExplosiveDrum / DestructibleCover
        public float BlastRadius;
        public int BlastDamage;
    }

    public sealed class MapSpawnPoint
    {
        public string Id;
        public Vec2 Position; // Feet position
        public TeamId PreferredTeam;
        public bool IsEnemySpawn;
    }

    public sealed class MapPickupPoint
    {
        public string Id;
        public Vec2 Position;
        public PickupKind Kind;
        public WeaponId WeaponId;
        public float RespawnSeconds;
    }

    public sealed class MapAtmosphereSpec
    {
        public string SkyTopHex;
        public string SkyMidHex;
        public string SkyHorizonHex;
        public string AmbientTintHex;
        public string FarParallaxKey;
        public string MidParallaxKey;
        public string AmbienceAudioKey;
        public string WeatherKind; // ClearDusk, MonsoonClouds, RiverMist, HighlandMist, Overcast, MaritimeSun, CrispPlain, CoastalWind
    }

    public sealed class MapSpec
    {
        public MapId Id;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        public string EnvironmentBriefEnglish;
        public string EnvironmentBriefBangla;
        public RectF WorldBounds;
        public int RecommendedAiCount;
        public MapAtmosphereSpec Atmosphere;
        public MapPlatform[] Platforms;
        public MapLandmark[] Landmarks;
        public MapHazard[] Hazards;
        public MapInteractable[] Interactables;
        public MapSpawnPoint[] SpawnPoints;
        public MapPickupPoint[] PickupPoints;

        /// <summary>Structural fingerprint ensuring maps are genuinely distinct, never recolored clones.</summary>
        public string ComputeLayoutFingerprint()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + (int)WorldBounds.Width;
                hash = hash * 31 + (int)WorldBounds.Height;
                hash = hash * 31 + (Platforms != null ? Platforms.Length : 0);
                if (Platforms != null)
                {
                    for (int i = 0; i < Platforms.Length; i++)
                    {
                        RectF r = Platforms[i].Bounds;
                        hash = hash * 31 + (int)(r.X * 10f);
                        hash = hash * 31 + (int)(r.Y * 10f);
                        hash = hash * 31 + (int)(r.Width * 10f);
                        hash = hash * 31 + (int)Platforms[i].Kind;
                    }
                }
                return string.Format("{0}_{1:X8}", Id, hash);
            }
        }
    }
}
