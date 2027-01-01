using System;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Narrative;
using UnityEngine;

namespace MoonArrow.Runtime
{
    /// <summary>
    /// Bootstraps the pure C# MoonArrowEngine against StreamingAssets/GameData
    /// and drives Ch.01 (骨原到鏡牆) live from scripts/ch001.json.
    /// </summary>
    public sealed class Ch01GreyboxBootstrap : MonoBehaviour
    {
        public GameSession Session { get; private set; }
        public LoadedContent Content { get; private set; }
        public string ActiveTitle { get; private set; } = "骨原";
        public string ActiveStoryText { get; private set; } = string.Empty;

        public event Action OnStateChanged;

        private void Awake()
        {
            var dataRoot = Path.Combine(Application.streamingAssetsPath, "GameData");
            var loader = new FileContentLoader(dataRoot);
            Content = loader.LoadCatalog();

            Session = new GameSession(Content);
            // Begin Ch.01 directly in 骨原 (Bone Plain) with real ch001.json state.
            Session.StartAtChapterScene("v1.ch001", "scene.ch001.bonePlain");
            Session.Save.Flags["ch001.awake"] = true;

            var snap = Session.Snapshot();
            ActiveTitle = snap.Scene?.Title ?? "骨原";
            ActiveStoryText = string.Join("\n", snap.Narration);
            Debug.Log($"[MoonArrow] Engine loaded: {Content.Catalog.Chapters.Count} chapters, active={snap.Chapter.Id}/{snap.Scene?.Id}");
        }

        private void Start()
        {
            NotifyChanged();
        }

        public void InteractWithHotspot(Ch01HotspotInteractable interactable)
        {
            if (Session == null || interactable == null) return;

            EnsureSceneForTarget(interactable.RequiredSceneId);

            if (interactable.IsAction)
            {
                Session.Perform(interactable.TargetId);
            }
            else
            {
                // Special case: hotspot.ch001.beast requires ch001.hidFromBeast.
                if (interactable.TargetId == "hotspot.ch001.beast"
                    && !(Session.Save.Flags.TryGetValue("ch001.hidFromBeast", out var hid) && hid))
                {
                    Session.Perform("action.ch001.hide");
                }

                // Special case: hotspot.ch001.finger requires ch001.touchedMirror.
                if (interactable.TargetId == "hotspot.ch001.finger"
                    && !(Session.Save.Flags.TryGetValue("ch001.touchedMirror", out var touched) && touched))
                {
                    EnsureSceneForTarget("scene.ch001.mirrorWall");
                    if (!(Session.Save.Flags.TryGetValue("ch001.testedMirror", out var tested) && tested))
                    {
                        Session.Inspect("hotspot.ch001.mirrors");
                    }
                    Session.Perform("action.ch001.touchMirror");
                }

                Session.Inspect(interactable.TargetId);
            }

            ActiveTitle = interactable.DisplayLabel;
            ActiveStoryText = Session.LastMessage;
            NotifyChanged();
        }

        public void PerformAction(string actionId)
        {
            if (Session == null || string.IsNullOrEmpty(actionId)) return;

            var snapBefore = Session.Snapshot();
            var actionDef = snapBefore.VisibleActions.FirstOrDefault(a => a.Id == actionId);
            var title = actionDef != null ? actionDef.Title : ActiveTitle;

            Session.Perform(actionId);

            var snapAfter = Session.Snapshot();
            ActiveTitle = title;
            if (snapBefore.Scene?.Id != snapAfter.Scene?.Id && snapAfter.Scene != null)
            {
                ActiveTitle = snapAfter.Scene.Title;
                ActiveStoryText = Session.LastMessage + "\n\n" + string.Join("\n", snapAfter.Narration);
            }
            else
            {
                ActiveStoryText = Session.LastMessage;
            }

            NotifyChanged();
        }

        public void SyncZoneFromPlayerZ(float playerZ)
        {
            if (Session == null) return;
            var currentSceneId = Session.Save.SceneId;
            if (playerZ >= 28.5f && currentSceneId != "scene.ch001.mirrorWall" && Session.Save.ChapterId == "v1.ch001")
            {
                EnsureSceneForTarget("scene.ch001.mirrorWall");
                var snap = Session.Snapshot();
                ActiveTitle = snap.Scene?.Title ?? "鏡壁";
                ActiveStoryText = string.Join("\n", snap.Narration);
                NotifyChanged();
            }
            else if (playerZ >= 17.5f && playerZ < 28.5f && currentSceneId == "scene.ch001.bonePlain" && Session.Save.ChapterId == "v1.ch001")
            {
                EnsureSceneForTarget("scene.ch001.cliff");
                var snap = Session.Snapshot();
                ActiveTitle = snap.Scene?.Title ?? "峭壁";
                ActiveStoryText = string.Join("\n", snap.Narration);
                NotifyChanged();
            }
        }

        private void EnsureSceneForTarget(string requiredSceneId)
        {
            if (string.IsNullOrEmpty(requiredSceneId) || Session.Save.ChapterId != "v1.ch001")
            {
                return;
            }

            if (Session.Save.SceneId == requiredSceneId) return;

            if (requiredSceneId == "scene.ch001.cliff" || requiredSceneId == "scene.ch001.mirrorWall")
            {
                if (Session.Save.SceneId == "scene.ch001.bonePlain")
                {
                    if (!(Session.Save.Flags.TryGetValue("ch001.hidFromBeast", out var hid) && hid))
                    {
                        Session.Perform("action.ch001.hide");
                    }
                    Session.Perform("action.ch001.walk");
                }
            }

            if (requiredSceneId == "scene.ch001.mirrorWall" && Session.Save.SceneId == "scene.ch001.cliff")
            {
                if (!(Session.Save.Flags.TryGetValue("ch001.heardCry", out var heard) && heard))
                {
                    Session.Inspect("hotspot.ch001.cry");
                }
                Session.Perform("action.ch001.approachMirror");
            }
        }

        private void NotifyChanged()
        {
            OnStateChanged?.Invoke();
        }
    }
}
