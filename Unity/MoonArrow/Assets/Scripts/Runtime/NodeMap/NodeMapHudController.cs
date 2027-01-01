using System.Collections.Generic;
using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Nodes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.Video;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// 節點地圖、視覺小說文字、進入世界片段播放器、簡單戰鬥。無 D-pad。
    /// </summary>
    public sealed class NodeMapHudController : MonoBehaviour
    {
        private NodeMapPrototypeBootstrap _boot;
        private Font _font;
        private Canvas _canvas;
        private Text _title;
        private Text _body;
        private Text _hint;
        private RectTransform _nodeRoot;
        private RectTransform _combatRoot;
        private RectTransform _cgRoot;
        private RawImage _videoImage;
        private VideoPlayer _video;
        private RenderTexture _videoRt;
        private Text _combatStatus;
        private Text _orbText;
        private Image _guardFill;
        private readonly Dictionary<string, Button> _nodeButtons = new Dictionary<string, Button>();
        private Button _fightButton;
        private Button _skipButton;
        private Button _replayButton;
        private Button _retryButton;
        private EntryClipConfigData _clipConfig;

        public void Bind(NodeMapPrototypeBootstrap boot)
        {
            _boot = boot;
        }

        private void Awake()
        {
            _font = ResolveFont();
            _clipConfig = EntryClipConfig.Load();
            EnsureEventSystem();
            Build();
        }

        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void OnDestroy()
        {
            if (_videoRt != null) _videoRt.Release();
        }

        public void Refresh()
        {
            if (_boot == null || _boot.Session == null) return;
            var session = _boot.Session;
            _title.text = PlayerFacingCopy.PlayerTitle;

            var cg = session.Screen == PrototypeScreen.Cg;
            var map = session.Screen == PrototypeScreen.NodeMap;
            var combat = session.Screen == PrototypeScreen.Combat;
            _cgRoot.gameObject.SetActive(cg);
            _nodeRoot.gameObject.SetActive(map);
            _combatRoot.gameObject.SetActive(combat);
            _skipButton.gameObject.SetActive(cg);
            _replayButton.gameObject.SetActive(!cg && session.OpeningDone);
            _fightButton.gameObject.SetActive(session.CanOfferFight());

            if (cg) ShowCg(session);
            if (map) ShowMap(session);
            if (combat) ShowCombat(session);
            var stage = GetComponent<CombatPlaceholderStage>();
            if (stage != null)
            {
                var phase = session.Combat != null ? session.Combat.Phase : CombatPhase.Fighting;
                stage.Show(combat, phase);
            }
            PlaceCamera(session.Travel.CurrentNodeId, combat);
            Debug.developerConsoleVisible = false;
        }

        private void ShowCg(PrototypeSession session)
        {
            var beat = session.Cg != null ? session.Cg.CurrentBeat : null;
            var clip = beat != null && beat.Kind == CgKind.EntryClip;
            _videoImage.gameObject.SetActive(clip);
            if (clip)
            {
                _body.text = string.Empty;
                _hint.text = _clipConfig.placeholderLabel;
                EnsureVideoPlaying();
            }
            else
            {
                StopVideo();
                _body.text = session.Cg != null ? session.Cg.CurrentParagraph() : string.Empty;
                _hint.text = PlayerFacingCopy.TapHint;
            }
        }

        private void ShowMap(PrototypeSession session)
        {
            StopVideo();
            _body.text = string.Empty;
            _hint.text = "點相鄰的停留點";
            var travel = session.Travel;
            foreach (var pair in _nodeButtons)
            {
                var open = travel.IsOpen(pair.Key);
                pair.Value.gameObject.SetActive(open);
                var adjacent = travel.TappableNeighbors();
                var canTap = false;
                foreach (var id in adjacent)
                {
                    if (id == pair.Key) canTap = true;
                }
                pair.Value.interactable = canTap || pair.Key == travel.CurrentNodeId;
                var img = pair.Value.GetComponent<Image>();
                if (pair.Key == travel.CurrentNodeId) img.color = new Color(0.78f, 0.62f, 0.28f, 0.95f);
                else if (canTap) img.color = new Color(0.22f, 0.38f, 0.52f, 0.92f);
                else img.color = new Color(0.16f, 0.18f, 0.22f, 0.7f);
            }

        }

        private void ShowCombat(PrototypeSession session)
        {
            StopVideo();
            var fight = session.Combat;
            if (fight == null) return;
            _orbText.text = ElementCatalog.UndeterminedOrbLabel + " " + fight.Orbs;
            _guardFill.fillAmount = ProvisionalCombatTuning.GuardMax <= 0
                ? 0f
                : (float)fight.Guard / ProvisionalCombatTuning.GuardMax;
            var phase = fight.Phase == CombatPhase.Break ? PlayerFacingCopy.BreakLabel : fight.FoeLabel;
            _combatStatus.text = phase + "  防護 " + fight.Guard + "  身 " + fight.PlayerHp;
            _hint.text = fight.Phase == CombatPhase.Defeat ? PlayerFacingCopy.RetryLabel : "點基本攻擊取得珠，再打出能力卡";
            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(fight.Phase == CombatPhase.Defeat);
            }
        }

        private void EnsureVideoPlaying()
        {
            if (_video == null) return;
            if (_video.isPlaying) return;
            var path = EntryClipConfig.ResolveClipPath(_clipConfig);
            _video.url = path;
            _video.Play();
        }

        private void StopVideo()
        {
            if (_video != null && _video.isPlaying) _video.Stop();
        }

        private void PlaceCamera(string nodeId, bool combat)
        {
            var target = NodeWorld(nodeId);
            foreach (var player in FindObjectsByType<RiftW1PlayerController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                player.transform.position = target;
            }

            var rig = FindFirstObjectByType<RiftW1CameraRig>();
            if (rig != null)
            {
                rig.enabled = true;
                rig.Distance = combat ? 7.2f : 11.5f;
                rig.Height = combat ? 3.2f : 4.4f;
                rig.SetPitch(combat ? 16f : 22f);
                rig.SnapBehindTarget();
                return;
            }

            var cam = Camera.main;
            if (cam == null) return;
            cam.enabled = true;
            cam.transform.position = target + new Vector3(0f, combat ? 3.4f : 8.5f, combat ? -7.2f : -12f);
            cam.transform.LookAt(target + Vector3.up * 1.4f);
        }

        private static Vector3 NodeWorld(string nodeId)
        {
            switch (nodeId)
            {
                case RiftNodeIds.Bone: return RiftW1Layout.Site1BonePlain + Vector3.up;
                case RiftNodeIds.Cliff: return Vector3.Lerp(RiftW1Layout.Site1BonePlain, RiftW1Layout.Site2MirrorWall, 0.55f) + Vector3.up;
                case RiftNodeIds.Mirror: return RiftW1Layout.Site2MirrorWall + Vector3.up;
                default: return RiftW1Layout.Spawn;
            }
        }

        private void Build()
        {
            var canvasGo = new GameObject("NodeMapCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 40;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 2340f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var top = Panel(canvasGo.transform, "TopBar", new Color(0.06f, 0.08f, 0.13f, 0.84f));
            top.anchorMin = new Vector2(0f, 1f);
            top.anchorMax = new Vector2(1f, 1f);
            top.pivot = new Vector2(0.5f, 1f);
            top.anchoredPosition = new Vector2(0f, -80f);
            top.sizeDelta = new Vector2(-48f, 96f);
            _title = Label(top, "Title", PlayerFacingCopy.PlayerTitle, 36, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_title.rectTransform);

            _cgRoot = Panel(canvasGo.transform, "CgRoot", new Color(0f, 0f, 0f, 0.0f));
            Stretch(_cgRoot);
            _videoImage = new GameObject("EntryClip", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            _videoImage.transform.SetParent(_cgRoot, false);
            Stretch(_videoImage.rectTransform);
            _videoImage.color = Color.white;
            _videoRt = new RenderTexture(720, 1280, 0);
            _videoImage.texture = _videoRt;
            _video = gameObject.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.isLooping = true;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.targetTexture = _videoRt;
            _video.audioOutputMode = VideoAudioOutputMode.None;

            var textPanel = Panel(_cgRoot, "NovelPanel", new Color(0.05f, 0.06f, 0.09f, 0.88f));
            textPanel.anchorMin = new Vector2(0f, 0f);
            textPanel.anchorMax = new Vector2(1f, 0f);
            textPanel.pivot = new Vector2(0.5f, 0f);
            textPanel.anchoredPosition = new Vector2(0f, 160f);
            textPanel.sizeDelta = new Vector2(-48f, 420f);
            _body = Label(textPanel, "NovelText", string.Empty, 36, FontStyle.Normal, new Color(0.95f, 0.95f, 0.93f), TextAnchor.UpperLeft);
            Stretch(_body.rectTransform);
            _body.rectTransform.offsetMin = new Vector2(28f, 28f);
            _body.rectTransform.offsetMax = new Vector2(-28f, -28f);
            _body.horizontalOverflow = HorizontalWrapMode.Wrap;
            _body.verticalOverflow = VerticalWrapMode.Overflow;
            _body.alignByGeometry = false;

            var tapCatcher = Panel(_cgRoot, "TapCatcher", new Color(0f, 0f, 0f, 0.01f));
            Stretch(tapCatcher);
            var tapBtn = tapCatcher.gameObject.AddComponent<Button>();
            tapBtn.targetGraphic = tapCatcher.GetComponent<Image>();
            tapBtn.onClick.AddListener(() =>
            {
                _boot.Session.TapAdvance();
                Refresh();
            });

            _nodeRoot = new GameObject("NodeRoot", typeof(RectTransform)).GetComponent<RectTransform>();
            _nodeRoot.SetParent(canvasGo.transform, false);
            Stretch(_nodeRoot);
            CreateNodeButton(RiftNodeIds.Spawn, new Vector2(0.50f, 0.22f));
            CreateNodeButton(RiftNodeIds.Bone, new Vector2(0.50f, 0.42f));

            _fightButton = MakeButton(canvasGo.transform, "Fight", "迎戰", new Vector2(0.5f, 0.12f), new Vector2(280f, 88f), () =>
            {
                _boot.Session.StartFight();
                Refresh();
            });

            _combatRoot = Panel(canvasGo.transform, "CombatRoot", new Color(0.05f, 0.06f, 0.10f, 0.78f));
            _combatRoot.anchorMin = new Vector2(0f, 0f);
            _combatRoot.anchorMax = new Vector2(1f, 0.42f);
            _combatRoot.offsetMin = Vector2.zero;
            _combatRoot.offsetMax = Vector2.zero;
            _combatStatus = Label(_combatRoot, "CombatStatus", string.Empty, 30, FontStyle.Bold, Color.white, TextAnchor.UpperCenter);
            _combatStatus.rectTransform.anchorMin = new Vector2(0f, 1f);
            _combatStatus.rectTransform.anchorMax = new Vector2(1f, 1f);
            _combatStatus.rectTransform.pivot = new Vector2(0.5f, 1f);
            _combatStatus.rectTransform.anchoredPosition = new Vector2(0f, -24f);
            _combatStatus.rectTransform.sizeDelta = new Vector2(-40f, 48f);

            var guardBg = Panel(_combatRoot, "GuardBg", new Color(0.2f, 0.2f, 0.22f, 1f));
            guardBg.anchorMin = new Vector2(0.1f, 1f);
            guardBg.anchorMax = new Vector2(0.9f, 1f);
            guardBg.pivot = new Vector2(0.5f, 1f);
            guardBg.anchoredPosition = new Vector2(0f, -84f);
            guardBg.sizeDelta = new Vector2(0f, 28f);
            _guardFill = Panel(guardBg, "GuardFill", new Color(0.75f, 0.28f, 0.22f, 1f)).GetComponent<Image>();
            _guardFill.type = Image.Type.Filled;
            _guardFill.fillMethod = Image.FillMethod.Horizontal;
            Stretch(_guardFill.rectTransform);

            _orbText = Label(_combatRoot, "Orbs", "珠 0", 30, FontStyle.Bold, new Color(0.85f, 0.9f, 1f), TextAnchor.MiddleCenter);
            _orbText.rectTransform.anchorMin = new Vector2(0f, 0.55f);
            _orbText.rectTransform.anchorMax = new Vector2(1f, 0.7f);
            _orbText.rectTransform.offsetMin = Vector2.zero;
            _orbText.rectTransform.offsetMax = Vector2.zero;

            MakeButton(_combatRoot, "BasicAttack", ElementCatalog.BasicAttackLabel, new Vector2(0.28f, 0.28f), new Vector2(280f, 96f), () =>
            {
                _boot.Session.CombatBasicAttack();
                Refresh();
            });
            MakeButton(_combatRoot, "AbilityCard", ElementCatalog.AbilityCardLabel, new Vector2(0.72f, 0.28f), new Vector2(280f, 96f), () =>
            {
                _boot.Session.CombatAbilityCard();
                Refresh();
            });
            _retryButton = MakeButton(_combatRoot, "Retry", PlayerFacingCopy.RetryLabel, new Vector2(0.5f, 0.08f), new Vector2(280f, 80f), () =>
            {
                if (_boot.Session.Combat != null && _boot.Session.Combat.Phase == CombatPhase.Defeat)
                {
                    _boot.Session.CombatRetry();
                }
                else
                {
                    _boot.Session.LeaveCombat();
                }
                Refresh();
            });

            _skipButton = MakeButton(canvasGo.transform, "Skip", PlayerFacingCopy.SkipLabel, new Vector2(0.86f, 0.93f), new Vector2(160f, 72f), () =>
            {
                _boot.Session.SkipCg();
                Refresh();
            });
            _replayButton = MakeButton(canvasGo.transform, "Replay", PlayerFacingCopy.ReplayLabel, new Vector2(0.86f, 0.93f), new Vector2(160f, 72f), () =>
            {
                _boot.Session.ReplayLastCg();
                Refresh();
            });

            _hint = Label(canvasGo.transform, "Hint", string.Empty, 26, FontStyle.Normal, new Color(0.9f, 0.9f, 0.88f), TextAnchor.MiddleCenter);
            _hint.rectTransform.anchorMin = new Vector2(0f, 0f);
            _hint.rectTransform.anchorMax = new Vector2(1f, 0f);
            _hint.rectTransform.pivot = new Vector2(0.5f, 0f);
            _hint.rectTransform.anchoredPosition = new Vector2(0f, 36f);
            _hint.rectTransform.sizeDelta = new Vector2(-40f, 48f);
        }

        private void CreateNodeButton(string nodeId, Vector2 anchor)
        {
            var label = _boot != null ? nodeId : nodeId;
            var graph = new RiftNodeGraph();
            label = graph.Get(nodeId).PlayerLabel;
            var btn = MakeButton(_nodeRoot, "Node_" + nodeId, label, anchor, new Vector2(200f, 80f), () =>
            {
                _boot.Session.TryTapNode(nodeId);
                Refresh();
            });
            _nodeButtons[nodeId] = btn;
        }

        private Button MakeButton(Transform parent, string name, string text, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction click)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = new Color(0.16f, 0.22f, 0.32f, 0.92f);
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(click);
            var label = Label(go.transform, "Label", text, 28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(label.rectTransform);
            return btn;
        }

        private RectTransform Panel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private Text Label(Transform parent, string name, string content, int size, FontStyle style, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = _font;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = align;
            text.text = content;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Font ResolveFont()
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
    }
}
