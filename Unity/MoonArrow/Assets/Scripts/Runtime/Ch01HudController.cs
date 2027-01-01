using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Mobile portrait HUD for Ch.01 Greybox vertical slice.
    /// Uses OS Traditional Chinese dynamic font (PingFang TC / Heiti TC / Hiragino Sans)
    /// so every CJK character renders crisply on iOS Simulator with zero missing glyphs.
    /// </summary>
    public sealed class Ch01HudController : MonoBehaviour
    {
        public Ch01GreyboxBootstrap Bootstrap;
        public Ch01PlayerController Player;
        public Camera MainCamera;

        private Font _cjkFont;
        private Text _chapterTitleText;
        private Text _viewpointText;
        private Text _erosionText;
        private Text _storyHeaderText;
        private Text _storyBodyText;
        private Button _interactButton;
        private Text _interactButtonText;
        private RectTransform _actionContainer;
        private GameObject _journalModal;
        private Text _journalBodyText;
        private RectTransform _worldLabelLayer;
        private RectTransform _dpadRoot;
        private RectTransform _interactRect;
        private RectTransform _topBarRect;
        private RectTransform _storyPanelRect;

        private readonly List<(Ch01HotspotInteractable Hotspot, RectTransform Rect, Text Label)> _worldLabels =
            new List<(Ch01HotspotInteractable, RectTransform, Text)>();

        private void Awake()
        {
            _cjkFont = ResolveTraditionalChineseFont();
            EnsureEventSystem();
            BuildHud();
        }

        private void Start()
        {
            if (Bootstrap == null) Bootstrap = FindFirstObjectByType<Ch01GreyboxBootstrap>();
            if (Player == null) Player = FindFirstObjectByType<Ch01PlayerController>();
            if (MainCamera == null) MainCamera = Camera.main;

            BuildWorldHotspotLabels();

            if (Bootstrap != null)
            {
                Bootstrap.OnStateChanged += RefreshHud;
                RefreshHud();
            }
        }

        private void OnDestroy()
        {
            if (Bootstrap != null)
            {
                Bootstrap.OnStateChanged -= RefreshHud;
            }
        }

        private void Update()
        {
            UpdateInteractButton();
            UpdateWorldLabels();
        }

        private static Font ResolveTraditionalChineseFont()
        {
            var candidates = new[]
            {
                "PingFang TC",
                "PingFangTC-Regular",
                "PingFang HK",
                "Heiti TC",
                "STHeitiTC-Light",
                "Hiragino Sans",
                "HiraginoSans-W3",
                "Apple SD Gothic Neo",
                "Helvetica Neue",
                "Arial"
            };

            var installed = Font.GetOSInstalledFontNames();
            if (installed != null && installed.Length > 0)
            {
                var matched = new List<string>();
                foreach (var c in candidates)
                {
                    foreach (var name in installed)
                    {
                        if (string.Equals(name, c, System.StringComparison.OrdinalIgnoreCase))
                        {
                            matched.Add(name);
                            break;
                        }
                    }
                }
                if (matched.Count > 0)
                {
                    Debug.Log($"[MoonArrow] Dynamic CJK font resolved from OS: {string.Join(", ", matched)}");
                    return Font.CreateDynamicFontFromOSFont(matched.ToArray(), 32);
                }
            }

            Debug.Log("[MoonArrow] Falling back to direct OS font list for CJK.");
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
            var canvasGo = new GameObject("MoonArrowHUDCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2340f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // Floating world labels behind panels
            var labelLayerGo = new GameObject("WorldLabels", typeof(RectTransform));
            labelLayerGo.transform.SetParent(canvasGo.transform, false);
            _worldLabelLayer = labelLayerGo.GetComponent<RectTransform>();
            StretchFull(_worldLabelLayer);

            // Top header bar (safe-area padded for iPhone Dynamic Island)
            var topBar = CreatePanel(canvasGo.transform, "TopBar", new Color(0.06f, 0.08f, 0.13f, 0.88f));
            _topBarRect = topBar;
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.anchoredPosition = new Vector2(0f, -120f);
            topBar.sizeDelta = new Vector2(-48f, 168f);

            _chapterTitleText = CreateText(topBar, "ChapterTitle", "第 1 章〈甦醒〉・骨原", 36, FontStyle.Bold,
                new Color(0.95f, 0.96f, 0.99f), TextAnchor.MiddleLeft);
            _chapterTitleText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _chapterTitleText.rectTransform.anchorMax = new Vector2(0.68f, 1f);
            _chapterTitleText.rectTransform.offsetMin = new Vector2(28f, 4f);
            _chapterTitleText.rectTransform.offsetMax = new Vector2(-8f, -10f);

            _viewpointText = CreateText(topBar, "Viewpoint", "視角：無名旅者", 28, FontStyle.Bold,
                new Color(0.68f, 0.85f, 0.98f), TextAnchor.MiddleRight);
            _viewpointText.rectTransform.anchorMin = new Vector2(0.58f, 0.5f);
            _viewpointText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _viewpointText.rectTransform.offsetMin = new Vector2(8f, 4f);
            _viewpointText.rectTransform.offsetMax = new Vector2(-28f, -10f);

            _erosionText = CreateText(topBar, "Erosion", "侵蝕：尚未見金屬化。", 25, FontStyle.Normal,
                new Color(0.84f, 0.86f, 0.90f), TextAnchor.MiddleLeft);
            _erosionText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _erosionText.rectTransform.anchorMax = new Vector2(1f, 0.52f);
            _erosionText.rectTransform.offsetMin = new Vector2(28f, 8f);
            _erosionText.rectTransform.offsetMax = new Vector2(-28f, -2f);

            // Bottom Story Panel
            var storyPanel = CreatePanel(canvasGo.transform, "StoryPanel", new Color(0.06f, 0.08f, 0.13f, 0.92f));
            _storyPanelRect = storyPanel;
            storyPanel.anchorMin = new Vector2(0f, 0f);
            storyPanel.anchorMax = new Vector2(1f, 0f);
            storyPanel.pivot = new Vector2(0.5f, 0f);
            storyPanel.anchoredPosition = new Vector2(0f, 44f);
            storyPanel.sizeDelta = new Vector2(-48f, 495f);

            var accentLine = CreatePanel(storyPanel, "TopAccent", new Color(0.54f, 0.72f, 0.88f, 0.75f));
            accentLine.anchorMin = new Vector2(0f, 1f);
            accentLine.anchorMax = new Vector2(1f, 1f);
            accentLine.pivot = new Vector2(0.5f, 1f);
            accentLine.anchoredPosition = Vector2.zero;
            accentLine.sizeDelta = new Vector2(0f, 4f);

            _storyHeaderText = CreateText(storyPanel, "StoryHeader", "無名旅者｜骨原", 30, FontStyle.Bold,
                new Color(0.74f, 0.88f, 1f), TextAnchor.MiddleLeft);
            _storyHeaderText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _storyHeaderText.rectTransform.anchorMax = new Vector2(0.76f, 1f);
            _storyHeaderText.rectTransform.pivot = new Vector2(0f, 1f);
            _storyHeaderText.rectTransform.anchoredPosition = new Vector2(28f, -16f);
            _storyHeaderText.rectTransform.sizeDelta = new Vector2(0f, 50f);

            var journalBtn = CreateButton(storyPanel, "JournalBtn", "記錄本", 24,
                new Color(0.18f, 0.24f, 0.34f, 0.95f), () => ToggleJournal());
            var jRect = journalBtn.GetComponent<RectTransform>();
            jRect.anchorMin = new Vector2(1f, 1f);
            jRect.anchorMax = new Vector2(1f, 1f);
            jRect.pivot = new Vector2(1f, 1f);
            jRect.anchoredPosition = new Vector2(-24f, -14f);
            jRect.sizeDelta = new Vector2(150f, 54f);

            _storyBodyText = CreateText(storyPanel, "StoryBody", "", 24, FontStyle.Normal,
                new Color(0.94f, 0.95f, 0.98f), TextAnchor.UpperLeft);
            _storyBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _storyBodyText.verticalOverflow = VerticalWrapMode.Truncate;
            _storyBodyText.lineSpacing = 1.16f;
            _storyBodyText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _storyBodyText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _storyBodyText.rectTransform.offsetMin = new Vector2(28f, 112f);
            _storyBodyText.rectTransform.offsetMax = new Vector2(-28f, -72f);

            // Dynamic action buttons bar at bottom of story panel
            var actionGo = new GameObject("ActionBar", typeof(RectTransform));
            actionGo.transform.SetParent(storyPanel, false);
            _actionContainer = actionGo.GetComponent<RectTransform>();
            _actionContainer.anchorMin = new Vector2(0f, 0f);
            _actionContainer.anchorMax = new Vector2(1f, 0f);
            _actionContainer.pivot = new Vector2(0.5f, 0f);
            _actionContainer.anchoredPosition = new Vector2(0f, 18f);
            _actionContainer.sizeDelta = new Vector2(-48f, 84f);

            var layout = actionGo.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            // Touch D-Pad (Bottom-Left above story panel)
            var dpadRoot = new GameObject("TouchDPad", typeof(RectTransform)).GetComponent<RectTransform>();
            _dpadRoot = dpadRoot;
            dpadRoot.SetParent(canvasGo.transform, false);
            dpadRoot.anchorMin = new Vector2(0f, 0f);
            dpadRoot.anchorMax = new Vector2(0f, 0f);
            dpadRoot.pivot = new Vector2(0f, 0f);
            dpadRoot.anchoredPosition = new Vector2(36f, 550f);
            dpadRoot.sizeDelta = new Vector2(310f, 310f);

            CreateDpadButton(dpadRoot, "BtnUp", "▲", new Vector2(105f, 206f), Vector2.up);
            CreateDpadButton(dpadRoot, "BtnDown", "▼", new Vector2(105f, 6f), Vector2.down);
            CreateDpadButton(dpadRoot, "BtnLeft", "◄", new Vector2(6f, 106f), Vector2.left);
            CreateDpadButton(dpadRoot, "BtnRight", "►", new Vector2(204f, 106f), Vector2.right);

            // Context Interact Button (Bottom-Right above story panel)
            _interactButton = CreateButton(canvasGo.transform, "InteractBtn", "靠近熱點以調查", 28,
                new Color(0.18f, 0.36f, 0.56f, 0.94f), () => Player?.InteractNearest());
            _interactButtonText = _interactButton.GetComponentInChildren<Text>();
            var iRect = _interactButton.GetComponent<RectTransform>();
            _interactRect = iRect;
            iRect.anchorMin = new Vector2(1f, 0f);
            iRect.anchorMax = new Vector2(1f, 0f);
            iRect.pivot = new Vector2(1f, 0f);
            iRect.anchoredPosition = new Vector2(-36f, 588f);
            iRect.sizeDelta = new Vector2(360f, 118f);

            // Journal Modal (hidden by default)
            var modalRect = CreatePanel(canvasGo.transform, "JournalModal", new Color(0.05f, 0.07f, 0.11f, 0.96f));
            modalRect.anchorMin = new Vector2(0.06f, 0.22f);
            modalRect.anchorMax = new Vector2(0.94f, 0.80f);
            modalRect.offsetMin = Vector2.zero;
            modalRect.offsetMax = Vector2.zero;
            _journalModal = modalRect.gameObject;

            var jTitle = CreateText(modalRect, "JournalTitle", "記錄本（已親歷）", 34, FontStyle.Bold,
                new Color(0.80f, 0.90f, 1f), TextAnchor.MiddleLeft);
            jTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            jTitle.rectTransform.anchorMax = new Vector2(0.75f, 1f);
            jTitle.rectTransform.pivot = new Vector2(0f, 1f);
            jTitle.rectTransform.anchoredPosition = new Vector2(28f, -18f);
            jTitle.rectTransform.sizeDelta = new Vector2(0f, 56f);

            var closeBtn = CreateButton(modalRect, "CloseJournal", "關閉", 26,
                new Color(0.26f, 0.30f, 0.38f, 1f), () => _journalModal.SetActive(false));
            var cRect = closeBtn.GetComponent<RectTransform>();
            cRect.anchorMin = new Vector2(1f, 1f);
            cRect.anchorMax = new Vector2(1f, 1f);
            cRect.pivot = new Vector2(1f, 1f);
            cRect.anchoredPosition = new Vector2(-24f, -18f);
            cRect.sizeDelta = new Vector2(130f, 56f);

            _journalBodyText = CreateText(modalRect, "JournalBody", "尚無已親歷記錄。", 26, FontStyle.Normal,
                new Color(0.92f, 0.94f, 0.98f), TextAnchor.UpperLeft);
            _journalBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _journalBodyText.lineSpacing = 1.25f;
            _journalBodyText.rectTransform.anchorMin = Vector2.zero;
            _journalBodyText.rectTransform.anchorMax = Vector2.one;
            _journalBodyText.rectTransform.offsetMin = new Vector2(28f, 24f);
            _journalBodyText.rectTransform.offsetMax = new Vector2(-28f, -92f);

            _journalModal.SetActive(false);
        }

        private void BuildWorldHotspotLabels()
        {
            var hotspots = FindObjectsByType<Ch01HotspotInteractable>(FindObjectsSortMode.None);
            foreach (var h in hotspots)
            {
                var tagRect = CreatePanel(_worldLabelLayer, $"Label_{h.TargetId}", new Color(0.08f, 0.11f, 0.18f, 0.80f));
                tagRect.sizeDelta = new Vector2(220f, 52f);
                var tagImage = tagRect.GetComponent<Image>();
                if (tagImage != null) tagImage.raycastTarget = false;
                var txt = CreateText(tagRect, "Text", h.DisplayLabel, 23, FontStyle.Bold,
                    new Color(0.92f, 0.96f, 1f), TextAnchor.MiddleCenter);
                txt.raycastTarget = false;
                StretchFull(txt.rectTransform);
                _worldLabels.Add((h, tagRect, txt));
            }
        }

        private void UpdateWorldLabels()
        {
            if (MainCamera == null) MainCamera = Camera.main;
            if (MainCamera == null) return;

            foreach (var item in _worldLabels)
            {
                if (item.Hotspot == null || item.Rect == null) continue;
                var worldPos = item.Hotspot.transform.position + Vector3.up * 2.3f;
                var screenPos = MainCamera.WorldToScreenPoint(worldPos);
                var dist = Player != null
                    ? Vector3.Distance(Player.transform.position, item.Hotspot.transform.position)
                    : 0f;
                var visible = screenPos.z > 0.5f && dist < 24f
                    && screenPos.y > Screen.height * 0.24f && screenPos.y < Screen.height * 0.86f;
                if (visible)
                {
                    var margin = Screen.width * 0.13f;
                    screenPos.x = Mathf.Clamp(screenPos.x, margin, Screen.width - margin);
                    item.Rect.position = screenPos;
                    visible = !OverlapsHudChrome(item.Rect);
                }
                item.Rect.gameObject.SetActive(visible);
            }
        }

        private bool OverlapsHudChrome(RectTransform label)
        {
            return Overlaps(label, _dpadRoot)
                || Overlaps(label, _interactRect)
                || Overlaps(label, _topBarRect)
                || Overlaps(label, _storyPanelRect);
        }

        private static bool Overlaps(RectTransform a, RectTransform b)
        {
            if (a == null || b == null) return false;
            var ac = new Vector3[4];
            var bc = new Vector3[4];
            a.GetWorldCorners(ac);
            b.GetWorldCorners(bc);
            var ar = Rect.MinMaxRect(ac[0].x, ac[0].y, ac[2].x, ac[2].y);
            var br = Rect.MinMaxRect(bc[0].x, bc[0].y, bc[2].x, bc[2].y);
            return ar.Overlaps(br);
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
            hold.Player = Player;
            hold.GetPlayer = () => Player;
        }

        private void UpdateInteractButton()
        {
            if (_interactButton == null || _interactButtonText == null) return;
            var nearest = Player != null ? Player.NearestHotspot : null;
            if (nearest != null)
            {
                _interactButton.interactable = true;
                _interactButtonText.text = $"互動：{nearest.DisplayLabel}";
                var img = _interactButton.GetComponent<Image>();
                if (img != null) img.color = new Color(0.18f, 0.44f, 0.68f, 0.96f);
            }
            else
            {
                _interactButton.interactable = false;
                _interactButtonText.text = "移動或點擊熱點";
                var img = _interactButton.GetComponent<Image>();
                if (img != null) img.color = new Color(0.14f, 0.18f, 0.24f, 0.72f);
            }
        }

        private void RefreshHud()
        {
            if (Bootstrap == null || Bootstrap.Session == null) return;
            var snap = Bootstrap.Session.Snapshot();
            var sceneTitle = snap.Scene?.Title ?? "骨原";
            _chapterTitleText.text = $"第 {snap.Chapter.Index} 章〈{snap.Chapter.TitleFromOutline}〉・{sceneTitle}";
            _viewpointText.text = snap.ViewpointLabel;
            _erosionText.text = $"侵蝕：{snap.ErosionSummary}";

            var speaker = snap.ViewpointLabel.Replace("視角：", "");
            _storyHeaderText.text = $"{speaker}｜{Bootstrap.ActiveTitle}";
            _storyBodyText.text = Bootstrap.ActiveStoryText;

            for (var i = _actionContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(_actionContainer.GetChild(i).gameObject);
            }

            foreach (var action in snap.VisibleActions)
            {
                var capturedId = action.Id;
                var btn = CreateButton(_actionContainer, $"Action_{action.Id}", action.Title, 26,
                    new Color(0.22f, 0.34f, 0.48f, 0.98f), () => Bootstrap.PerformAction(capturedId));
                var le = btn.gameObject.AddComponent<LayoutElement>();
                le.minHeight = 76f;
            }

            if (snap.Journal.Count == 0)
            {
                _journalBodyText.text = "尚無已親歷記錄。";
            }
            else
            {
                var lines = new List<string>();
                foreach (var entry in snap.Journal)
                {
                    lines.Add($"【{entry.Title}】\n{entry.Body}");
                }
                _journalBodyText.text = string.Join("\n\n", lines);
            }
        }

        private void ToggleJournal()
        {
            if (_journalModal != null)
            {
                _journalModal.SetActive(!_journalModal.activeSelf);
            }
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
            public Ch01PlayerController Player;
            public System.Func<Ch01PlayerController> GetPlayer;

            private float _downTime;
            private bool _holding;

            public void OnPointerDown(PointerEventData eventData)
            {
                _holding = true;
                _downTime = Time.unscaledTime;
                var p = Player ?? GetPlayer?.Invoke();
                p?.SetDpadInput(Direction);
            }

            public void OnPointerUp(PointerEventData eventData)
            {
                var p = Player ?? GetPlayer?.Invoke();
                var heldDuration = Time.unscaledTime - _downTime;
                _holding = false;
                p?.SetDpadInput(Vector2.zero);
                if (heldDuration < 0.25f)
                {
                    p?.NudgeMove(Direction, 3.2f);
                }
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                if (!_holding) return;
                _holding = false;
                var p = Player ?? GetPlayer?.Invoke();
                p?.SetDpadInput(Vector2.zero);
            }
        }
    }
}
