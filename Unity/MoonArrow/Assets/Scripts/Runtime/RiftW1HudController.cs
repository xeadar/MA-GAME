using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Minimal W1 HUD. Player title is only 無名旅者. No floating world labels, no prose.
    /// </summary>
    public sealed class RiftW1HudController : MonoBehaviour
    {
        public RiftW1PlayerController Player;
        public RiftW1EastPlaceholder EastPlaceholder;

        private Font _cjkFont;
        private RectTransform _dpadRoot;
        private RectTransform _eastToggleRect;

        public RectTransform DpadRoot => _dpadRoot;

        private void Awake()
        {
            _cjkFont = ResolveTraditionalChineseFont();
            EnsureEventSystem();
            BuildHud();
        }

        private void Start()
        {
            if (Player == null) Player = FindFirstObjectByType<RiftW1PlayerController>();
            if (EastPlaceholder == null) EastPlaceholder = FindFirstObjectByType<RiftW1EastPlaceholder>();
        }

        private static Font ResolveTraditionalChineseFont()
        {
            var candidates = new[]
            {
                "PingFang TC", "PingFangTC-Regular", "PingFang HK", "Heiti TC",
                "STHeitiTC-Light", "Hiragino Sans", "HiraginoSans-W3", "Arial"
            };
            var font = Font.CreateDynamicFontFromOSFont(candidates, 32);
            return font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void EnsureEventSystem()
        {
            var existing = FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                if (existing.GetComponent<InputSystemUIInputModule>() == null)
                {
                    existing.gameObject.AddComponent<InputSystemUIInputModule>();
                }
                return;
            }

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildHud()
        {
            var canvasGo = new GameObject("RiftW1HudCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2340f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var topBar = CreatePanel(canvasGo.transform, "TopBar", new Color(0.06f, 0.08f, 0.13f, 0.82f));
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.anchoredPosition = new Vector2(0f, -120f);
            topBar.sizeDelta = new Vector2(-48f, 96f);

            var title = CreateText(topBar, "PlayerTitle", RiftW1Layout.PlayerTitle, 36, FontStyle.Bold,
                new Color(0.95f, 0.96f, 0.99f), TextAnchor.MiddleCenter);
            StretchFull(title.rectTransform);

            _dpadRoot = new GameObject("TouchDPad", typeof(RectTransform)).GetComponent<RectTransform>();
            _dpadRoot.SetParent(canvasGo.transform, false);
            _dpadRoot.anchorMin = new Vector2(0f, 0f);
            _dpadRoot.anchorMax = new Vector2(0f, 0f);
            _dpadRoot.pivot = new Vector2(0f, 0f);
            _dpadRoot.anchoredPosition = new Vector2(36f, 72f);
            _dpadRoot.sizeDelta = new Vector2(310f, 310f);

            CreateDpadButton(_dpadRoot, "BtnUp", "▲", new Vector2(105f, 206f), Vector2.up);
            CreateDpadButton(_dpadRoot, "BtnDown", "▼", new Vector2(105f, 6f), Vector2.down);
            CreateDpadButton(_dpadRoot, "BtnLeft", "◄", new Vector2(6f, 106f), Vector2.left);
            CreateDpadButton(_dpadRoot, "BtnRight", "►", new Vector2(204f, 106f), Vector2.right);

            var eastBtn = CreateButton(canvasGo.transform, "EastToggle", "遠景", 26,
                new Color(0.16f, 0.20f, 0.28f, 0.88f), () => EastPlaceholder?.Toggle());
            _eastToggleRect = eastBtn.GetComponent<RectTransform>();
            _eastToggleRect.anchorMin = new Vector2(1f, 0f);
            _eastToggleRect.anchorMax = new Vector2(1f, 0f);
            _eastToggleRect.pivot = new Vector2(1f, 0f);
            _eastToggleRect.anchoredPosition = new Vector2(-36f, 96f);
            _eastToggleRect.sizeDelta = new Vector2(180f, 84f);
        }

        private void CreateDpadButton(RectTransform parent, string name, string glyph, Vector2 pos, Vector2 dir)
        {
            var btn = CreateButton(parent, name, glyph, 42, new Color(0.11f, 0.15f, 0.22f, 0.86f), null);
            var rect = btn.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(96f, 96f);

            var hold = btn.gameObject.AddComponent<DpadHoldHandler>();
            hold.Direction = dir;
            hold.GetPlayer = () => Player;
        }

        private RectTransform CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private Text CreateText(Transform parent, string name, string content, int size, FontStyle style, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = _cjkFont;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = align;
            text.text = content;
            text.raycastTarget = false;
            return text;
        }

        private Button CreateButton(Transform parent, string name, string label, int fontSize, Color bgColor, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = bgColor;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(onClick);
            var txt = CreateText(go.transform, "Label", label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(txt.rectTransform);
            return btn;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private sealed class DpadHoldHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
        {
            public Vector2 Direction;
            public System.Func<RiftW1PlayerController> GetPlayer;
            private bool _holding;

            public void OnPointerDown(PointerEventData eventData)
            {
                _holding = true;
                GetPlayer?.Invoke()?.SetDpadInput(Direction);
            }

            public void OnPointerUp(PointerEventData eventData)
            {
                _holding = false;
                GetPlayer?.Invoke()?.SetDpadInput(Vector2.zero);
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                if (!_holding) return;
                _holding = false;
                GetPlayer?.Invoke()?.SetDpadInput(Vector2.zero);
            }
        }
    }
}
