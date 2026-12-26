using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Reusable stylized uGUI construction helpers matching BD MINI WARRIORS palette
    /// (deep ink navy, river teal, warm clay/saffron accents) with safe-area scaling
    /// and Bengali-capable font fallback (loads Resources/Fonts/NotoSansBengali when present).
    /// </summary>
    public static class UiBuilderUtility
    {
        public static readonly Color NavyBg = new Color(0.05f, 0.08f, 0.16f, 0.96f);
        public static readonly Color PanelBg = new Color(0.09f, 0.14f, 0.25f, 0.92f);
        public static readonly Color PanelBorder = new Color(0.24f, 0.56f, 0.68f, 0.85f);
        public static readonly Color SaffronAccent = new Color(0.96f, 0.66f, 0.18f, 1f);
        public static readonly Color CrimsonAccent = new Color(0.84f, 0.19f, 0.20f, 1f);
        public static readonly Color RiverTeal = new Color(0.09f, 0.58f, 0.64f, 1f);
        public static readonly Color VictoryGreen = new Color(0.14f, 0.68f, 0.36f, 1f);
        public static readonly Color LightText = new Color(0.96f, 0.97f, 0.99f, 1f);
        public static readonly Color MutedText = new Color(0.74f, 0.82f, 0.92f, 1f);

        private static Font _cachedFont;

        public static Font GetUiFont()
        {
            if (_cachedFont != null) return _cachedFont;
            Font bn = Resources.Load<Font>("Fonts/NotoSansBengali-Regular");
            if (bn != null)
            {
                _cachedFont = bn;
                return _cachedFont;
            }
            _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_cachedFont == null) _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return _cachedFont;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if BDMW_INPUT_SYSTEM_AVAILABLE
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        public static Canvas CreateLandscapeCanvas(string name)
        {
            EnsureEventSystem();
            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreateSafeAreaRoot(Canvas canvas)
        {
            GameObject go = new GameObject("SafeAreaRoot");
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(canvas.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.AddComponent<SafeAreaFitter>();
            return rt;
        }

        public static Image CreatePanel(Transform parent, string name, Color bgColor, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            return img;
        }

        public static Text CreateText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            Color color,
            TextAnchor alignment,
            FontStyle style = FontStyle.Normal)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Text t = go.AddComponent<Text>();
            t.font = GetUiFont();
            t.text = content;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = color;
            t.alignment = alignment;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Color bgColor,
            Color textColor,
            int fontSize,
            Vector2 anchoredPos,
            Vector2 size,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.highlightedColor = Color.Lerp(bgColor, Color.white, 0.16f);
            cb.pressedColor = Color.Lerp(bgColor, Color.black, 0.22f);
            cb.disabledColor = new Color(0.28f, 0.30f, 0.34f, 0.7f);
            btn.colors = cb;

            if (onClick != null) btn.onClick.AddListener(onClick);
            Text txt = CreateText(go.transform, "Label", label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            txt.rectTransform.offsetMin = new Vector2(6f, 2f);
            txt.rectTransform.offsetMax = new Vector2(-6f, -2f);
            return btn;
        }

        public static InputField CreateInputField(
            Transform parent,
            string name,
            string placeholder,
            string initialValue,
            Vector2 anchoredPos,
            Vector2 size)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.06f, 0.12f, 0.96f);

            InputField field = go.AddComponent<InputField>();
            Text textComp = CreateText(go.transform, "Text", "", 18, LightText, TextAnchor.MiddleLeft);
            textComp.supportRichText = false;
            textComp.rectTransform.offsetMin = new Vector2(10f, 2f);
            textComp.rectTransform.offsetMax = new Vector2(-10f, -2f);

            Text phComp = CreateText(go.transform, "Placeholder", placeholder, 16, MutedText, TextAnchor.MiddleLeft, FontStyle.Italic);
            phComp.rectTransform.offsetMin = new Vector2(10f, 2f);
            phComp.rectTransform.offsetMax = new Vector2(-10f, -2f);

            field.textComponent = textComp;
            field.placeholder = phComp;
            field.text = initialValue ?? "";
            return field;
        }

        public static Slider CreateSlider(Transform parent, string name, float value, UnityEngine.Events.UnityAction<float> onChanged)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = new Vector2(240f, 28f);

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.18f, 0.24f, 0.36f, 1f);

            GameObject fillArea = new GameObject("FillArea");
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            faRt.SetParent(go.transform, false);
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = new Vector2(4f, 4f);
            faRt.offsetMax = new Vector2(-4f, -4f);

            GameObject fill = new GameObject("Fill");
            RectTransform fRt = fill.AddComponent<RectTransform>();
            fRt.SetParent(faRt, false);
            Image fImg = fill.AddComponent<Image>();
            fImg.color = SaffronAccent;

            GameObject handle = new GameObject("Handle");
            RectTransform hRt = handle.AddComponent<RectTransform>();
            hRt.SetParent(go.transform, false);
            hRt.sizeDelta = new Vector2(20f, 34f);
            Image hImg = handle.AddComponent<Image>();
            hImg.color = LightText;

            Slider slider = go.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.targetGraphic = hImg;
            slider.value = Mathf.Clamp01(value);
            if (onChanged != null) slider.onValueChanged.AddListener(onChanged);
            return slider;
        }
    }

    /// <summary>Adapts landscape uGUI root to Android display cutouts and safe-area insets.</summary>
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect _lastSafe;
        private RectTransform _rt;

        private void Awake()
        {
            _rt = GetComponent<RectTransform>();
            Apply();
        }

        private void Update()
        {
            if (_lastSafe != Screen.safeArea) Apply();
        }

        private void Apply()
        {
            _lastSafe = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0 || _rt == null) return;
            Vector2 min = _lastSafe.position;
            Vector2 max = _lastSafe.position + _lastSafe.size;
            min.x /= Screen.width;
            min.y /= Screen.height;
            max.x /= Screen.width;
            max.y /= Screen.height;
            _rt.anchorMin = min;
            _rt.anchorMax = max;
        }
    }
}
