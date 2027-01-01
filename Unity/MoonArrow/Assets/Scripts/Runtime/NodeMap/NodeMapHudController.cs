using System.Collections.Generic;
using System.IO;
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
    /// 節點地圖、CG 佔位圖、台詞佔位、進入世界片段播放器、簡單戰鬥。無 D-pad。
    /// </summary>
    public sealed class NodeMapHudController : MonoBehaviour
    {
        private NodeMapPrototypeBootstrap _boot;
        private Font _font;
        private Canvas _canvas;
        private Text _title;
        private Text _body;
        private Text _hint;
        private Text _cgLabel;
        private Text _shotLabel;
        private Text _noteLabel;
        private RectTransform _nodeRoot;
        private RectTransform _combatRoot;
        private RectTransform _cgRoot;
        private RawImage _videoImage;
        private RawImage _cgImage;
        private VideoPlayer _video;
        private RenderTexture _videoRt;
        private Texture2D _cgTexture;
        private string _loadedCgPath;
        private Text _combatStatus;
        private Text _orbText;
        private RectTransform _hpFill;
        private readonly Dictionary<string, Button> _nodeButtons = new Dictionary<string, Button>();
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
            if (_cgTexture != null) Destroy(_cgTexture);
        }

        public void Refresh()
        {
            if (_boot == null || _boot.Session == null) return;
            var session = _boot.Session;
            _title.text = PlayerFacingCopy.PlayerTitle;

            var entry = session.Screen == PrototypeScreen.EntryClip;
            var cg = session.Screen == PrototypeScreen.Cg;
            var dialogue = session.Screen == PrototypeScreen.Dialogue;
            var story = entry || cg || dialogue;
            var map = session.Screen == PrototypeScreen.NodeMap;
            var combat = session.Screen == PrototypeScreen.Combat;
            _cgRoot.gameObject.SetActive(story);
            _nodeRoot.gameObject.SetActive(map);
            _combatRoot.gameObject.SetActive(combat);
            _skipButton.gameObject.SetActive(story);
            _replayButton.gameObject.SetActive(!story && session.OpeningDone);

            if (story) ShowStory(session);
            var storyBg = _cgRoot.GetComponent<UnityEngine.UI.Image>();
            if (storyBg != null)
            {
                storyBg.color = dialogue ? new Color(0.07f, 0.08f, 0.11f, 1f) : new Color(0f, 0f, 0f, 0f);
            }
            if (map) ShowMap(session);
            if (combat) ShowCombat(session);
            var stage = GetComponent<CombatPlaceholderStage>();
            if (stage != null)
            {
                var phase = session.Combat != null ? session.Combat.Phase : CombatPhase.Fighting;
                stage.Show(combat, phase);
            }

            PlaceCamera(session, combat, stage);
            Debug.developerConsoleVisible = false;
        }

        private void ShowStory(PrototypeSession session)
        {
            var entry = session.Screen == PrototypeScreen.EntryClip;
            _videoImage.gameObject.SetActive(entry);
            _cgImage.gameObject.SetActive(session.Screen == PrototypeScreen.Cg);
            _cgLabel.gameObject.SetActive(false);
            _shotLabel.gameObject.SetActive(false);
            _noteLabel.gameObject.SetActive(false);
            _body.transform.parent.gameObject.SetActive(session.Screen == PrototypeScreen.Dialogue);

            if (entry)
            {
                _body.text = string.Empty;
                _hint.text = _clipConfig.placeholderLabel;
                _cgLabel.text = string.Empty;
                EnsureVideoPlaying();
                return;
            }

            StopVideo();
            var step = session.CurrentStep;
            if (session.Screen == PrototypeScreen.Cg && step != null)
            {
                LoadCg(step.ImageRelativePath);
                _cgLabel.text = step.CgLabel;
                _shotLabel.text = step.ShotName;
                _body.text = string.Empty;
            }
            else
            {
                _cgImage.texture = null;
                _cgLabel.text = string.Empty;
                _shotLabel.text = string.Empty;
                _body.text = step != null ? step.DialogueText : PlayerFacingCopy.DialoguePlaceholder;
            }

            _hint.text = PlayerFacingCopy.TapHint;
        }

        private void ShowMap(PrototypeSession session)
        {
            StopVideo();
            _body.text = string.Empty;
            _hint.text = session.Travel.CanLeaveCurrentNode() ? "點下一個停留點" : "先完成這裡";
            var travel = session.Travel;
            foreach (var pair in _nodeButtons)
            {
                var open = travel.IsOpen(pair.Key);
                pair.Value.gameObject.SetActive(open);
                var canTap = false;
                foreach (var id in travel.TappableNeighbors())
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
            var fill = CombatHudSync.HealthFill(fight.PlayerHp, ProvisionalCombatTuning.PlayerHp);
            _hpFill.anchorMin = new Vector2(0f, 0f);
            _hpFill.anchorMax = new Vector2(fill, 1f);
            _hpFill.offsetMin = Vector2.zero;
            _hpFill.offsetMax = Vector2.zero;
            var phase = fight.Phase == CombatPhase.Break ? PlayerFacingCopy.BreakLabel : fight.FoeLabel;
            _combatStatus.text = phase + "  防護 " + fight.Guard + "  身 " + fight.PlayerHp;
            _hint.text = fight.Phase == CombatPhase.Defeat ? PlayerFacingCopy.RetryLabel : "點基本攻擊取得珠，再打出能力卡";
            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(fight.Phase == CombatPhase.Defeat);
            }
        }

        private void LoadCg(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            if (_loadedCgPath == relativePath && _cgTexture != null)
            {
                _cgImage.texture = _cgTexture;
                return;
            }

            var path = Path.Combine(Application.streamingAssetsPath, relativePath);
            if (!File.Exists(path)) return;
            var bytes = File.ReadAllBytes(path);
            if (_cgTexture == null) _cgTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            _cgTexture.LoadImage(bytes);
            _cgImage.texture = _cgTexture;
            _loadedCgPath = relativePath;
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

        private void PlaceCamera(PrototypeSession session, bool combat, CombatPlaceholderStage stage)
        {
            var rig = FindFirstObjectByType<RiftW1CameraRig>();
            var cam = Camera.main;
            if (combat && stage != null && cam != null)
            {
                if (rig != null) rig.enabled = false;
                stage.FrameCombatCamera(cam);
                return;
            }

            var target = NodeWorld(session.Travel.CurrentNodeId);
            foreach (var player in FindObjectsByType<RiftW1PlayerController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                player.transform.position = target;
            }

            if (rig != null)
            {
                rig.enabled = true;
                rig.Distance = 11.5f;
                rig.Height = 4.4f;
                rig.SetPitch(22f);
                rig.SnapBehindTarget();
                return;
            }

            if (cam == null) return;
            cam.enabled = true;
            cam.transform.position = target + new Vector3(0f, 8.5f, -12f);
            cam.transform.LookAt(target + Vector3.up * 1.4f);
        }

        private static Vector3 NodeWorld(string nodeId)
        {
            switch (nodeId)
            {
                case RiftNodeIds.Bone: return RiftW1Layout.Site1BonePlain + Vector3.up;
                case RiftNodeIds.Mirror: return RiftW1Layout.Site2MirrorWall + Vector3.up;
                default: return RiftW1Layout.Site1BonePlain + Vector3.up;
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

            _cgImage = new GameObject("CgImage", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            _cgImage.transform.SetParent(_cgRoot, false);
            Stretch(_cgImage.rectTransform);
            _cgImage.color = Color.white;

            _cgLabel = Label(_cgRoot, "CgLabel", string.Empty, 64, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            _cgLabel.rectTransform.anchorMin = new Vector2(0f, 0.62f);
            _cgLabel.rectTransform.anchorMax = new Vector2(1f, 0.74f);
            _cgLabel.rectTransform.offsetMin = Vector2.zero;
            _cgLabel.rectTransform.offsetMax = Vector2.zero;

            _shotLabel = Label(_cgRoot, "ShotLabel", string.Empty, 32, FontStyle.Normal, new Color(0.95f, 0.95f, 0.9f), TextAnchor.MiddleCenter);
            _shotLabel.rectTransform.anchorMin = new Vector2(0.06f, 0.50f);
            _shotLabel.rectTransform.anchorMax = new Vector2(0.94f, 0.62f);
            _shotLabel.rectTransform.offsetMin = Vector2.zero;
            _shotLabel.rectTransform.offsetMax = Vector2.zero;

            _noteLabel = Label(_cgRoot, "NoteLabel", string.Empty, 30, FontStyle.Bold, new Color(0.95f, 0.82f, 0.42f), TextAnchor.MiddleCenter);
            _noteLabel.rectTransform.anchorMin = new Vector2(0.1f, 0.44f);
            _noteLabel.rectTransform.anchorMax = new Vector2(0.9f, 0.50f);
            _noteLabel.rectTransform.offsetMin = Vector2.zero;
            _noteLabel.rectTransform.offsetMax = Vector2.zero;

            var textPanel = Panel(_cgRoot, "NovelPanel", new Color(0.05f, 0.06f, 0.09f, 0.88f));
            textPanel.anchorMin = new Vector2(0f, 0f);
            textPanel.anchorMax = new Vector2(1f, 0f);
            textPanel.pivot = new Vector2(0.5f, 0f);
            textPanel.anchoredPosition = new Vector2(0f, 160f);
            textPanel.sizeDelta = new Vector2(-48f, 280f);
            _body = Label(textPanel, "NovelText", string.Empty, 40, FontStyle.Normal, new Color(0.95f, 0.95f, 0.93f), TextAnchor.MiddleCenter);
            Stretch(_body.rectTransform);
            _body.rectTransform.offsetMin = new Vector2(28f, 28f);
            _body.rectTransform.offsetMax = new Vector2(-28f, -28f);
            _body.horizontalOverflow = HorizontalWrapMode.Wrap;
            _body.verticalOverflow = VerticalWrapMode.Overflow;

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
            CreateNodeButton(RiftNodeIds.Bone, new Vector2(0.50f, 0.42f));
            CreateNodeButton(RiftNodeIds.Mirror, new Vector2(0.50f, 0.58f));

            _combatRoot = Panel(canvasGo.transform, "CombatRoot", new Color(0.05f, 0.06f, 0.10f, 0.82f));
            _combatRoot.anchorMin = new Vector2(0f, 0f);
            _combatRoot.anchorMax = new Vector2(1f, 0.34f);
            _combatRoot.offsetMin = Vector2.zero;
            _combatRoot.offsetMax = Vector2.zero;
            _combatStatus = Label(_combatRoot, "CombatStatus", string.Empty, 30, FontStyle.Bold, Color.white, TextAnchor.UpperCenter);
            _combatStatus.rectTransform.anchorMin = new Vector2(0f, 1f);
            _combatStatus.rectTransform.anchorMax = new Vector2(1f, 1f);
            _combatStatus.rectTransform.pivot = new Vector2(0.5f, 1f);
            _combatStatus.rectTransform.anchoredPosition = new Vector2(0f, -18f);
            _combatStatus.rectTransform.sizeDelta = new Vector2(-40f, 44f);

            var hpBg = Panel(_combatRoot, "HpBg", new Color(0.2f, 0.2f, 0.22f, 1f));
            hpBg.anchorMin = new Vector2(0.1f, 1f);
            hpBg.anchorMax = new Vector2(0.9f, 1f);
            hpBg.pivot = new Vector2(0.5f, 1f);
            hpBg.anchoredPosition = new Vector2(0f, -70f);
            hpBg.sizeDelta = new Vector2(0f, 28f);
            _hpFill = Panel(hpBg, "HpFill", new Color(0.75f, 0.28f, 0.22f, 1f));
            Stretch(_hpFill);

            _orbText = Label(_combatRoot, "Orbs", "珠 0", 30, FontStyle.Bold, new Color(0.85f, 0.9f, 1f), TextAnchor.MiddleCenter);
            _orbText.rectTransform.anchorMin = new Vector2(0f, 0.52f);
            _orbText.rectTransform.anchorMax = new Vector2(1f, 0.68f);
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
            var graph = new RiftNodeGraph();
            var label = graph.Get(nodeId).PlayerLabel;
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
