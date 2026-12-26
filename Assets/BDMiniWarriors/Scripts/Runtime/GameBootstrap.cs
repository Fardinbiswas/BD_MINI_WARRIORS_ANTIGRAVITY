using System;
using UnityEngine;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Domain.Progression;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Minimal persistent bootstrap holding composed services and scene-to-scene session references.
    /// Does NOT own gameplay physics, AI, or rendering — those stay in dedicated systems.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        public SaveService Save { get; private set; }
        public LocalizationService Localization { get; private set; }
        public AudioService Audio { get; private set; }
        public VirtualTouchState TouchState { get; private set; }

        public ISessionService ActiveSession { get; set; }
        public MatchResultSummary LastMatchResult { get; set; }
        public LanLobbyState ActiveLanLobby { get; set; }
        public bool IsCurrentMatchLan { get; set; }
        public string PendingLanStatusMessageKey { get; set; }

        // User-selected Fight Mode / Training configuration.
        public AiDifficulty SelectedDifficulty = AiDifficulty.Normal;
        public int SelectedWaveCount = 3;
        public int SelectedDurationSeconds = GameplayConstants.DefaultMatchDurationSec;
        public bool ShouldLaunchTraining = false;

        // Optional delegate registered by BDMiniWarriors.Multiplayer assembly when NGO is installed.
        public Action<bool> OnLanHostRequested;
        public Action<string, ushort> OnLanJoinRequested;
        public Action OnLanLeaveRequested;
        public Action OnLanStartMatchRequested;
        public Func<bool> IsLanMultiplayerAvailable;

        public PlayerProfileData Profile
        {
            get { return Save != null ? Save.Profile : null; }
        }

        public static GameBootstrap EnsureInitialized()
        {
            if (Instance != null) return Instance;
            GameObject go = new GameObject("BDMW_Bootstrap");
            DontDestroyOnLoad(go);
            GameBootstrap boot = go.AddComponent<GameBootstrap>();
            boot.InitializeServices();
            return boot;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (Save == null) InitializeServices();
        }

        private void InitializeServices()
        {
            Save = new SaveService(Application.persistentDataPath);
            Localization = new LocalizationService(Save.Profile.UiLanguage);
            TouchState = new VirtualTouchState();

            Audio = gameObject.GetComponent<AudioService>();
            if (Audio == null) Audio = gameObject.AddComponent<AudioService>();
            Audio.ApplyFromProfile(Save.Profile);

            ActiveLanLobby = new LanLobbyState();
            ApplyFrameRateAndOrientation();

            if (Save.RecoveredFromBackup)
            {
                PendingLanStatusMessageKey = "save.recovered_notice";
            }

            // Ensure Unity Input / mobile multi-touch works cleanly on Android.
            Input.multiTouchEnabled = true;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public void ApplyFrameRateAndOrientation()
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;

            QualitySettings.vSyncCount = 0;
            int fps = (Profile != null && Profile.TargetFps == GameplayConstants.FallbackFrameRate)
                ? GameplayConstants.FallbackFrameRate
                : GameRules.TargetFrameRate;
            Application.targetFrameRate = fps;
            Time.fixedDeltaTime = GameplayConstants.FixedDeltaTime;
        }

        public void SaveProfileAndSyncAudio()
        {
            if (Profile == null) return;
            Localization.SetLanguage(Profile.UiLanguage);
            Audio.ApplyFromProfile(Profile);
            ApplyFrameRateAndOrientation();
            Save.SaveProfile();
        }

        public void StartOfflineFightMatch()
        {
            ShouldLaunchTraining = false;
            IsCurrentMatchLan = false;
            CharacterId cid = Profile != null ? Profile.SelectedCharacter : CharacterId.Fardin;
            MapId mid = Profile != null ? Profile.LastSelectedMap : MapId.Dhaka;
            string name = Profile != null ? Profile.Nickname : "Warrior";

            ActiveSession = OfflineSession.CreateFightMode(
                mid, cid, name, SelectedDifficulty, SelectedWaveCount, SelectedDurationSeconds);
            SceneNames.Load(SceneNames.Gameplay);
        }

        public void StartTrainingMatch()
        {
            ShouldLaunchTraining = true;
            IsCurrentMatchLan = false;
            CharacterId cid = Profile != null ? Profile.SelectedCharacter : CharacterId.Fardin;
            MapId mid = Profile != null ? Profile.LastSelectedMap : MapId.Dhaka;
            string name = Profile != null ? Profile.Nickname : "Warrior";

            ActiveSession = OfflineSession.CreateTrainingArena(mid, cid, name);
            SceneNames.Load(SceneNames.Training);
        }

        public void FinishMatchAndOpenResults(MatchResultSummary summary)
        {
            LastMatchResult = summary;

            if (summary != null && Profile != null && !ShouldLaunchTraining)
            {
                int localId = ActiveSession != null ? ActiveSession.LocalActorId : -1;
                for (int i = 0; i < summary.Standings.Count; i++)
                {
                    PlayerMatchResultEntry entry = summary.Standings[i];
                    if (entry.ActorId == localId && !entry.IsBot)
                    {
                        bool won = summary.Mode == GameMode.LanTeamDeathmatch
                            ? entry.Team == summary.WinningTeam
                            : entry.ActorId == summary.WinningActorId;
                        ProgressionService.ApplyMatchRewards(
                            Profile,
                            entry.XpEarned,
                            entry.CoinsEarned,
                            entry.Kills,
                            entry.Deaths,
                            won,
                            summary.MapId,
                            summary.Mode
                        );
                        Save.SaveProfile();
                        break;
                    }
                }
            }

            SceneNames.Load(SceneNames.Results);
        }

        public void TriggerHapticLight()
        {
            if (Profile != null && Profile.VibrationEnabled)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                Handheld.Vibrate();
#endif
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                if (Save != null) Save.SaveProfile();
                if (ActiveSession != null && !IsCurrentMatchLan)
                {
                    ActiveSession.RequestPause(true);
                }
            }
        }

        private void OnApplicationQuit()
        {
            if (Save != null) Save.SaveProfile();
            if (OnLanLeaveRequested != null && IsCurrentMatchLan)
            {
                OnLanLeaveRequested();
            }
        }
    }
}
