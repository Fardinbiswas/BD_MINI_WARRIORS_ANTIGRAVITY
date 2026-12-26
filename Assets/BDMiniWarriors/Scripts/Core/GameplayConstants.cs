namespace BDMiniWarriors.Core
{
    public enum MatchState
    {
        Lobby,
        Countdown,
        Active,
        Paused,
        Ended
    }

    public enum TeamId
    {
        None = 0,
        Alpha = 1,
        Bravo = 2
    }

    public enum AiArchetype
    {
        Patrol,
        Aggressive,
        CoverSeeking,
        LongRange,
        Flanker,
        Boss
    }

    public enum AiDifficulty
    {
        Easy,
        Normal,
        Hard,
        Extreme
    }

    public enum CharacterAnimState
    {
        Idle,
        Run,
        Turn,
        Jump,
        Fall,
        Land,
        Aim,
        Shoot,
        Reload,
        JetpackOn,
        JetpackOff,
        Hurt,
        Death,
        Respawn,
        Victory
    }

    public enum ProjectileKind
    {
        StandardBullet,
        PelletSpread,
        HighVelocityRound,
        ExplosiveGrenade
    }

    public enum PickupKind
    {
        HealthPack,
        AmmoCrate,
        JetpackCell,
        WeaponDrop
    }

    public enum InteractableKind
    {
        ExplosiveDrum,
        MovingPlatform,
        JumpPad,
        ConveyorBelt,
        DestructibleCover,
        WindGustZone,
        SteamHazardVent
    }

    public enum DisconnectReason
    {
        None,
        RoomFull,
        ProtocolMismatch,
        BuildMismatch,
        DuplicateJoin,
        MatchAlreadyStarted,
        HostExited,
        TimedOut,
        KickedByHost,
        InvalidRequest,
        UserLeft
    }

    public enum VoiceLineId
    {
        EnemyAhead,
        OutOfAmmo,
        GrenadeWatchOut,
        EnemyBehind,
        WellPlayed,
        WeWon,
        StartAgain,
        DoubleKill,
        MatchStart,
        MatchLost
    }

    public enum AudioMixerGroupId
    {
        Music,
        SFX,
        Voice,
        Ambience
    }

    public enum GameScreenId
    {
        Boot,
        MainMenu,
        CharacterSelect,
        MapSelect,
        LanLobby,
        Gameplay,
        Pause,
        Results,
        Settings,
        Training
    }

    /// <summary>Shared physics, networking, and match rule constants.</summary>
    public static class GameplayConstants
    {
        public const int PixelsPerUnit = 100;
        public const float FixedDeltaTime = 1f / 60f;

        // Player collision envelope (meters / Unity units).
        public const float PlayerHalfWidth = 0.36f;
        public const float PlayerHeight = 1.48f;
        public const float PlayerEyeHeight = 1.18f;
        public const float PlayerWeaponHeight = 0.86f;

        // Physics & locomotion.
        public const float Gravity = -24.0f;
        public const float MaxFallSpeed = -18.0f;
        public const float GroundAccel = 55.0f;
        public const float GroundDecel = 50.0f;
        public const float AirAccel = 26.0f;
        public const float AirDecel = 8.0f;
        public const float CoyoteTimeSeconds = 0.12f;
        public const float JumpBufferSeconds = 0.12f;
        public const float JetpackThrustAccel = 36.0f;
        public const float JetpackMaxUpSpeed = 9.0f;
        public const float JetpackFuelRegenPerSec = 0.85f;
        public const float JetpackRegenDelaySec = 0.45f;
        public const float MinJumpHeightCheckMeters = 1.85f;

        // Combat & match rules.
        public const int DefaultMatchDurationSec = 180;
        public const int DefaultKillTarget = 15;
        public const int MaxGrenadesCarried = 4;
        public const float RespawnDelaySec = 3.0f;
        public const float RespawnInvulnerabilitySec = 2.0f;
        public const float DoubleKillWindowSec = 4.0f;
        public const float SpawnSafeMinDistance = 4.0f;
        public const float PickupCollectRadius = 0.95f;
        public const float DefaultPickupRespawnSec = 12.0f;
        public const int MaxProjectilesPooled = 128;
        public const int MaxGrenadesPooled = 24;
        public const int MaxDamageEventsPooled = 64;

        // LAN protocol rules (local hotspot/Wi-Fi only, no cloud Relay).
        public const int ProtocolVersion = 1;
        public const string BuildVersion = "0.1.0";
        public const ushort DefaultDiscoveryPort = 7778;
        public const float DiscoveryBeaconIntervalSec = 1.0f;
        public const float ClientTimeoutSec = 10.0f;
        public const int SnapshotSendRateHz = 20;
        public const int MaxInputRateHz = 60;
        public const int MaxAiFillCount = 6;
        public const int MaxPlayerNameLength = 16;
        public const int MaxRoomNameLength = 24;
        public const int RoomCodeLength = 4;
        public const int FallbackFrameRate = 30;
    }
}
