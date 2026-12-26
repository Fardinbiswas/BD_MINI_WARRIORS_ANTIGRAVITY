using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Runs Gameplay and Training scenes: drives ISessionService at fixed timestep, renders world &
    /// all articulated character rigs, builds responsive Android landscape touch controls + HUD,
    /// triggers offline SFX & bundled Bangla/English voice lines, and routes to Results.
    /// </summary>
    public sealed class GameplaySceneController : MonoBehaviour
    {
        private GameBootstrap _boot;
        private ISessionService _session;
        private WorldRenderer _world;
        private Camera _cam;
        private readonly LocalInputCollector _inputCollector = new LocalInputCollector();
        private readonly Dictionary<int, CharacterVisualRig> _rigs = new Dictionary<int, CharacterVisualRig>();

        private float _accumulator;
        private bool _isPaused;
        private bool _resultsSent;
        private float _subtitleTimer;
        private float _bannerTimer;

        // HUD References.
        private Image _hpFill;
        private Image _jetFill;
        private Text _weaponText;
        private Text _ammoText;
        private Text _killsText;
        private Text _timerText;
        private Text _waveText;
        private Text _subtitleText;
        private Text _bannerText;
        private GameObject _pauseOverlay;
        private Image _portraitImg;
        private Text _grenadeCountText;

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            if (_boot.ActiveSession == null)
            {
                // Safe direct-play fallback if someone hits Play inside Gameplay scene in Editor.
                _boot.ActiveSession = OfflineSession.CreateFightMode(
                    _boot.Profile.LastSelectedMap,
                    _boot.Profile.SelectedCharacter,
                    _boot.Profile.Nickname,
                    _boot.SelectedDifficulty,
                    _boot.SelectedWaveCount,
                    _boot.SelectedDurationSeconds
                );
            }

            _session = _boot.ActiveSession;
            SetupCamera();

            GameObject wGo = new GameObject("WorldRenderer");
            _world = wGo.AddComponent<WorldRenderer>();
            _world.BuildWorld(_session.Simulation.Map, _cam);

            SyncCharacterRigs(0f);
            BuildHud();

            _boot.Audio.PlayAmbience(_session.Simulation.Map.Atmosphere.AmbienceAudioKey);
            _boot.Audio.PlayVoice(VoiceLineId.MatchStart, _boot.Localization);
            _boot.Audio.OnVoiceSubtitle += HandleVoiceSubtitle;
        }

        private void OnDestroy()
        {
            if (_boot != null && _boot.Audio != null)
            {
                _boot.Audio.OnVoiceSubtitle -= HandleVoiceSubtitle;
            }
        }

        private void SetupCamera()
        {
            _cam = Camera.main;
            if (_cam == null)
            {
                GameObject cGo = new GameObject("Main Camera");
                cGo.tag = "MainCamera";
                _cam = cGo.AddComponent<Camera>();
                cGo.AddComponent<AudioListener>();
            }
            _cam.orthographic = true;
            _cam.orthographicSize = 6.2f;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = UiBuilderUtility.NavyBg;
        }

        private void Update()
        {
            if (_session == null || _resultsSent) return;

            CombatSimulation sim = _session.Simulation;
            CombatActorState local = sim.GetActorById(_session.LocalActorId);
            Vector2 localCenter = local != null
                ? new Vector2(local.Motor.Position.X, local.Motor.Position.Y + GameplayConstants.PlayerWeaponHeight)
                : new Vector2(sim.Map.WorldBounds.CenterX, sim.Map.WorldBounds.CenterY);

            if (!_isPaused)
            {
                if (_session.IsHostAuthority)
                {
                    _accumulator += Mathf.Min(Time.deltaTime, 0.05f);
                    while (_accumulator >= GameplayConstants.FixedDeltaTime)
                    {
                        PlayerInputFrame frame = _inputCollector.Capture(
                            _boot.TouchState, _cam, localCenter, _boot.Profile != null && _boot.Profile.AimAssist);
                        _session.SubmitLocalInput(frame);
                        _session.Tick(GameplayConstants.FixedDeltaTime);
                        ProcessCombatEvents(sim);
                        _accumulator -= GameplayConstants.FixedDeltaTime;
                    }
                }
                else
                {
                    PlayerInputFrame frame = _inputCollector.Capture(
                        _boot.TouchState, _cam, localCenter, _boot.Profile != null && _boot.Profile.AimAssist);
                    _session.SubmitLocalInput(frame);
                    _session.Tick(Time.deltaTime);
                    ProcessCombatEvents(sim);
                }
            }

            SyncCharacterRigs(Time.deltaTime);
            _world.SyncWorld(sim, localCenter, Time.deltaTime);
            UpdateHud(sim, local, Time.deltaTime);

            if (sim.State == MatchState.Ended && !_resultsSent)
            {
                _resultsSent = true;
                _boot.Audio.PlayVoice(VoiceLineId.WeWon, _boot.Localization);
                _boot.FinishMatchAndOpenResults(_session.GetResults());
            }
        }

        private void ProcessCombatEvents(CombatSimulation sim)
        {
            int localId = _session.LocalActorId;
            for (int i = 0; i < sim.FrameEvents.Count; i++)
            {
                MatchCombatEvent ev = sim.FrameEvents[i];
                switch (ev.Kind)
                {
                    case MatchCombatEvent.EventKind.WeaponFired:
                        WeaponSpec spec = WeaponCatalogData.GetById(ev.WeaponId);
                        _boot.Audio.PlaySfx(spec.FireSfxKey, 0.06f);
                        if (ev.SourceActorId == localId) _boot.TriggerHapticLight();
                        break;
                    case MatchCombatEvent.EventKind.ReloadStarted:
                        if (ev.SourceActorId == localId) _boot.Audio.PlaySfx("SFX_Weapon_Reload", 0.02f);
                        break;
                    case MatchCombatEvent.EventKind.OutOfAmmo:
                        if (ev.SourceActorId == localId) _boot.Audio.PlayVoice(VoiceLineId.OutOfAmmo, _boot.Localization);
                        break;
                    case MatchCombatEvent.EventKind.GrenadeThrown:
                        _boot.Audio.PlaySfx("SFX_Grenade_Throw", 0.05f);
                        break;
                    case MatchCombatEvent.EventKind.GrenadeWarning:
                        _boot.Audio.PlayVoice(VoiceLineId.GrenadeWatchOut, _boot.Localization);
                        break;
                    case MatchCombatEvent.EventKind.Explosion:
                        _world.TriggerExplosion(ev.Position, 4.2f);
                        _boot.Audio.PlaySfx("SFX_Grenade_Explosion", 0.08f);
                        break;
                    case MatchCombatEvent.EventKind.DoubleKill:
                        if (ev.SourceActorId == localId)
                        {
                            ShowBanner(_boot.Localization.Get("hud.double_kill"));
                            _boot.Audio.PlayVoice(VoiceLineId.DoubleKill, _boot.Localization);
                        }
                        break;
                    case MatchCombatEvent.EventKind.ActorKilled:
                        if (ev.SourceActorId == localId)
                        {
                            _boot.Audio.PlayVoice(VoiceLineId.WellPlayed, _boot.Localization);
                        }
                        break;
                    case MatchCombatEvent.EventKind.PickupCollected:
                        if (ev.SourceActorId == localId) _boot.Audio.PlaySfx("SFX_Pickup", 0.04f);
                        break;
                }
            }
        }

        private void SyncCharacterRigs(float dt)
        {
            CombatSimulation sim = _session.Simulation;
            HashSet<int> aliveIds = new HashSet<int>();

            for (int i = 0; i < sim.Actors.Count; i++)
            {
                CombatActorState a = sim.Actors[i];
                aliveIds.Add(a.ActorId);

                CharacterVisualRig rig;
                if (!_rigs.TryGetValue(a.ActorId, out rig) || rig == null)
                {
                    GameObject go = new GameObject("Actor_" + a.ActorId + "_" + a.CharacterId);
                    rig = go.AddComponent<CharacterVisualRig>();
                    rig.Initialize(a);
                    _rigs[a.ActorId] = rig;
                }
                Vec2 aim = new Vec2(a.Motor.Facing, 0f);
                if (a.ActorId == _session.LocalActorId && _boot.TouchState.AimActive && _boot.TouchState.AimStick.sqrMagnitude > 0.04f)
                {
                    aim = new Vec2(_boot.TouchState.AimStick.x, _boot.TouchState.AimStick.y);
                }
                rig.SyncFromState(a, aim, dt);
            }

            List<int> stale = new List<int>();
            foreach (KeyValuePair<int, CharacterVisualRig> kv in _rigs)
            {
                if (!aliveIds.Contains(kv.Key)) stale.Add(kv.Key);
            }
            for (int i = 0; i < stale.Count; i++)
            {
                if (_rigs[stale[i]] != null) Destroy(_rigs[stale[i]].gameObject);
                _rigs.Remove(stale[i]);
            }
        }

        private void BuildHud()
        {
            Canvas canvas = UiBuilderUtility.CreateLandscapeCanvas("GameplayHUD");
            RectTransform root = UiBuilderUtility.CreateSafeAreaRoot(canvas);
            LocalizationService loc = _boot.Localization;

            float opacity = _boot.Profile != null ? Mathf.Clamp(_boot.Profile.TouchButtonOpacity, 0.35f, 1f) : 0.82f;
            float btnScale = _boot.Profile != null ? Mathf.Clamp(_boot.Profile.TouchButtonScale, 0.75f, 1.35f) : 1.0f;

            // Top-left player card (portrait + HP + Jetpack).
            Image card = UiBuilderUtility.CreatePanel(root, "PlayerCard", new Color(0.06f, 0.10f, 0.20f, 0.82f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -92f), new Vector2(286f, -12f));

            GameObject pGo = new GameObject("Portrait");
            RectTransform pRt = pGo.AddComponent<RectTransform>();
            pRt.SetParent(card.transform, false);
            pRt.anchorMin = new Vector2(0f, 0.5f);
            pRt.anchorMax = new Vector2(0f, 0.5f);
            pRt.anchoredPosition = new Vector2(38f, 0f);
            pRt.sizeDelta = new Vector2(62f, 62f);
            _portraitImg = pGo.AddComponent<Image>();

            CombatActorState local = _session.Simulation.GetActorById(_session.LocalActorId);
            if (local != null) _portraitImg.sprite = ProceduralArtFactory.GetCharacterPortrait(local.Spec);

            Image hpBg = UiBuilderUtility.CreatePanel(card.transform, "HpBg", new Color(0.16f, 0.18f, 0.24f, 0.95f),
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(78f, -34f), new Vector2(-12f, -14f));
            _hpFill = UiBuilderUtility.CreatePanel(hpBg.transform, "HpFill", UiBuilderUtility.VictoryGreen,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image jetBg = UiBuilderUtility.CreatePanel(card.transform, "JetBg", new Color(0.14f, 0.18f, 0.26f, 0.95f),
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(78f, -60f), new Vector2(-12f, -44f));
            _jetFill = UiBuilderUtility.CreatePanel(jetBg.transform, "JetFill", new Color(0.22f, 0.78f, 1f, 1f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Top-center match stats.
            Image statsBar = UiBuilderUtility.CreatePanel(root, "MatchStatsBar", new Color(0.06f, 0.10f, 0.20f, 0.80f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-190f, -64f), new Vector2(190f, -12f));
            _killsText = UiBuilderUtility.CreateText(statsBar.transform, "KillsTxt", "Kills: 0", 18, UiBuilderUtility.LightText, TextAnchor.MiddleLeft, FontStyle.Bold);
            _killsText.rectTransform.offsetMin = new Vector2(16f, 0f);
            _timerText = UiBuilderUtility.CreateText(statsBar.transform, "TimerTxt", "03:00", 20, UiBuilderUtility.SaffronAccent, TextAnchor.MiddleCenter, FontStyle.Bold);
            _waveText = UiBuilderUtility.CreateText(statsBar.transform, "WaveTxt", "", 16, UiBuilderUtility.MutedText, TextAnchor.MiddleRight);
            _waveText.rectTransform.offsetMax = new Vector2(-16f, 0f);

            // Top-right weapon box + Pause.
            Image wpnBox = UiBuilderUtility.CreatePanel(root, "WeaponBox", new Color(0.06f, 0.10f, 0.20f, 0.82f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-286f, -74f), new Vector2(-84f, -12f));
            _weaponText = UiBuilderUtility.CreateText(wpnBox.transform, "WpnName", "", 15, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold);
            _weaponText.rectTransform.offsetMax = new Vector2(0f, -6f);
            _ammoText = UiBuilderUtility.CreateText(wpnBox.transform, "AmmoTxt", "30 / 120", 20, UiBuilderUtility.LightText, TextAnchor.LowerCenter, FontStyle.Bold);
            _ammoText.rectTransform.offsetMin = new Vector2(0f, 6f);

            Button pauseBtn = UiBuilderUtility.CreateButton(root, "PauseBtn", "||", new Color(0.14f, 0.20f, 0.34f, 0.9f),
                UiBuilderUtility.LightText, 22, Vector2.zero, new Vector2(56f, 56f), TogglePause);
            RectTransform pbRt = pauseBtn.GetComponent<RectTransform>();
            pbRt.anchorMin = new Vector2(1f, 1f);
            pbRt.anchorMax = new Vector2(1f, 1f);
            pbRt.anchoredPosition = new Vector2(-42f, -42f);

            // Center voice subtitle & double-kill banner.
            _bannerText = UiBuilderUtility.CreateText(root, "BannerText", "", 34, UiBuilderUtility.SaffronAccent, TextAnchor.MiddleCenter, FontStyle.Bold);
            _bannerText.rectTransform.anchorMin = new Vector2(0.2f, 0.65f);
            _bannerText.rectTransform.anchorMax = new Vector2(0.8f, 0.82f);

            _subtitleText = UiBuilderUtility.CreateText(root, "VoiceSubtitle", "", 22, UiBuilderUtility.LightText, TextAnchor.MiddleCenter, FontStyle.Bold);
            _subtitleText.rectTransform.anchorMin = new Vector2(0.18f, 0.14f);
            _subtitleText.rectTransform.anchorMax = new Vector2(0.82f, 0.22f);

            // Left virtual move joystick.
            CreateJoystick(root, "MoveStick", new Vector2(0f, 0f), new Vector2(118f, 118f), 146f * btnScale, false, opacity);

            // Right virtual aim joystick + action buttons (Jump, Jetpack, Fire, Reload, Grenade, Switch).
            CreateJoystick(root, "AimStick", new Vector2(1f, 0f), new Vector2(-118f, 122f), 132f * btnScale, true, opacity);
            CreateTouchBtn(root, "JumpBtn", loc.Get("hud.jump"), new Vector2(-248f, 92f), new Vector2(78f, 78f) * btnScale, new Color(0.12f, 0.56f, 0.72f, opacity), VirtualActionButton.ButtonRole.Jump);
            CreateTouchBtn(root, "JetBtn", loc.Get("hud.fuel"), new Vector2(-248f, 186f), new Vector2(78f, 78f) * btnScale, new Color(0.92f, 0.50f, 0.12f, opacity), VirtualActionButton.ButtonRole.Jetpack);
            Button grenBtn = CreateTouchBtn(root, "GrenadeBtn", loc.Get("hud.grenade"), new Vector2(-342f, 92f), new Vector2(72f, 72f) * btnScale, new Color(0.26f, 0.52f, 0.24f, opacity), VirtualActionButton.ButtonRole.Grenade);
            _grenadeCountText = UiBuilderUtility.CreateText(grenBtn.transform, "Count", "x2", 13, Color.yellow, TextAnchor.LowerRight, FontStyle.Bold);
            CreateTouchBtn(root, "ReloadBtn", loc.Get("hud.reload"), new Vector2(-150f, 232f), new Vector2(76f, 52f) * btnScale, new Color(0.28f, 0.34f, 0.46f, opacity), VirtualActionButton.ButtonRole.Reload);
            CreateTouchBtn(root, "SwitchBtn", "⇄", new Vector2(-254f, 272f), new Vector2(68f, 46f) * btnScale, new Color(0.28f, 0.34f, 0.46f, opacity), VirtualActionButton.ButtonRole.SwitchWeapon);
            CreateTouchBtn(root, "FireBtn", loc.Get("hud.fire"), new Vector2(-342f, 186f), new Vector2(82f, 82f) * btnScale, new Color(0.84f, 0.20f, 0.20f, opacity), VirtualActionButton.ButtonRole.Fire);

            // Pause overlay.
            Image pOverlay = UiBuilderUtility.CreatePanel(root, "PauseOverlay", new Color(0.03f, 0.05f, 0.10f, 0.86f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _pauseOverlay = pOverlay.gameObject;
            UiBuilderUtility.CreateText(pOverlay.transform, "PauseTitle", loc.Get("hud.pause"), 36, UiBuilderUtility.SaffronAccent, TextAnchor.MiddleCenter, FontStyle.Bold)
                .rectTransform.anchoredPosition = new Vector2(0f, 90f);
            UiBuilderUtility.CreateButton(pOverlay.transform, "ResumeBtn", loc.Get("hud.resume"), UiBuilderUtility.VictoryGreen, Color.white, 22, new Vector2(0f, 10f), new Vector2(240f, 58f), TogglePause);
            UiBuilderUtility.CreateButton(pOverlay.transform, "QuitBtn", loc.Get("hud.quit"), UiBuilderUtility.CrimsonAccent, Color.white, 22, new Vector2(0f, -66f), new Vector2(240f, 58f), QuitMatch);
            _pauseOverlay.SetActive(false);

            // Training instructions strip when in Training Arena.
            OfflineSession off = _session as OfflineSession;
            if (off != null && off.IsTrainingMode)
            {
                Image tipBar = UiBuilderUtility.CreatePanel(root, "TrainingHint", new Color(0.06f, 0.10f, 0.20f, 0.78f),
                    new Vector2(0.18f, 0f), new Vector2(0.82f, 0f), new Vector2(0f, 10f), new Vector2(0f, 50f));
                UiBuilderUtility.CreateText(tipBar.transform, "HintTxt", loc.Get("training.jump_jet") + " • " + loc.Get("training.aim_fire"), 16, UiBuilderUtility.SaffronAccent, TextAnchor.MiddleCenter);
            }
        }

        private void CreateJoystick(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, float size, bool isAim, float opacity)
        {
            GameObject baseGo = new GameObject(name);
            RectTransform rt = baseGo.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(size, size);

            Image baseImg = baseGo.AddComponent<Image>();
            baseImg.sprite = ProceduralArtFactory.GetCircleSprite("stick_bg_" + name,
                new Color(0.08f, 0.12f, 0.22f, opacity * 0.65f), new Color(0.55f, 0.76f, 0.90f, opacity), 96);

            GameObject knobGo = new GameObject("Handle");
            RectTransform kRt = knobGo.AddComponent<RectTransform>();
            kRt.SetParent(baseGo.transform, false);
            kRt.sizeDelta = new Vector2(size * 0.44f, size * 0.44f);
            Image knobImg = knobGo.AddComponent<Image>();
            knobImg.sprite = ProceduralArtFactory.GetCircleSprite("stick_knob_" + name,
                isAim ? new Color(0.92f, 0.30f, 0.22f, opacity) : new Color(0.88f, 0.92f, 0.98f, opacity),
                Color.black, 64);

            VirtualJoystickPad pad = baseGo.AddComponent<VirtualJoystickPad>();
            pad.HandleRect = kRt;
            pad.MaxRadius = size * 0.38f;
            pad.IsAimStick = isAim;
            pad.TargetState = _boot.TouchState;
        }

        private Button CreateTouchBtn(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color bgColor, VirtualActionButton.ButtonRole role)
        {
            Button b = UiBuilderUtility.CreateButton(parent, name, label, bgColor, Color.white, 15, anchoredPos, size, null);
            RectTransform rt = b.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            VirtualActionButton v = b.gameObject.AddComponent<VirtualActionButton>();
            v.Role = role;
            v.TargetState = _boot.TouchState;
            return b;
        }

        private void UpdateHud(CombatSimulation sim, CombatActorState local, float dt)
        {
            LocalizationService loc = _boot.Localization;
            if (local != null)
            {
                float hpFrac = local.MaxHealth > 0 ? Mathf.Clamp01((float)local.Health / local.MaxHealth) : 0f;
                _hpFill.rectTransform.anchorMax = new Vector2(hpFrac, 1f);
                _hpFill.color = hpFrac > 0.45f ? UiBuilderUtility.VictoryGreen : (hpFrac > 0.22f ? UiBuilderUtility.SaffronAccent : UiBuilderUtility.CrimsonAccent);

                float jetFrac = local.Motor.JetpackMaxFuel > 0f ? Mathf.Clamp01(local.Motor.JetpackFuel / local.Motor.JetpackMaxFuel) : 0f;
                _jetFill.rectTransform.anchorMax = new Vector2(jetFrac, 1f);

                _killsText.text = loc.Get("hud.kills") + ": " + local.Kills;
                if (local.Loadout.ActiveSlot != null)
                {
                    WeaponSpec ws = WeaponCatalogData.GetById(local.Loadout.ActiveSlot.Id);
                    _weaponText.text = loc.Get("wpn." + ws.Id);
                    _ammoText.text = local.Loadout.IsReloading
                        ? loc.Get("hud.reload") + "..."
                        : (local.Loadout.ActiveSlot.AmmoInMag + " / " + local.Loadout.ActiveSlot.ReserveAmmo);
                }
                if (_grenadeCountText != null) _grenadeCountText.text = "x" + local.Loadout.GrenadeCount;
            }

            int sec = Mathf.CeilToInt(sim.Config.MatchDurationSeconds > 0 ? sim.RemainingSeconds : sim.ElapsedSeconds);
            _timerText.text = string.Format("{0:00}:{1:00}", sec / 60, sec % 60);

            OfflineSession off = _session as OfflineSession;
            if (off != null && off.FightRunner != null)
            {
                _waveText.text = loc.Get("hud.wave") + " " + off.FightRunner.CurrentWave + "/" + off.FightRunner.TotalWaves;
            }
            else if (sim.Config.Mode == GameMode.LanTeamDeathmatch)
            {
                _waveText.text = sim.AlphaTeamScore + " - " + sim.BravoTeamScore;
            }
            else
            {
                _waveText.text = loc.Get("map." + sim.Map.Id);
            }

            if (_subtitleTimer > 0f)
            {
                _subtitleTimer -= dt;
                if (_subtitleTimer <= 0f) _subtitleText.text = "";
            }
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= dt;
                if (_bannerTimer <= 0f) _bannerText.text = "";
            }
        }

        private void HandleVoiceSubtitle(string text)
        {
            if (_subtitleText == null) return;
            _subtitleText.text = text;
            _subtitleTimer = 2.6f;
        }

        private void ShowBanner(string text)
        {
            if (_bannerText == null) return;
            _bannerText.text = text;
            _bannerTimer = 2.0f;
        }

        private void TogglePause()
        {
            _isPaused = !_isPaused;
            if (_pauseOverlay != null) _pauseOverlay.SetActive(_isPaused);
            if (_session != null && !_boot.IsCurrentMatchLan)
            {
                _session.RequestPause(_isPaused);
            }
        }

        private void QuitMatch()
        {
            _isPaused = false;
            if (_boot.IsCurrentMatchLan && _boot.OnLanLeaveRequested != null)
            {
                _boot.OnLanLeaveRequested();
            }
            else if (_session != null)
            {
                _session.LeaveSession();
            }
            _boot.ActiveSession = null;
            SceneNames.Load(SceneNames.MainMenu);
        }
    }
}
