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
    /// 節點地圖、白盒鏡頭 CG、底部字幕、即時戰鬥 HUD。無 D-pad、無立繪、無文字框。
    /// </summary>
    public sealed class NodeMapHudController : MonoBehaviour
    {
        private NodeMapPrototypeBootstrap _boot;
        private Font _font;
        private Canvas _canvas;
        private RectTransform _safeRoot;
        private Text _title;
        private Text _speaker;
        private Text _subtitle;
        private Text _hint;
        private RectTransform _nodeRoot;
        private RectTransform _combatRoot;
        private RectTransform _storyRoot;
        private RawImage _videoImage;
        private VideoPlayer _video;
        private RenderTexture _videoRt;
        private Text _playerHpText;
        private RectTransform _playerHpFill;
        private RectTransform _enemyHud;
        private RectTransform _enemyHpFill;
        private readonly Image[] _breakSegments = new Image[6];
        private Text _breakBanner;
        private Text _orbText;
        private readonly Image[] _orbPips = new Image[8];
        private readonly Dictionary<string, Button> _nodeButtons = new Dictionary<string, Button>();
        private Button _skipButton;
        private Button _retryButton;
        private Button _card0;
        private Button _card1;
        private Image _card0Image;
        private Image _card1Image;
        private Image _flash;
        private Image _fade;
        private EntryClipConfigData _clipConfig;
        private PrototypeScreen _shownScreen = PrototypeScreen.EntryClip;
        private string _shownStepId;
        private float _shotTime;
        private float _inputLockUntil;
        private float _card0ReadyAt;
        private float _card1ReadyAt;
        private float _basicReadyAt;
        private float _flashAge = -1f;
        private float _fadeAge = -1f;
        private bool _fadeOut;
        private bool _pendingCombatFlash;
        private int _seenDamageSerial;
        private readonly List<FloatText> _floats = new List<FloatText>();

        private struct FloatText
        {
            public Text Label;
            public float Age;
            public Vector3 World;
        }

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
            TickPresentation();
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

            var entry = session.Screen == PrototypeScreen.EntryClip;
            var cg = session.Screen == PrototypeScreen.Cg;
            var dialogue = session.Screen == PrototypeScreen.Dialogue;
            var story = entry || cg || dialogue;
            var map = session.Screen == PrototypeScreen.NodeMap;
            var combat = session.Screen == PrototypeScreen.Combat;
            _storyRoot.gameObject.SetActive(story);
            _nodeRoot.gameObject.SetActive(map);
            _combatRoot.gameObject.SetActive(combat);
            _skipButton.gameObject.SetActive(story);
            _title.transform.parent.gameObject.SetActive(!combat);

            if (story) ShowStory(session);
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

        private void TickPresentation()
        {
            if (_boot == null || _boot.Session == null) return;
            var session = _boot.Session;
            var stepId = session.CurrentStep != null ? session.CurrentStep.Id : session.Screen.ToString();
            if (session.Screen != _shownScreen || stepId != _shownStepId)
            {
                var enteringCombat = session.Screen == PrototypeScreen.Combat && _shownScreen != PrototypeScreen.Combat;
                var leavingCombat = _shownScreen == PrototypeScreen.Combat && session.Screen != PrototypeScreen.Combat;
                _shownScreen = session.Screen;
                _shownStepId = stepId;
                _shotTime = 0f;
                _inputLockUntil = Time.unscaledTime + 0.28f;
                if (enteringCombat)
                {
                    _pendingCombatFlash = true;
                    _flashAge = 0f;
                }
                else if (leavingCombat)
                {
                    _fadeAge = 0f;
                    _fadeOut = false;
                }
                else
                {
                    _fadeAge = 0f;
                    _fadeOut = false;
                }
            }

            _shotTime += Time.unscaledDeltaTime;
            TickFlash();
            TickFade();
            TickFloats();
        }

        private void ShowStory(PrototypeSession session)
        {
            var entry = session.Screen == PrototypeScreen.EntryClip;
            _videoImage.gameObject.SetActive(entry);
            if (entry)
            {
                _speaker.text = string.Empty;
                _subtitle.text = _clipConfig.placeholderLabel;
                _hint.text = PlayerFacingCopy.TapHint;
                EnsureVideoPlaying();
                return;
            }

            StopVideo();
            var step = session.CurrentStep;
            if (session.Screen == PrototypeScreen.Cg && step != null)
            {
                _speaker.text = string.IsNullOrEmpty(step.CgLabel) ? PlayerFacingCopy.ShotSpeaker : step.CgLabel;
                var line = step.ShotName;
                if (!string.IsNullOrEmpty(step.ProvisionalNote))
                {
                    line = line + "  " + step.ProvisionalNote;
                }

                _subtitle.text = line;
            }
            else
            {
                _speaker.text = PlayerFacingCopy.NarratorName;
                _subtitle.text = step != null ? step.DialogueText : PlayerFacingCopy.DialoguePlaceholder;
            }

            _hint.text = PlayerFacingCopy.TapHint;
        }

        private void ShowMap(PrototypeSession session)
        {
            StopVideo();
            _speaker.text = string.Empty;
            _subtitle.text = string.Empty;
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
            _speaker.text = string.Empty;
            _subtitle.text = string.Empty;
            _hint.text = fight.Phase == CombatPhase.Defeat ? PlayerFacingCopy.RetryLabel : string.Empty;

            var playerFill = CombatHudSync.HealthFill(fight.PlayerHp, ProvisionalCombatTuning.PlayerHp);
            _playerHpFill.anchorMin = Vector2.zero;
            _playerHpFill.anchorMax = new Vector2(playerFill, 1f);
            _playerHpFill.offsetMin = Vector2.zero;
            _playerHpFill.offsetMax = Vector2.zero;
            _playerHpText.text = fight.PlayerHp.ToString();

            var enemyFill = CombatHudSync.HealthFill(fight.EnemyHp, ProvisionalCombatTuning.EnemyHp);
            _enemyHpFill.anchorMin = Vector2.zero;
            _enemyHpFill.anchorMax = new Vector2(enemyFill, 1f);
            _enemyHpFill.offsetMin = Vector2.zero;
            _enemyHpFill.offsetMax = Vector2.zero;
            for (var i = 0; i < _breakSegments.Length; i++)
            {
                _breakSegments[i].color = i < fight.Guard
                    ? new Color(0.95f, 0.55f, 0.16f, 1f)
                    : new Color(0.22f, 0.14f, 0.08f, 0.9f);
            }
            _breakBanner.gameObject.SetActive(fight.Phase == CombatPhase.Break);
            _breakBanner.text = PlayerFacingCopy.BreakLabel;

            _orbText.text = ElementCatalog.UndeterminedOrbLabel;
            for (var i = 0; i < _orbPips.Length; i++)
            {
                _orbPips[i].color = i < fight.Orbs
                    ? new Color(0.72f, 0.86f, 1f, 0.95f)
                    : new Color(0.18f, 0.2f, 0.24f, 0.8f);
            }

            RefreshCard(_card0, _card0Image, 0, fight, _card0ReadyAt);
            RefreshCard(_card1, _card1Image, 1, fight, _card1ReadyAt);
            PlaceEnemyHud();
            SpawnDamageIfNeeded(fight);

            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(fight.Phase == CombatPhase.Defeat);
            }
        }

        private void RefreshCard(Button button, Image image, int index, SimpleCombatSession fight, float readyAt)
        {
            var cost = SimpleCombatSession.CardCost(index);
            var cooling = Time.unscaledTime < readyAt;
            var canUse = !cooling && fight.Orbs >= cost && fight.Phase != CombatPhase.Victory && fight.Phase != CombatPhase.Defeat;
            button.interactable = canUse;
            image.color = canUse
                ? new Color(0.18f, 0.28f, 0.42f, 0.94f)
                : new Color(0.12f, 0.13f, 0.16f, 0.72f);
        }

        private void PlaceEnemyHud()
        {
            var stage = GetComponent<CombatPlaceholderStage>();
            var cam = Camera.main;
            if (stage == null || cam == null || _enemyHud == null) return;
            var screen = cam.WorldToScreenPoint(stage.EnemyHeadPoint + Vector3.up * 0.35f);
            if (screen.z < 0f)
            {
                _enemyHud.gameObject.SetActive(false);
                return;
            }

            _enemyHud.gameObject.SetActive(true);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _combatRoot, screen, null, out var local);
            _enemyHud.anchoredPosition = local + new Vector2(0f, 36f);
            if (_breakBanner.gameObject.activeSelf)
            {
                _breakBanner.rectTransform.anchoredPosition = local + new Vector2(0f, 92f);
            }
        }

        private void SpawnDamageIfNeeded(SimpleCombatSession fight)
        {
            if (fight.ActionSerial == _seenDamageSerial) return;
            _seenDamageSerial = fight.ActionSerial;
            if (fight.LastDamageDealt <= 0) return;
            var stage = GetComponent<CombatPlaceholderStage>();
            if (stage == null) return;
            var go = new GameObject("DamageFloat", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(_combatRoot, false);
            var text = go.GetComponent<Text>();
            text.font = _font;
            text.fontSize = fight.Phase == CombatPhase.Break || fight.LastDamageDealt >= 8 ? 54 : 36;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = fight.LastDamageDealt >= 8 ? new Color(1f, 0.86f, 0.32f) : Color.white;
            text.text = fight.LastDamageDealt.ToString();
            text.raycastTarget = false;
            var rect = text.rectTransform;
            rect.sizeDelta = new Vector2(160f, 64f);
            _floats.Add(new FloatText
            {
                Label = text,
                Age = 0f,
                World = stage.EnemyHeadPoint
            });
        }

        private void TickFloats()
        {
            var cam = Camera.main;
            for (var i = _floats.Count - 1; i >= 0; i--)
            {
                var item = _floats[i];
                if (item.Label == null)
                {
                    _floats.RemoveAt(i);
                    continue;
                }

                item.Age += Time.unscaledDeltaTime;
                item.World += Vector3.up * Time.unscaledDeltaTime * 0.8f;
                if (cam != null)
                {
                    var screen = cam.WorldToScreenPoint(item.World);
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(_combatRoot, screen, null, out var local);
                    item.Label.rectTransform.anchoredPosition = local;
                }

                var c = item.Label.color;
                c.a = 1f - Mathf.Clamp01(item.Age / 0.95f);
                item.Label.color = c;
                _floats[i] = item;
                if (item.Age >= 0.95f)
                {
                    Destroy(item.Label.gameObject);
                    _floats.RemoveAt(i);
                }
            }
        }

        private void TickFlash()
        {
            if (_flash == null) return;
            if (_flashAge < 0f)
            {
                _flash.color = new Color(1f, 1f, 1f, 0f);
                return;
            }

            _flashAge += Time.unscaledDeltaTime;
            var a = _flashAge < 0.08f ? 1f : Mathf.Clamp01(1f - (_flashAge - 0.08f) / 0.22f);
            _flash.color = new Color(1f, 1f, 1f, a);
            if (_flashAge >= 0.32f)
            {
                _flashAge = -1f;
                _pendingCombatFlash = false;
            }
        }

        private void TickFade()
        {
            if (_fade == null) return;
            if (_fadeAge < 0f)
            {
                if (!_pendingCombatFlash) _fade.color = new Color(0f, 0f, 0f, 0f);
                return;
            }

            _fadeAge += Time.unscaledDeltaTime;
            var a = Mathf.Clamp01(1f - _fadeAge / 0.28f);
            _fade.color = new Color(0f, 0f, 0f, a * 0.85f);
            if (_fadeAge >= 0.28f) _fadeAge = -1f;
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
            if (rig != null) rig.enabled = false;
            if (cam == null || stage == null) return;

            if (combat)
            {
                stage.FrameCombatCamera(cam);
                return;
            }

            if (session.Screen == PrototypeScreen.NodeMap)
            {
                stage.FrameMapCamera(cam);
                return;
            }

            var shotId = "cg1";
            if (session.Screen == PrototypeScreen.EntryClip) shotId = "cg1";
            else if (session.CurrentStep != null && session.CurrentStep.Kind == NodeStepKind.Cg)
            {
                shotId = session.CurrentStep.CgId;
            }
            else if (!string.IsNullOrEmpty(session.LastCgId))
            {
                shotId = session.LastCgId;
            }

            stage.FrameStoryCamera(cam, shotId, _shotTime);
        }

        private bool InputLocked()
        {
            return Time.unscaledTime < _inputLockUntil;
        }

        private void TryAdvanceStory()
        {
            if (InputLocked()) return;
            _boot.Session.TapAdvance();
            _inputLockUntil = Time.unscaledTime + 0.28f;
            Refresh();
        }

        private void TryBasicAttack()
        {
            if (_boot.Session.Screen != PrototypeScreen.Combat) return;
            if (_boot.Session.Combat == null) return;
            if (_boot.Session.Combat.Phase == CombatPhase.Victory || _boot.Session.Combat.Phase == CombatPhase.Defeat) return;
            if (Time.unscaledTime < _basicReadyAt) return;
            var director = GetComponent<CombatDirector>();
            if (director != null && director.DefeatPlaying) return;
            _basicReadyAt = Time.unscaledTime + 0.32f;
            _boot.Session.CombatBasicAttack();
            Refresh();
        }

        private void TryPlayCard(int index)
        {
            if (_boot.Session.Combat == null) return;
            var readyAt = index == 1 ? _card1ReadyAt : _card0ReadyAt;
            if (Time.unscaledTime < readyAt) return;
            var before = _boot.Session.Combat.Orbs;
            _boot.Session.CombatAbilityCard(index);
            if (_boot.Session.Combat.Orbs < before)
            {
                if (index == 1) _card1ReadyAt = Time.unscaledTime + 3.2f;
                else _card0ReadyAt = Time.unscaledTime + 2.4f;
            }

            Refresh();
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

            var safeGo = new GameObject("SafeArea", typeof(RectTransform));
            safeGo.transform.SetParent(canvasGo.transform, false);
            _safeRoot = safeGo.GetComponent<RectTransform>();
            Stretch(_safeRoot);
            safeGo.AddComponent<SafeAreaFitter>();

            var top = Panel(_safeRoot, "TopBar", new Color(0.06f, 0.08f, 0.13f, 0.72f));
            top.anchorMin = new Vector2(0f, 1f);
            top.anchorMax = new Vector2(1f, 1f);
            top.pivot = new Vector2(0.5f, 1f);
            top.anchoredPosition = Vector2.zero;
            top.sizeDelta = new Vector2(-24f, 72f);
            _title = Label(top, "Title", PlayerFacingCopy.PlayerTitle, 32, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_title.rectTransform);

            _storyRoot = Panel(canvasGo.transform, "StoryRoot", new Color(0f, 0f, 0f, 0f));
            Stretch(_storyRoot);
            _videoImage = new GameObject("EntryClip", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            _videoImage.transform.SetParent(_storyRoot, false);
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

            var tapCatcher = Panel(_storyRoot, "TapCatcher", new Color(0f, 0f, 0f, 0.01f));
            Stretch(tapCatcher);
            var tapBtn = tapCatcher.gameObject.AddComponent<Button>();
            tapBtn.targetGraphic = tapCatcher.GetComponent<Image>();
            tapBtn.onClick.AddListener(TryAdvanceStory);

            _speaker = Label(_safeRoot, "Speaker", string.Empty, 24, FontStyle.Normal, new Color(0.86f, 0.86f, 0.8f), TextAnchor.MiddleCenter);
            _speaker.rectTransform.anchorMin = new Vector2(0.1f, 0f);
            _speaker.rectTransform.anchorMax = new Vector2(0.9f, 0f);
            _speaker.rectTransform.pivot = new Vector2(0.5f, 0f);
            _speaker.rectTransform.anchoredPosition = new Vector2(0f, 168f);
            _speaker.rectTransform.sizeDelta = new Vector2(0f, 36f);

            _subtitle = Label(_safeRoot, "Subtitle", string.Empty, 36, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);
            _subtitle.rectTransform.anchorMin = new Vector2(0.08f, 0f);
            _subtitle.rectTransform.anchorMax = new Vector2(0.92f, 0f);
            _subtitle.rectTransform.pivot = new Vector2(0.5f, 0f);
            _subtitle.rectTransform.anchoredPosition = new Vector2(0f, 88f);
            _subtitle.rectTransform.sizeDelta = new Vector2(0f, 80f);
            _subtitle.horizontalOverflow = HorizontalWrapMode.Wrap;
            _subtitle.verticalOverflow = VerticalWrapMode.Overflow;

            _nodeRoot = new GameObject("NodeRoot", typeof(RectTransform)).GetComponent<RectTransform>();
            _nodeRoot.SetParent(_safeRoot, false);
            Stretch(_nodeRoot);
            CreateNodeButton(RiftNodeIds.Bone, new Vector2(0.50f, 0.42f));
            CreateNodeButton(RiftNodeIds.Mirror, new Vector2(0.50f, 0.58f));

            _combatRoot = new GameObject("CombatRoot", typeof(RectTransform)).GetComponent<RectTransform>();
            _combatRoot.SetParent(canvasGo.transform, false);
            Stretch(_combatRoot);

            var combatTap = Panel(_combatRoot, "CombatTap", new Color(0f, 0f, 0f, 0.01f));
            Stretch(combatTap);
            var combatBtn = combatTap.gameObject.AddComponent<Button>();
            combatBtn.targetGraphic = combatTap.GetComponent<Image>();
            combatBtn.onClick.AddListener(TryBasicAttack);

            var combatSafe = new GameObject("CombatSafe", typeof(RectTransform));
            combatSafe.transform.SetParent(_combatRoot, false);
            var combatSafeRect = combatSafe.GetComponent<RectTransform>();
            Stretch(combatSafeRect);
            combatSafe.AddComponent<SafeAreaFitter>();

            var hpBg = Panel(combatSafeRect, "PlayerHpBg", new Color(0.08f, 0.1f, 0.1f, 0.82f));
            hpBg.anchorMin = new Vector2(0.28f, 0f);
            hpBg.anchorMax = new Vector2(0.72f, 0f);
            hpBg.pivot = new Vector2(0.5f, 0f);
            hpBg.anchoredPosition = new Vector2(0f, 36f);
            hpBg.sizeDelta = new Vector2(0f, 28f);
            _playerHpFill = Panel(hpBg, "PlayerHpFill", new Color(0.28f, 0.78f, 0.38f, 1f));
            Stretch(_playerHpFill);
            _playerHpText = Label(hpBg, "PlayerHpText", "36", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_playerHpText.rectTransform);

            var orbRoot = new GameObject("OrbRoot", typeof(RectTransform)).GetComponent<RectTransform>();
            orbRoot.SetParent(combatSafeRect, false);
            orbRoot.anchorMin = new Vector2(0f, 0f);
            orbRoot.anchorMax = new Vector2(0f, 0f);
            orbRoot.pivot = new Vector2(0f, 0f);
            orbRoot.anchoredPosition = new Vector2(28f, 84f);
            orbRoot.sizeDelta = new Vector2(280f, 70f);
            _orbText = Label(orbRoot, "OrbLabel", "珠", 22, FontStyle.Bold, new Color(0.85f, 0.9f, 1f), TextAnchor.MiddleLeft);
            _orbText.rectTransform.anchorMin = new Vector2(0f, 0.55f);
            _orbText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _orbText.rectTransform.offsetMin = Vector2.zero;
            _orbText.rectTransform.offsetMax = Vector2.zero;
            for (var i = 0; i < _orbPips.Length; i++)
            {
                var pip = Panel(orbRoot, "Orb" + i, new Color(0.18f, 0.2f, 0.24f, 0.8f));
                pip.anchorMin = new Vector2(0f, 0f);
                pip.anchorMax = new Vector2(0f, 0f);
                pip.pivot = new Vector2(0f, 0f);
                pip.anchoredPosition = new Vector2(i * 32f, 4f);
                pip.sizeDelta = new Vector2(26f, 26f);
                _orbPips[i] = pip.GetComponent<Image>();
            }

            _card0 = MakeButton(combatSafeRect, "AbilityCard0", ElementCatalog.AbilityCardLabel, new Vector2(0.74f, 0.15f), new Vector2(230f, 100f), () => TryPlayCard(0));
            _card1 = MakeButton(combatSafeRect, "AbilityCard1", ElementCatalog.AbilityCard2Label, new Vector2(0.74f, 0.26f), new Vector2(230f, 100f), () => TryPlayCard(1));
            _card0Image = _card0.GetComponent<Image>();
            _card1Image = _card1.GetComponent<Image>();

            _enemyHud = new GameObject("EnemyHud", typeof(RectTransform)).GetComponent<RectTransform>();
            _enemyHud.SetParent(_combatRoot, false);
            _enemyHud.sizeDelta = new Vector2(220f, 42f);
            var enemyHpBg = Panel(_enemyHud, "EnemyHpBg", new Color(0.12f, 0.08f, 0.08f, 0.9f));
            enemyHpBg.anchorMin = new Vector2(0f, 0.52f);
            enemyHpBg.anchorMax = new Vector2(1f, 1f);
            enemyHpBg.offsetMin = Vector2.zero;
            enemyHpBg.offsetMax = Vector2.zero;
            _enemyHpFill = Panel(enemyHpBg, "EnemyHpFill", new Color(0.82f, 0.18f, 0.16f, 1f));
            Stretch(_enemyHpFill);
            var breakBg = Panel(_enemyHud, "BreakBg", new Color(0.16f, 0.1f, 0.06f, 0.9f));
            breakBg.anchorMin = new Vector2(0f, 0f);
            breakBg.anchorMax = new Vector2(1f, 0.42f);
            breakBg.offsetMin = Vector2.zero;
            breakBg.offsetMax = Vector2.zero;
            for (var i = 0; i < _breakSegments.Length; i++)
            {
                var seg = Panel(breakBg, "BreakSeg" + i, new Color(0.95f, 0.55f, 0.16f, 1f));
                var x0 = i / 6f;
                var x1 = (i + 1) / 6f;
                seg.anchorMin = new Vector2(x0, 0f);
                seg.anchorMax = new Vector2(x1, 1f);
                seg.offsetMin = new Vector2(2f, 2f);
                seg.offsetMax = new Vector2(-2f, -2f);
                _breakSegments[i] = seg.GetComponent<Image>();
            }
            var lockMark = Label(_enemyHud, "LockMark", "▼", 22, FontStyle.Bold, new Color(1f, 0.92f, 0.4f), TextAnchor.MiddleCenter);
            lockMark.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            lockMark.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            lockMark.rectTransform.pivot = new Vector2(0.5f, 0f);
            lockMark.rectTransform.anchoredPosition = new Vector2(0f, 4f);
            lockMark.rectTransform.sizeDelta = new Vector2(40f, 28f);

            _breakBanner = Label(_combatRoot, "BreakBanner", PlayerFacingCopy.BreakLabel, 48, FontStyle.Bold, new Color(1f, 0.86f, 0.28f), TextAnchor.MiddleCenter);
            _breakBanner.rectTransform.sizeDelta = new Vector2(280f, 64f);
            _breakBanner.gameObject.SetActive(false);

            _retryButton = MakeButton(combatSafeRect, "Retry", PlayerFacingCopy.RetryLabel, new Vector2(0.5f, 0.12f), new Vector2(280f, 80f), () =>
            {
                if (_boot.Session.Combat != null && _boot.Session.Combat.Phase == CombatPhase.Defeat)
                {
                    _boot.Session.CombatRetry();
                    GetComponent<CombatPlaceholderStage>()?.ResetPresentation();
                }

                Refresh();
            });

            var skipSafe = new GameObject("SkipSafe", typeof(RectTransform));
            skipSafe.transform.SetParent(canvasGo.transform, false);
            var skipSafeRect = skipSafe.GetComponent<RectTransform>();
            Stretch(skipSafeRect);
            skipSafe.AddComponent<SafeAreaFitter>();
            _skipButton = MakeButton(skipSafeRect, "Skip", PlayerFacingCopy.SkipLabel, new Vector2(0.88f, 0.94f), new Vector2(150f, 64f), () =>
            {
                if (InputLocked()) return;
                _boot.Session.SkipCg();
                Refresh();
            });

            _hint = Label(_safeRoot, "Hint", string.Empty, 22, FontStyle.Normal, new Color(0.9f, 0.9f, 0.88f), TextAnchor.MiddleCenter);
            _hint.rectTransform.anchorMin = new Vector2(0f, 0f);
            _hint.rectTransform.anchorMax = new Vector2(1f, 0f);
            _hint.rectTransform.pivot = new Vector2(0.5f, 0f);
            _hint.rectTransform.anchoredPosition = new Vector2(0f, 18f);
            _hint.rectTransform.sizeDelta = new Vector2(-40f, 36f);

            _flash = Panel(canvasGo.transform, "WhiteFlash", new Color(1f, 1f, 1f, 0f)).GetComponent<Image>();
            Stretch(_flash.rectTransform);
            _flash.raycastTarget = false;
            _fade = Panel(canvasGo.transform, "Fade", new Color(0f, 0f, 0f, 0f)).GetComponent<Image>();
            Stretch(_fade.rectTransform);
            _fade.raycastTarget = false;
            skipSafe.transform.SetAsLastSibling();
            _skipButton.transform.SetAsLastSibling();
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
