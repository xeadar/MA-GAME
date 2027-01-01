using System.Collections.Generic;
using System.Linq;
using MoonArrow.Engine.Audio;
using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Erosion;
using MoonArrow.Engine.Knowledge;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Record;
using MoonArrow.Engine.Save;
using MoonArrow.Engine.Scene;

namespace MoonArrow.Engine.Narrative
{
    public sealed class SessionSnapshot
    {
        public SaveGame Save { get; set; }
        public ChapterRecord Chapter { get; set; }
        public SceneDefinition Scene { get; set; }
        public List<string> Narration { get; set; } = new List<string>();
        public List<HotspotDefinition> VisibleHotspots { get; set; } = new List<HotspotDefinition>();
        public List<SceneAction> VisibleActions { get; set; } = new List<SceneAction>();
        public string LastMessage { get; set; } = string.Empty;
        public List<JournalEntry> Journal { get; set; } = new List<JournalEntry>();
        public string ErosionSummary { get; set; } = string.Empty;
        public string ViewpointLabel { get; set; } = string.Empty;
        public string PartySummary { get; set; } = string.Empty;
        public List<string> VisibleRecordIds { get; set; } = new List<string>();
        public bool FirstSectionComplete { get; set; }
        public string FirstSectionClosingText { get; set; } = string.Empty;
    }

    public sealed class GameSession
    {
        public LoadedContent Content { get; }
        public SaveGame Save { get; private set; }
        public string LastMessage { get; private set; }

        private readonly KnowledgeBoundary _knowledge = new KnowledgeBoundary();
        private readonly PlaceAnchorReader _reader = new PlaceAnchorReader();
        private readonly ErosionTracker _erosion = new ErosionTracker();

        public ICombatModule Combat { get; }
        public IAudioPresentation Audio { get; }
        public IScenePresentation ScenePresenter { get; }

        public GameSession(
            LoadedContent content,
            SaveGame save = null,
            ICombatModule combat = null,
            IAudioPresentation audio = null,
            IScenePresentation scenePresenter = null)
        {
            Content = content;
            Save = save ?? SaveGame.NewGame();
            LastMessage = string.Empty;
            Combat = combat ?? new ReservedCombatModule();
            Audio = audio ?? new SilentAudioPresentation();
            ScenePresenter = scenePresenter ?? new TextScenePresenter();
        }

        public void StartNewGame()
        {
            Save = SaveGame.NewGame();
            LastMessage = "新的旅程開始。";
            EnterCurrentChapterIfPlayable();
        }

        public void StartAtChapterScene(string chapterId, string sceneId = null)
        {
            Save = SaveGame.NewGame();
            Save.ChapterId = chapterId;
            ChapterProgress.ApplyDefaultEntry(Save);
            if (!string.IsNullOrEmpty(sceneId))
            {
                Save.SceneId = sceneId;
            }
            ChapterProgress.Normalize(Save, Content);
            var scene = CurrentScene();
            LastMessage = scene != null && scene.Narration.Count > 0
                ? string.Join("\n", scene.Narration)
                : string.Empty;
        }

        public void Restore(SaveGame loaded)
        {
            Save = loaded.Clone();
            ChapterProgress.Normalize(Save, Content);
            LastMessage = "已讀取存檔。";
        }

        public SessionSnapshot Snapshot()
        {
            var chapter = Content.GetChapter(Save.ChapterId) ?? Content.Catalog.Chapters[0];
            var scene = CurrentScene();
            return new SessionSnapshot
            {
                Save = Save.Clone(),
                Chapter = chapter,
                Scene = scene,
                Narration = scene != null
                    ? new List<string>(scene.Narration)
                    : new List<string> { StatusNarration(chapter) },
                VisibleHotspots = VisibleHotspots(scene),
                VisibleActions = VisibleActions(scene),
                LastMessage = LastMessage,
                Journal = _knowledge.VisibleJournal(Save.Records),
                ErosionSummary = _erosion.VisibleSummary(Save.ErosionState),
                ViewpointLabel = ViewpointLabel(),
                PartySummary = PartySummary(),
                VisibleRecordIds = scene != null
                    ? new List<string>(scene.RecordIds ?? new List<string>())
                    : new List<string>(),
                FirstSectionComplete = Save.CompletedChapterIds.Contains("v1.ch025")
                    || IsFlagTrue("section.exploration.complete"),
                FirstSectionClosingText = FirstSectionClosingText()
            };
        }

        public void Inspect(string hotspotId)
        {
            var scene = CurrentScene();
            var hotspot = VisibleHotspots(scene).FirstOrDefault(h => h.Id == hotspotId);
            if (scene == null || hotspot == null)
            {
                LastMessage = "此處目前無法調查。";
                return;
            }

            if (!string.IsNullOrEmpty(hotspot.RequiresItem) && !Save.Inventory.Contains(hotspot.RequiresItem))
            {
                LastMessage = "缺少對應之物，無法繼續。";
                return;
            }

            LastMessage = hotspot.InspectText;
            MarkExperienced(hotspot.Id);
            RevealFacts(hotspot.RevealsFactIds);
            ApplyFlags(hotspot.SetsFlags);
            GrantItems(hotspot.GrantsItems);
            ChapterProgress.SyncParty(Save);

            if (!string.IsNullOrEmpty(hotspot.ErosionEvent))
            {
                Save.ErosionState = _erosion.Apply(hotspot.ErosionEvent, Save.ErosionState);
            }

            if (!string.IsNullOrEmpty(hotspot.JournalTitle) && !string.IsNullOrEmpty(hotspot.JournalBody))
            {
                AppendJournal($"journal.{hotspot.Id}", hotspot.JournalTitle, hotspot.JournalBody);
            }

            if (!string.IsNullOrEmpty(hotspot.NextSceneId))
            {
                Move(hotspot.NextSceneId);
            }

            Audio.PlayCue("inspect");
        }

        public void Perform(string actionId)
        {
            var scene = CurrentScene();
            var action = VisibleActions(scene).FirstOrDefault(a => a.Id == actionId);
            if (scene == null || action == null)
            {
                LastMessage = "此行動目前無法執行。";
                return;
            }

            LastMessage = action.ResultText;
            RevealFacts(action.RevealsFactIds);
            ApplyFlags(action.SetsFlags);
            GrantItems(action.GrantsItems);
            ChapterProgress.SyncParty(Save);

            if (!string.IsNullOrEmpty(action.ErosionEvent))
            {
                Save.ErosionState = _erosion.Apply(action.ErosionEvent, Save.ErosionState);
            }

            AppendJournal($"journal.action.{action.Id}", action.Title, action.ResultText);

            if (!string.IsNullOrEmpty(action.NextSceneId))
            {
                Move(action.NextSceneId);
            }

            if (action.CompletesChapter)
            {
                CompleteCurrentChapter();
            }
        }

        public RecordReadResult AttemptRecordRead(string recordId)
        {
            var definition = AllRecords().FirstOrDefault(r => r.Id == recordId);
            if (definition == null)
            {
                LastMessage = "沒有對應的記錄。";
                return new RecordReadResult
                {
                    Status = RecordReadStatus.Interrupted,
                    RecordId = recordId,
                    DisplayedFragments = new List<string> { "……" },
                    InterruptionReason = "沒有對應的記錄。"
                };
            }

            var result = _reader.Read(
                definition,
                Save.CurrentPlaceId,
                Save.Inventory,
                Save.Inventory.Contains("item.moonStone"));

            if (result.Status == RecordReadStatus.Interrupted)
            {
                LastMessage = result.InterruptionReason;
                AppendJournal(
                    $"journal.read.{recordId}.interrupted",
                    "讀取中斷",
                    string.Join("\n", result.DisplayedFragments));
            }
            else
            {
                LastMessage = "月之石留下可回看的殘缺記錄。";
                AppendJournal(
                    $"journal.read.{recordId}",
                    "記錄殘句",
                    string.Join("\n", result.DisplayedFragments));
            }

            return result;
        }

        public List<Fact> VisibleCodexFacts()
        {
            return _knowledge.VisibleFacts(
                Content.Bible.Facts,
                Save.Flags,
                ExperiencedFactIdsForCodex());
        }

        public List<ChapterRecord> ChapterOverview()
        {
            return new List<ChapterRecord>(Content.Catalog.Chapters);
        }

        private void EnterCurrentChapterIfPlayable()
        {
            var chapter = Content.GetChapter(Save.ChapterId);
            var script = Content.GetScript(chapter);
            if (script == null) return;

            Save.SceneId = script.StartSceneId;
            var scene = script.Scenes.FirstOrDefault(s => s.Id == script.StartSceneId);
            if (scene != null)
            {
                Save.CurrentPlaceId = scene.LocationId;
            }
        }

        private SceneDefinition CurrentScene()
        {
            var chapter = Content.GetChapter(Save.ChapterId);
            var script = Content.GetScript(chapter);
            return script?.Scenes?.FirstOrDefault(s => s.Id == Save.SceneId);
        }

        private List<HotspotDefinition> VisibleHotspots(SceneDefinition scene)
        {
            if (scene?.Hotspots == null) return new List<HotspotDefinition>();
            return scene.Hotspots.Where(h =>
                (h.RequiresFlags == null || h.RequiresFlags.All(IsFlagTrue))
                && (h.HiddenIfFlags == null || h.HiddenIfFlags.All(f => !IsFlagTrue(f))))
                .ToList();
        }

        private List<SceneAction> VisibleActions(SceneDefinition scene)
        {
            if (scene?.Actions == null) return new List<SceneAction>();
            return scene.Actions.Where(a =>
                (a.RequiresFlags == null || a.RequiresFlags.All(IsFlagTrue))
                && (a.HiddenIfFlags == null || a.HiddenIfFlags.All(f => !IsFlagTrue(f))))
                .ToList();
        }

        private bool IsFlagTrue(string flag)
        {
            return Save.Flags.TryGetValue(flag, out var value) && value;
        }

        private void ApplyFlags(IEnumerable<string> flags)
        {
            if (flags == null) return;
            foreach (var flag in flags)
            {
                Save.Flags[flag] = true;
            }
        }

        private void MarkExperienced(string id)
        {
            if (!Save.ExperiencedHotspotIds.Contains(id))
            {
                Save.ExperiencedHotspotIds.Add(id);
            }
        }

        private void RevealFacts(IEnumerable<string> ids)
        {
            if (ids == null) return;
            var authorIds = new HashSet<string>(
                Content.Bible.Facts.Where(f => f.Layer == KnowledgeLayer.Author).Select(f => f.Id));
            foreach (var id in ids)
            {
                if (!authorIds.Contains(id) && !Save.ExperiencedFactIds.Contains(id))
                {
                    Save.ExperiencedFactIds.Add(id);
                }
            }
        }

        private HashSet<string> ExperiencedFactIdsForCodex()
        {
            var ids = new HashSet<string>(Save.ExperiencedFactIds);
            var experiencedHotspots = new HashSet<string>(Save.ExperiencedHotspotIds);
            var journalIds = new HashSet<string>(Save.Records.Select(r => r.Id));

            foreach (var script in Content.Scripts.Values)
            {
                foreach (var scene in script.Scenes)
                {
                    foreach (var hotspot in scene.Hotspots)
                    {
                        if (experiencedHotspots.Contains(hotspot.Id) || journalIds.Contains($"journal.{hotspot.Id}"))
                        {
                            if (hotspot.RevealsFactIds != null)
                            {
                                ids.UnionWith(hotspot.RevealsFactIds);
                            }
                        }
                    }

                    foreach (var action in scene.Actions)
                    {
                        if (journalIds.Contains($"journal.action.{action.Id}") && action.RevealsFactIds != null)
                        {
                            ids.UnionWith(action.RevealsFactIds);
                        }
                    }
                }
            }

            var authorIds = new HashSet<string>(
                Content.Bible.Facts.Where(f => f.Layer == KnowledgeLayer.Author).Select(f => f.Id));
            ids.ExceptWith(authorIds);
            return ids;
        }

        private void AppendJournal(string id, string title, string body)
        {
            if (Save.Records.Any(r => r.Id == id)) return;
            Save.Records.Add(new JournalEntry
            {
                Id = id,
                ChapterId = Save.ChapterId,
                Title = title,
                Body = body,
                Experienced = true
            });
        }

        private void Move(string sceneId)
        {
            Save.SceneId = sceneId;
            var scene = CurrentScene();
            if (scene != null)
            {
                Save.CurrentPlaceId = scene.LocationId;
            }
        }

        private void CompleteCurrentChapter()
        {
            var finishedId = Save.ChapterId;
            if (!Save.CompletedChapterIds.Contains(finishedId))
            {
                Save.CompletedChapterIds.Add(finishedId);
            }

            var chapter = Content.GetChapter(finishedId);
            if (chapter != null)
            {
                Save.Flags[$"ch{chapter.Index:000}.completed"] = true;
            }

            var nextId = ChapterProgress.NextPlayableChapterId(finishedId, Content);
            if (!string.IsNullOrEmpty(nextId))
            {
                var finishedTitle = chapter?.TitleFromOutline ?? finishedId;
                var nextTitle = Content.GetChapter(nextId)?.TitleFromOutline ?? nextId;
                Save.ChapterId = nextId;
                EnterCurrentChapterIfPlayable();
                LastMessage = $"〈{finishedTitle}〉已讀。進入〈{nextTitle}〉。";
            }
            else if (finishedId == "v1.ch025")
            {
                LastMessage = FirstSectionClosingText();
            }
        }

        private void GrantItems(IEnumerable<string> items)
        {
            if (items == null) return;
            foreach (var item in items)
            {
                if (!Save.Inventory.Contains(item))
                {
                    Save.Inventory.Add(item);
                }
            }
        }

        private static string StatusNarration(ChapterRecord chapter)
        {
            return chapter.PlayableState switch
            {
                PlayableState.Playable => chapter.TitleFromOutline,
                PlayableState.IndexedNotInteractive => "本章資料包已掛載，互動尚未接入。不提供替代對白。",
                PlayableState.BodyUnavailable => "正文未接入。",
                PlayableState.OutlineSlot => "本章僅有綱要槽，不是可玩劇本。",
                PlayableState.ReservedSlot => "卷末保留，內容尚未定稿。",
                _ => chapter.TitleFromOutline
            };
        }

        private static string FirstSectionClosingText()
        {
            return "第一大章探索暫告段落。後續章回（Ch.26 起）待原著匯入。存檔已保留。";
        }

        private string ViewpointLabel()
        {
            return IsFlagTrue("ch03.rememberedName") ? "視角：希拉達" : "視角：無名旅者";
        }

        private string PartySummary()
        {
            if (IsFlagTrue("lulu.present"))
            {
                return IsFlagTrue("ch03.rememberedName") ? "同行：希拉達、露露" : "同行：無名旅者、露露";
            }
            return "同行：無名旅者";
        }

        private List<RecordDefinition> AllRecords()
        {
            var records = new List<RecordDefinition>();
            foreach (var script in Content.Scripts.Values)
            {
                if (script.Records != null) records.AddRange(script.Records);
            }
            foreach (var pack in Content.DataPacks.Values)
            {
                if (pack.Records != null) records.AddRange(pack.Records);
            }
            return records;
        }
    }
}
