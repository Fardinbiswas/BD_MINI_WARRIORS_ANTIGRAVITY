using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Domain.Progression;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.Runtime
{
    /// <summary>Boot scene entry: composes services and immediately opens MainMenu.</summary>
    public sealed class BootSceneController : MonoBehaviour
    {
        private void Start()
        {
            GameBootstrap.EnsureInitialized();
            SceneNames.Load(SceneNames.MainMenu);
        }
    }

    /// <summary>
    /// Main Menu screen for BD MINI WARRIORS with working navigation to Offline Fight Mode,
    /// Local Hotspot / 6-player LAN, Training Arena, 9 Characters, 8 Maps, Armory, and Settings.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        private GameBootstrap _boot;
        private GameObject _activeModal;

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            BuildMenuUi();
            _boot.Audio.PlayMusic("MUS_MainMenu_Theme");
        }

        private void BuildMenuUi()
        {
            if (_activeModal != null) Destroy(_activeModal);
            Canvas existing = FindAnyObjectByType<Canvas>();
            if (existing != null) Destroy(existing.gameObject);

            Canvas canvas = UiBuilderUtility.CreateLandscapeCanvas("MainMenuCanvas");
            RectTransform root = UiBuilderUtility.CreateSafeAreaRoot(canvas);
            LocalizationService loc = _boot.Localization;
            PlayerProfileData p = _boot.Profile;

            // Dhaka dusk backdrop strip (original procedural art, never reference boards).
            Image bg = UiBuilderUtility.CreatePanel(root, "Backdrop", Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            bg.sprite = ProceduralArtFactory.GetMapSkySprite(MapCatalogData.GetById(p.LastSelectedMap));
            bg.preserveAspect = false;
            UiBuilderUtility.CreatePanel(root, "BackdropTint", new Color(0.04f, 0.07f, 0.14f, 0.45f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Top profile & currency bar.
            Image topBar = UiBuilderUtility.CreatePanel(root, "TopBar", new Color(0.05f, 0.08f, 0.16f, 0.88f),
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -68f), Vector2.zero);

            CharacterSpec selChar = CharacterRosterData.GetById(p.SelectedCharacter);
            GameObject pObj = new GameObject("Avatar");
            RectTransform pRt = pObj.AddComponent<RectTransform>();
            pRt.SetParent(topBar.transform, false);
            pRt.anchorMin = new Vector2(0f, 0.5f);
            pRt.anchorMax = new Vector2(0f, 0.5f);
            pRt.anchoredPosition = new Vector2(42f, 0f);
            pRt.sizeDelta = new Vector2(52f, 52f);
            pObj.AddComponent<Image>().sprite = ProceduralArtFactory.GetCharacterPortrait(selChar);

            Text profText = UiBuilderUtility.CreateText(topBar.transform, "ProfileLabel",
                p.Nickname + "  |  " + loc.Get("profile.level") + " " + p.Level + "  |  " + loc.Get("profile.coins") + ": " + p.Coins,
                19, UiBuilderUtility.LightText, TextAnchor.MiddleLeft, FontStyle.Bold);
            profText.rectTransform.offsetMin = new Vector2(82f, 0f);

            UiBuilderUtility.CreateButton(topBar.transform, "LangToggle",
                p.UiLanguage == GameLanguage.Bangla ? "বাংলা / EN" : "EN / বাংলা",
                UiBuilderUtility.RiverTeal, Color.white, 16, new Vector2(480f, 0f), new Vector2(138f, 44f),
                delegate
                {
                    p.UiLanguage = p.UiLanguage == GameLanguage.Bangla ? GameLanguage.English : GameLanguage.Bangla;
                    _boot.SaveProfileAndSyncAudio();
                    BuildMenuUi();
                });

            // Brand wordmark (exact required title).
            Text title = UiBuilderUtility.CreateText(root, "Title", GameRules.GameTitle, 52, UiBuilderUtility.SaffronAccent, TextAnchor.MiddleLeft, FontStyle.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 0.68f);
            title.rectTransform.anchorMax = new Vector2(0.55f, 0.88f);
            title.rectTransform.offsetMin = new Vector2(52f, 0f);

            Text subtitle = UiBuilderUtility.CreateText(root, "Subtitle", GameRules.GameSubtitle + " • " + loc.Get("game.subtitle"),
                22, UiBuilderUtility.LightText, TextAnchor.MiddleLeft, FontStyle.Bold);
            subtitle.rectTransform.anchorMin = new Vector2(0f, 0.60f);
            subtitle.rectTransform.anchorMax = new Vector2(0.58f, 0.69f);
            subtitle.rectTransform.offsetMin = new Vector2(54f, 0f);

            // Primary mode buttons (left column).
            UiBuilderUtility.CreateButton(root, "FightBtn", loc.Get("menu.fight_mode"), UiBuilderUtility.SaffronAccent, Color.black, 22,
                new Vector2(-330f, 20f), new Vector2(360f, 64f), delegate { _boot.StartOfflineFightMatch(); });

            UiBuilderUtility.CreateButton(root, "LanBtn", loc.Get("menu.lan_hotspot"), UiBuilderUtility.RiverTeal, Color.white, 20,
                new Vector2(-330f, -58f), new Vector2(360f, 62f), delegate { SceneNames.Load(SceneNames.LanLobby); });

            UiBuilderUtility.CreateButton(root, "TrainBtn", loc.Get("menu.training"), new Color(0.20f, 0.34f, 0.50f, 0.96f), Color.white, 20,
                new Vector2(-330f, -134f), new Vector2(360f, 56f), delegate { _boot.StartTrainingMatch(); });

            // Secondary navigation buttons (right panel).
            UiBuilderUtility.CreateButton(root, "CharsBtn", loc.Get("menu.characters"), UiBuilderUtility.PanelBg, Color.white, 20,
                new Vector2(320f, 40f), new Vector2(280f, 56f), delegate { SceneNames.Load(SceneNames.CharacterSelect); });

            UiBuilderUtility.CreateButton(root, "MapsBtn", loc.Get("menu.maps") + " (" + loc.Get("map." + p.LastSelectedMap) + ")", UiBuilderUtility.PanelBg, Color.white, 18,
                new Vector2(320f, -26f), new Vector2(280f, 56f), ShowMapSelectModal);

            UiBuilderUtility.CreateButton(root, "ArmoryBtn", loc.Get("menu.weapons"), UiBuilderUtility.PanelBg, Color.white, 20,
                new Vector2(320f, -92f), new Vector2(280f, 56f), ShowArmoryModal);

            UiBuilderUtility.CreateButton(root, "SettingsBtn", loc.Get("menu.settings"), UiBuilderUtility.PanelBg, Color.white, 20,
                new Vector2(320f, -158f), new Vector2(280f, 56f), ShowSettingsModal);

            // Fight Mode difficulty quick-cycler.
            UiBuilderUtility.CreateButton(root, "DiffBtn",
                loc.Get("diff." + _boot.SelectedDifficulty.ToString().ToLowerInvariant()),
                new Color(0.14f, 0.18f, 0.28f, 0.94f), UiBuilderUtility.SaffronAccent, 18,
                new Vector2(-330f, -206f), new Vector2(180f, 44f),
                delegate
                {
                    _boot.SelectedDifficulty = (AiDifficulty)(((int)_boot.SelectedDifficulty + 1) % 4);
                    BuildMenuUi();
                });

            // Footer notice for save recovery if triggered.
            if (!string.IsNullOrEmpty(_boot.PendingLanStatusMessageKey))
            {
                Image toast = UiBuilderUtility.CreatePanel(root, "StatusToast", new Color(0.45f, 0.25f, 0.05f, 0.92f),
                    new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0f, 12f), new Vector2(0f, 52f));
                UiBuilderUtility.CreateText(toast.transform, "Txt", loc.Get(_boot.PendingLanStatusMessageKey), 16, Color.yellow, TextAnchor.MiddleCenter);
                _boot.PendingLanStatusMessageKey = "";
            }
        }

        private void ShowMapSelectModal()
        {
            if (_activeModal != null) Destroy(_activeModal);
            Canvas canvas = FindAnyObjectByType<Canvas>();
            LocalizationService loc = _boot.Localization;
            PlayerProfileData p = _boot.Profile;

            Image modal = UiBuilderUtility.CreatePanel(canvas.transform, "MapSelectModal", new Color(0.04f, 0.07f, 0.14f, 0.97f),
                Vector2.zero, Vector2.one, new Vector2(48f, 40f), new Vector2(-48f, -40f));
            _activeModal = modal.gameObject;

            UiBuilderUtility.CreateText(modal.transform, "Hdr", loc.Get("map.header"), 28, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold)
                .rectTransform.offsetMax = new Vector2(0f, -18f);

            IList<MapSpec> maps = MapCatalogData.GetAll();
            for (int i = 0; i < maps.Count; i++)
            {
                MapSpec ms = maps[i];
                int col = i % 4;
                int row = i / 4;
                float x = -390f + col * 260f;
                float y = 78f - row * 195f;
                bool selected = p.LastSelectedMap == ms.Id;

                Button card = UiBuilderUtility.CreateButton(modal.transform, "Map_" + ms.Id,
                    loc.Get("map." + ms.Id) + "\n" + ms.DisplayNameEnglish,
                    selected ? UiBuilderUtility.SaffronAccent : UiBuilderUtility.PanelBg,
                    selected ? Color.black : Color.white, 18, new Vector2(x, y), new Vector2(236f, 165f),
                    delegate
                    {
                        p.LastSelectedMap = ms.Id;
                        _boot.Save.SaveProfile();
                        Destroy(_activeModal);
                        BuildMenuUi();
                    });

                Image preview = new GameObject("Preview").AddComponent<Image>();
                preview.transform.SetParent(card.transform, false);
                preview.sprite = ProceduralArtFactory.GetMapSkySprite(ms);
                RectTransform prt = preview.rectTransform;
                prt.anchorMin = new Vector2(0.06f, 0.42f);
                prt.anchorMax = new Vector2(0.94f, 0.94f);
                prt.offsetMin = Vector2.zero;
                prt.offsetMax = Vector2.zero;
                preview.raycastTarget = false;
            }

            UiBuilderUtility.CreateButton(modal.transform, "CloseBtn", loc.Get("common.close"), UiBuilderUtility.CrimsonAccent, Color.white, 18,
                new Vector2(0f, -262f), new Vector2(180f, 48f), delegate { Destroy(_activeModal); });
        }

        private void ShowArmoryModal()
        {
            if (_activeModal != null) Destroy(_activeModal);
            Canvas canvas = FindAnyObjectByType<Canvas>();
            LocalizationService loc = _boot.Localization;
            PlayerProfileData p = _boot.Profile;

            Image modal = UiBuilderUtility.CreatePanel(canvas.transform, "ArmoryModal", new Color(0.04f, 0.07f, 0.14f, 0.97f),
                Vector2.zero, Vector2.one, new Vector2(60f, 40f), new Vector2(-60f, -40f));
            _activeModal = modal.gameObject;

            UiBuilderUtility.CreateText(modal.transform, "Hdr",
                loc.Get("menu.weapons") + "  |  " + loc.Get("profile.coins") + ": " + p.Coins,
                26, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold)
                .rectTransform.offsetMax = new Vector2(0f, -18f);

            IList<WeaponSpec> weapons = WeaponCatalogData.GetAll();
            for (int i = 0; i < weapons.Count; i++)
            {
                WeaponSpec ws = weapons[i];
                int col = i % 3;
                int row = i / 3;
                float x = -320f + col * 320f;
                float y = 76f - row * 195f;
                string key = ws.Id.ToString();
                bool unlocked = p.UnlockedWeapons.Contains(key);
                int tier = 0;
                p.WeaponUpgradeTiers.TryGetValue(key, out tier);
                int cost = unlocked ? (120 + tier * 100) : ws.UnlockCoinCost;

                Image box = UiBuilderUtility.CreatePanel(modal.transform, "WpnCard_" + ws.Id, UiBuilderUtility.PanelBg,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x - 140f, y - 82f), new Vector2(x + 140f, y + 82f));

                Image icon = new GameObject("Icon").AddComponent<Image>();
                icon.transform.SetParent(box.transform, false);
                icon.sprite = ProceduralArtFactory.GetWeaponSprite(ws.Id);
                icon.preserveAspect = true;
                icon.rectTransform.anchorMin = new Vector2(0.1f, 0.45f);
                icon.rectTransform.anchorMax = new Vector2(0.9f, 0.90f);
                icon.rectTransform.offsetMin = Vector2.zero;
                icon.rectTransform.offsetMax = Vector2.zero;

                UiBuilderUtility.CreateText(box.transform, "Name",
                    loc.Get("wpn." + ws.Id) + " (T" + tier + "/" + ws.MaxUpgradeTier + ")",
                    16, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold)
                    .rectTransform.anchoredPosition = new Vector2(0f, -18f);

                string btnLabel = !unlocked
                    ? loc.Get("char.unlock") + " (" + cost + ")"
                    : (tier >= ws.MaxUpgradeTier ? loc.Get("wpn.max_tier") : loc.Get("wpn.upgrade") + " (" + cost + ")");
                UiBuilderUtility.CreateButton(box.transform, "ActionBtn", btnLabel,
                    unlocked && tier >= ws.MaxUpgradeTier ? Color.gray : UiBuilderUtility.VictoryGreen,
                    Color.white, 15, new Vector2(0f, -54f), new Vector2(200f, 38f),
                    delegate
                    {
                        bool ok = !unlocked
                            ? ProgressionService.TryUnlockWeapon(p, ws.Id, ws.UnlockCoinCost)
                            : ProgressionService.TryUpgradeWeapon(p, ws.Id, ws.MaxUpgradeTier, cost);
                        if (ok) _boot.Save.SaveProfile();
                        ShowArmoryModal();
                    });
            }

            UiBuilderUtility.CreateButton(modal.transform, "CloseBtn", loc.Get("common.close"), UiBuilderUtility.CrimsonAccent, Color.white, 18,
                new Vector2(0f, -260f), new Vector2(180f, 46f), delegate { Destroy(_activeModal); });
        }

        private void ShowSettingsModal()
        {
            if (_activeModal != null) Destroy(_activeModal);
            Canvas canvas = FindAnyObjectByType<Canvas>();
            LocalizationService loc = _boot.Localization;
            PlayerProfileData p = _boot.Profile;

            Image modal = UiBuilderUtility.CreatePanel(canvas.transform, "SettingsModal", new Color(0.04f, 0.07f, 0.14f, 0.98f),
                Vector2.zero, Vector2.one, new Vector2(120f, 48f), new Vector2(-120f, -48f));
            _activeModal = modal.gameObject;

            UiBuilderUtility.CreateText(modal.transform, "Hdr", loc.Get("settings.title"), 28, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold)
                .rectTransform.offsetMax = new Vector2(0f, -18f);

            InputField nickField = UiBuilderUtility.CreateInputField(modal.transform, "NickField", loc.Get("profile.nickname"), p.Nickname, new Vector2(0f, 170f), new Vector2(300f, 42f));

            AddSliderRow(modal.transform, loc.Get("settings.music"), p.MusicVolume, 108f, delegate(float v) { p.MusicVolume = v; });
            AddSliderRow(modal.transform, loc.Get("settings.sfx"), p.SfxVolume, 58f, delegate(float v) { p.SfxVolume = v; });
            AddSliderRow(modal.transform, loc.Get("settings.voice"), p.VoiceVolume, 8f, delegate(float v) { p.VoiceVolume = v; });
            AddSliderRow(modal.transform, loc.Get("settings.ambience"), p.AmbienceVolume, -42f, delegate(float v) { p.AmbienceVolume = v; });

            UiBuilderUtility.CreateButton(modal.transform, "VoiceLangBtn",
                loc.Get("settings.voice_lang") + ": " + (p.VoiceLanguage == GameLanguage.Bangla ? "বাংলা" : "English"),
                UiBuilderUtility.RiverTeal, Color.white, 16, new Vector2(-150f, -108f), new Vector2(260f, 44f),
                delegate
                {
                    p.VoiceLanguage = p.VoiceLanguage == GameLanguage.Bangla ? GameLanguage.English : GameLanguage.Bangla;
                    ShowSettingsModal();
                });

            UiBuilderUtility.CreateButton(modal.transform, "FpsBtn",
                loc.Get("settings.fps_cap") + ": " + p.TargetFps,
                UiBuilderUtility.PanelBg, Color.white, 16, new Vector2(150f, -108f), new Vector2(260f, 44f),
                delegate
                {
                    p.TargetFps = p.TargetFps == 60 ? 30 : 60;
                    ShowSettingsModal();
                });

            UiBuilderUtility.CreateButton(modal.transform, "MuteBtn",
                loc.Get("settings.mute") + ": " + (p.Muted ? "ON" : "OFF"),
                p.Muted ? UiBuilderUtility.CrimsonAccent : UiBuilderUtility.PanelBg, Color.white, 16, new Vector2(-150f, -162f), new Vector2(260f, 42f),
                delegate { p.Muted = !p.Muted; ShowSettingsModal(); });

            UiBuilderUtility.CreateButton(modal.transform, "AimBtn",
                loc.Get("settings.aim_assist") + ": " + (p.AimAssist ? "ON" : "OFF"),
                p.AimAssist ? UiBuilderUtility.VictoryGreen : UiBuilderUtility.PanelBg, Color.white, 16, new Vector2(150f, -162f), new Vector2(260f, 42f),
                delegate { p.AimAssist = !p.AimAssist; ShowSettingsModal(); });

            UiBuilderUtility.CreateButton(modal.transform, "ApplyBtn", loc.Get("settings.apply"), UiBuilderUtility.SaffronAccent, Color.black, 19,
                new Vector2(-100f, -234f), new Vector2(180f, 48f),
                delegate
                {
                    if (!string.IsNullOrWhiteSpace(nickField.text)) p.Nickname = nickField.text.Trim();
                    _boot.SaveProfileAndSyncAudio();
                    Destroy(_activeModal);
                    BuildMenuUi();
                });

            UiBuilderUtility.CreateButton(modal.transform, "BackBtn", loc.Get("settings.back"), UiBuilderUtility.CrimsonAccent, Color.white, 19,
                new Vector2(100f, -234f), new Vector2(180f, 48f), delegate { Destroy(_activeModal); });
        }

        private static void AddSliderRow(Transform parent, string label, float value, float y, UnityEngine.Events.UnityAction<float> onChanged)
        {
            Text lbl = UiBuilderUtility.CreateText(parent, "Lbl_" + label, label, 17, Color.white, TextAnchor.MiddleRight);
            lbl.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            lbl.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            lbl.rectTransform.sizeDelta = new Vector2(240f, 34f);
            lbl.rectTransform.anchoredPosition = new Vector2(-160f, y);

            Slider s = UiBuilderUtility.CreateSlider(parent, "Sld_" + label, value, onChanged);
            s.GetComponent<RectTransform>().anchoredPosition = new Vector2(110f, y);
        }
    }

    /// <summary>Character Selection scene exposing all exact 9 playable characters.</summary>
    public sealed class CharacterSelectController : MonoBehaviour
    {
        private GameBootstrap _boot;

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            Rebuild();
        }

        private void Rebuild()
        {
            Canvas existing = FindAnyObjectByType<Canvas>();
            if (existing != null) Destroy(existing.gameObject);

            Canvas canvas = UiBuilderUtility.CreateLandscapeCanvas("CharacterSelectCanvas");
            RectTransform root = UiBuilderUtility.CreateSafeAreaRoot(canvas);
            LocalizationService loc = _boot.Localization;
            PlayerProfileData p = _boot.Profile;

            UiBuilderUtility.CreatePanel(root, "Bg", UiBuilderUtility.NavyBg, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UiBuilderUtility.CreateText(root, "Hdr", loc.Get("char.header") + "  |  " + loc.Get("profile.coins") + ": " + p.Coins,
                28, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold).rectTransform.offsetMax = new Vector2(0f, -18f);

            IList<CharacterSpec> roster = CharacterRosterData.GetAll();
            for (int i = 0; i < roster.Count; i++)
            {
                CharacterSpec spec = roster[i];
                int col = i % 5;
                int row = i / 5;
                float x = -460f + col * 230f;
                float y = 105f - row * 240f;
                bool unlocked = p.UnlockedCharacters.Contains(spec.Id.ToString());
                bool equipped = p.SelectedCharacter == spec.Id;

                Image card = UiBuilderUtility.CreatePanel(root, "Card_" + spec.Id,
                    equipped ? new Color(0.20f, 0.36f, 0.18f, 0.96f) : UiBuilderUtility.PanelBg,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x - 102f, y - 106f), new Vector2(x + 102f, y + 106f));

                Image portrait = new GameObject("Portrait").AddComponent<Image>();
                portrait.transform.SetParent(card.transform, false);
                portrait.sprite = ProceduralArtFactory.GetCharacterPortrait(spec);
                portrait.rectTransform.anchorMin = new Vector2(0.18f, 0.44f);
                portrait.rectTransform.anchorMax = new Vector2(0.82f, 0.94f);
                portrait.rectTransform.offsetMin = Vector2.zero;
                portrait.rectTransform.offsetMax = Vector2.zero;

                UiBuilderUtility.CreateText(card.transform, "Name",
                    loc.Get("char." + spec.Id) + "\n(" + spec.DisplayNameEnglish + ")",
                    15, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold).rectTransform.anchoredPosition = new Vector2(0f, -26f);

                string btnText = equipped
                    ? loc.Get("char.equipped")
                    : (unlocked ? loc.Get("menu.play") : loc.Get("char.unlock") + " " + spec.UnlockCoinCost);
                UiBuilderUtility.CreateButton(card.transform, "SelectBtn", btnText,
                    equipped ? UiBuilderUtility.VictoryGreen : (unlocked ? UiBuilderUtility.RiverTeal : UiBuilderUtility.SaffronAccent),
                    unlocked ? Color.white : Color.black, 14, new Vector2(0f, -76f), new Vector2(168f, 36f),
                    delegate
                    {
                        if (unlocked)
                        {
                            p.SelectedCharacter = spec.Id;
                            _boot.Save.SaveProfile();
                        }
                        else if (ProgressionService.TryUnlockCharacter(p, spec.Id, spec.UnlockCoinCost, spec.UnlockLevelReq))
                        {
                            p.SelectedCharacter = spec.Id;
                            _boot.Save.SaveProfile();
                        }
                        Rebuild();
                    });
            }

            UiBuilderUtility.CreateButton(root, "BackBtn", loc.Get("settings.back"), UiBuilderUtility.CrimsonAccent, Color.white, 20,
                new Vector2(0f, -298f), new Vector2(200f, 50f), delegate { SceneNames.Load(SceneNames.MainMenu); });
        }
    }

    /// <summary>
    /// Six-player local Hotspot / Wi-Fi LAN Lobby UI.
    /// Shows exact 6 human slots (Host included), Room Code, Host IP:Port, manual IP fallback,
    /// Ready states, Team/Mode/Map selectors, optional AI Fill, and honest NGO package status.
    /// </summary>
    public sealed class LanLobbyController : MonoBehaviour
    {
        private GameBootstrap _boot;
        private string _statusMessage = "";
        private string _manualIpInput = "192.168.43.1:7777";

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            Rebuild();
        }

        private void Rebuild()
        {
            Canvas existing = FindAnyObjectByType<Canvas>();
            if (existing != null) Destroy(existing.gameObject);

            Canvas canvas = UiBuilderUtility.CreateLandscapeCanvas("LanLobbyCanvas");
            RectTransform root = UiBuilderUtility.CreateSafeAreaRoot(canvas);
            LocalizationService loc = _boot.Localization;
            LanLobbyState lobby = _boot.ActiveLanLobby;
            bool ngoAvailable = _boot.IsLanMultiplayerAvailable != null && _boot.IsLanMultiplayerAvailable();

            UiBuilderUtility.CreatePanel(root, "Bg", UiBuilderUtility.NavyBg, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UiBuilderUtility.CreateText(root, "Hdr", loc.Get("lan.title"), 28, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold)
                .rectTransform.offsetMax = new Vector2(0f, -14f);

            UiBuilderUtility.CreateText(root, "HotspotTip", loc.Get("lan.hotspot_tip"), 14, UiBuilderUtility.MutedText, TextAnchor.UpperCenter)
                .rectTransform.offsetMax = new Vector2(0f, -52f);

            // Left: 6 human player slots (host included).
            Image slotsPanel = UiBuilderUtility.CreatePanel(root, "SlotsPanel", UiBuilderUtility.PanelBg,
                new Vector2(0.03f, 0.14f), new Vector2(0.56f, 0.84f), Vector2.zero, Vector2.zero);
            UiBuilderUtility.CreateText(slotsPanel.transform, "Cap", loc.Format("lan.capacity_label", lobby.HumanPlayerCount),
                18, UiBuilderUtility.SaffronAccent, TextAnchor.UpperCenter, FontStyle.Bold).rectTransform.offsetMax = new Vector2(0f, -10f);

            for (int i = 0; i < GameRules.MaxLanHumanPlayers; i++)
            {
                LobbyPlayerSlot slot = lobby.HumanSlots[i];
                float y = 160f - i * 68f;
                string label = slot.IsOccupied
                    ? string.Format("#{0}  {1}  [{2}]  {3}", i + 1, slot.DisplayName, slot.CharacterId,
                        slot.IsHost ? loc.Get("lan.host_badge") : (slot.IsReady ? loc.Get("lan.ready") : loc.Get("lan.not_ready")))
                    : string.Format("#{0}  ---", i + 1);
                Color bg = slot.IsOccupied ? new Color(0.12f, 0.24f, 0.36f, 0.96f) : new Color(0.06f, 0.10f, 0.18f, 0.80f);
                UiBuilderUtility.CreatePanel(slotsPanel.transform, "Slot_" + i, bg,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-300f, y - 26f), new Vector2(300f, y + 26f));
                Text st = UiBuilderUtility.CreateText(slotsPanel.transform, "SlotTxt_" + i, label, 16,
                    slot.IsOccupied ? Color.white : UiBuilderUtility.MutedText, TextAnchor.MiddleLeft, FontStyle.Bold);
                st.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                st.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                st.rectTransform.sizeDelta = new Vector2(560f, 44f);
                st.rectTransform.anchoredPosition = new Vector2(0f, y);
            }

            // Right: Host / Manual Join controls + Room Code / Mode / Map / AI Fill.
            Image ctrlPanel = UiBuilderUtility.CreatePanel(root, "ControlsPanel", UiBuilderUtility.PanelBg,
                new Vector2(0.59f, 0.14f), new Vector2(0.97f, 0.84f), Vector2.zero, Vector2.zero);

            UiBuilderUtility.CreateText(ctrlPanel.transform, "RoomInfo",
                loc.Get("lan.room_code") + ": " + lobby.RoomCode + "  |  " + lobby.HostIp + ":" + lobby.HostPort,
                16, UiBuilderUtility.LightText, TextAnchor.UpperCenter, FontStyle.Bold).rectTransform.offsetMax = new Vector2(0f, -14f);

            InputField ipField = UiBuilderUtility.CreateInputField(ctrlPanel.transform, "ManualIpField",
                "192.168.43.1:7777", _manualIpInput, new Vector2(0f, 140f), new Vector2(360f, 42f));

            UiBuilderUtility.CreateButton(ctrlPanel.transform, "HostBtn", loc.Get("lan.host_game"), UiBuilderUtility.VictoryGreen, Color.white, 17,
                new Vector2(-95f, 84f), new Vector2(174f, 46f),
                delegate
                {
                    if (!ngoAvailable || _boot.OnLanHostRequested == null)
                    {
                        _statusMessage = "Install Netcode for GameObjects + Unity Transport in Unity 6.7 LTS to activate live socket LAN.";
                        Rebuild();
                        return;
                    }
                    _boot.OnLanHostRequested(lobby.SelectedMode == GameMode.LanTeamDeathmatch);
                    Rebuild();
                });

            UiBuilderUtility.CreateButton(ctrlPanel.transform, "JoinBtn", loc.Get("lan.manual_join"), UiBuilderUtility.RiverTeal, Color.white, 16,
                new Vector2(95f, 84f), new Vector2(174f, 46f),
                delegate
                {
                    _manualIpInput = ipField.text;
                    string ip; ushort port;
                    if (!LanEndpointHelper.TryParseManualEndpoint(_manualIpInput, out ip, out port))
                    {
                        _statusMessage = loc.Get("lan.err.invalid_ip");
                        Rebuild();
                        return;
                    }
                    if (!ngoAvailable || _boot.OnLanJoinRequested == null)
                    {
                        _statusMessage = "Endpoint validated (" + ip + ":" + port + "). NGO + UTP packages required to connect sockets.";
                        Rebuild();
                        return;
                    }
                    _boot.OnLanJoinRequested(ip, port);
                    Rebuild();
                });

            UiBuilderUtility.CreateButton(ctrlPanel.transform, "ModeBtn",
                lobby.SelectedMode == GameMode.LanTeamDeathmatch ? loc.Get("mode.lan_tdm") : loc.Get("mode.lan_ffa"),
                new Color(0.18f, 0.28f, 0.44f, 1f), Color.white, 16, new Vector2(0f, 22f), new Vector2(360f, 42f),
                delegate
                {
                    lobby.SetMode(lobby.SelectedMode == GameMode.LanTeamDeathmatch ? GameMode.LanFreeForAll : GameMode.LanTeamDeathmatch);
                    Rebuild();
                });

            UiBuilderUtility.CreateButton(ctrlPanel.transform, "MapCycleBtn",
                loc.Get("map." + lobby.SelectedMap),
                new Color(0.18f, 0.28f, 0.44f, 1f), UiBuilderUtility.SaffronAccent, 16, new Vector2(0f, -30f), new Vector2(360f, 42f),
                delegate
                {
                    lobby.SelectedMap = (MapId)(((int)lobby.SelectedMap + 1) % 8);
                    Rebuild();
                });

            UiBuilderUtility.CreateButton(ctrlPanel.transform, "AiFillBtn",
                loc.Get("lan.ai_fill") + ": " + (lobby.EnableAiFill ? ("ON (" + lobby.DesiredAiFillCount + ")") : "OFF"),
                new Color(0.24f, 0.22f, 0.36f, 1f), Color.white, 15, new Vector2(0f, -82f), new Vector2(360f, 40f),
                delegate
                {
                    int next = lobby.EnableAiFill ? (lobby.DesiredAiFillCount + 1) : 2;
                    if (next > 4) lobby.ConfigureAiFill(false, 0, _boot.SelectedDifficulty);
                    else lobby.ConfigureAiFill(true, next, _boot.SelectedDifficulty);
                    Rebuild();
                });

            string blockKey;
            bool canStart = lobby.CanStartMatch(out blockKey) && ngoAvailable;
            Button startBtn = UiBuilderUtility.CreateButton(ctrlPanel.transform, "StartMatchBtn", loc.Get("lan.start_match"),
                UiBuilderUtility.SaffronAccent, Color.black, 19, new Vector2(0f, -152f), new Vector2(260f, 52f),
                delegate
                {
                    if (_boot.OnLanStartMatchRequested != null) _boot.OnLanStartMatchRequested();
                });
            startBtn.interactable = canStart;

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                UiBuilderUtility.CreateText(root, "StatusTxt", _statusMessage, 15, Color.yellow, TextAnchor.LowerCenter)
                    .rectTransform.offsetMin = new Vector2(0f, 64f);
            }

            UiBuilderUtility.CreateButton(root, "LeaveBtn", loc.Get("lan.leave_room"), UiBuilderUtility.CrimsonAccent, Color.white, 18,
                new Vector2(0f, -304f), new Vector2(200f, 48f),
                delegate
                {
                    if (_boot.OnLanLeaveRequested != null) _boot.OnLanLeaveRequested();
                    SceneNames.Load(SceneNames.MainMenu);
                });
        }
    }

    /// <summary>Match Results screen showing Victory/Defeat, standings, accuracy, XP, Coins, and Rematch.</summary>
    public sealed class ResultsController : MonoBehaviour
    {
        private GameBootstrap _boot;

        private void Start()
        {
            _boot = GameBootstrap.EnsureInitialized();
            Canvas canvas = UiBuilderUtility.CreateLandscapeCanvas("ResultsCanvas");
            RectTransform root = UiBuilderUtility.CreateSafeAreaRoot(canvas);
            LocalizationService loc = _boot.Localization;
            MatchResultSummary sum = _boot.LastMatchResult;

            UiBuilderUtility.CreatePanel(root, "Bg", UiBuilderUtility.NavyBg, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            bool won = false;
            if (sum != null && sum.Standings.Count > 0)
            {
                PlayerMatchResultEntry top = sum.Standings[0];
                won = !top.IsBot;
            }

            UiBuilderUtility.CreateText(root, "Banner",
                won ? loc.Get("results.victory") : loc.Get("results.defeat"),
                48, won ? UiBuilderUtility.SaffronAccent : UiBuilderUtility.CrimsonAccent,
                TextAnchor.UpperCenter, FontStyle.Bold).rectTransform.offsetMax = new Vector2(0f, -24f);

            Image table = UiBuilderUtility.CreatePanel(root, "Standings", UiBuilderUtility.PanelBg,
                new Vector2(0.10f, 0.22f), new Vector2(0.90f, 0.78f), Vector2.zero, Vector2.zero);

            if (sum != null)
            {
                int maxRows = Mathf.Min(sum.Standings.Count, 8);
                for (int i = 0; i < maxRows; i++)
                {
                    PlayerMatchResultEntry e = sum.Standings[i];
                    string line = string.Format(
                        "#{0}  {1}{2}  |  K:{3}  D:{4}  |  {5}: {6:0.0}%  |  +{7} XP  +{8} Coins",
                        i + 1,
                        e.DisplayName,
                        e.IsBot ? " [AI]" : "",
                        e.Kills,
                        e.Deaths,
                        loc.Get("results.accuracy"),
                        e.AccuracyPercent,
                        e.XpEarned,
                        e.CoinsEarned
                    );
                    Text row = UiBuilderUtility.CreateText(table.transform, "Row_" + i, line, 18,
                        e.IsBot ? UiBuilderUtility.MutedText : UiBuilderUtility.LightText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    row.rectTransform.anchorMin = new Vector2(0.04f, 0.85f - i * 0.11f);
                    row.rectTransform.anchorMax = new Vector2(0.96f, 0.96f - i * 0.11f);
                }
            }

            UiBuilderUtility.CreateButton(root, "RematchBtn", loc.Get("results.rematch"), UiBuilderUtility.VictoryGreen, Color.white, 20,
                new Vector2(-130f, -264f), new Vector2(220f, 56f), delegate { _boot.StartOfflineFightMatch(); });
            UiBuilderUtility.CreateButton(root, "MenuBtn", loc.Get("results.main_menu"), UiBuilderUtility.SaffronAccent, Color.black, 20,
                new Vector2(130f, -264f), new Vector2(220f, 56f), delegate { SceneNames.Load(SceneNames.MainMenu); });
        }
    }
}
