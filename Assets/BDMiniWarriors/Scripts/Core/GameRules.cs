namespace BDMiniWarriors.Core
{
    /// <summary>Project-wide immutable rules. Keep the six-player LAN cap centralised.</summary>
    public static class GameRules
    {
        public const string GameTitle = "BD MINI WARRIORS";
        public const string GameSubtitle = "BATTLE OF BANGLADESH";
        public const string AndroidApplicationId = "com.bdmini.warriors";
        public const int MaxLanHumanPlayers = 6; // Includes the host.
        public const int MinLanHumanPlayers = 2;
        public const ushort DefaultLanPort = 7777;
        public const int TargetFrameRate = 60;
    }
}
