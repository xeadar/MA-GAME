using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Record;
using MoonArrow.Engine.Save;
using Newtonsoft.Json;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class Milestone6BoundaryAndSaveTests
    {
        [Test]
        public void ChapterTwentyOneToTwentyFivePacksAndScriptsLoad()
        {
            var content = PlaythroughSupport.LoadCatalog();
            for (var index = 21; index <= 25; index++)
            {
                var chapter = content.GetChapter(ChapterId.V1(index));
                Assert.NotNull(chapter);
                Assert.IsTrue(chapter.IsPlayable);
                Assert.NotNull(content.GetScript(chapter));
                var pack = content.DataPacks[$"v1.pack.ch{index:000}"];
                Assert.IsTrue(pack.Interactive);
                Assert.AreEqual(1, pack.FormatVersion);
                Assert.IsNotEmpty(pack.Records);
            }
            Assert.IsFalse(content.GetChapter("v1.ch026")?.IsPlayable ?? true);
            Assert.IsTrue(!content.DataPacks.ContainsKey("v1.pack.ch026") || !content.DataPacks["v1.pack.ch026"].Interactive);
            Assert.AreEqual("record.ch021.menu", content.DataPacks["v1.pack.ch021"].Records.FirstOrDefault()?.Id);
            Assert.AreEqual("place.ch022.workshop", content.DataPacks["v1.pack.ch022"].Records.FirstOrDefault()?.PlaceId);
            Assert.AreEqual("record.ch025.dutyBoard", content.DataPacks["v1.pack.ch025"].Records.FirstOrDefault()?.Id);
            Assert.IsTrue(content.DataPacks["v1.pack.ch022"].Items.Any(i => i.Id == "item.eggShaped" && i.PlayerVisibleName == "蛋形物"));
        }

        [Test]
        public void KnowledgeBoundaryHoldsThroughChapter25()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 25);

            var facts = session.VisibleCodexFacts();
            Assert.IsFalse(facts.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("傑西卡即露露的導師")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("露露納德已死")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("1998")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("天音")));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.enteredValzan"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.jessicaNamedInScroll"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.mentorMemoryGap"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.stillVisitors"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.wolfMemberMissing"));

            var snapshot = session.Snapshot();
            var blob = string.Concat(snapshot.Journal.Select(j => j.Title + j.Body))
                + string.Concat(facts.Select(f => f.Text))
                + string.Concat(snapshot.Narration)
                + session.LastMessage;
            Assert.IsFalse(blob.Contains("已死"));
            Assert.IsFalse(blob.Contains("1998"));
            Assert.IsFalse(blob.Contains("傑西卡即"));
            Assert.IsFalse(blob.Contains("龍蛋"));
            Assert.IsFalse(blob.Contains("天引"));
            Assert.IsFalse(blob.Contains("天音"));
            Assert.IsFalse(blob.Contains("祀月曆"));
            StringAssert.Contains("蛋形物", blob);
            Assert.IsTrue(blob.Contains("一千八百年") || snapshot.Journal.Any(j => j.Body.Contains("一千八百年")));

            var laterIds = new[] { "v1.script.ch021", "v1.script.ch022", "v1.script.ch023", "v1.script.ch024", "v1.script.ch025" };
            var laterTexts = string.Concat(laterIds
                .Where(id => content.Scripts.ContainsKey(id))
                .Select(id => content.Scripts[id])
                .SelectMany(s => s.Scenes)
                .SelectMany(scene =>
                    scene.Hotspots.Select(h => h.InspectText)
                        .Concat(scene.Actions.Select(a => a.ResultText))
                        .Concat(scene.Narration)));
            foreach (var line in laterTexts.Split('。').Where(l => l.Contains("月之石")))
            {
                Assert.IsFalse(line.Contains("發熱"));
            }
            StringAssert.Contains("反光只亮了一瞬", laterTexts);
            Assert.IsTrue(laterTexts.Contains("極細的淡藍微光") || laterTexts.Contains("細微光澤"));
        }

        [Test]
        public void CharacterFactsUnlockOnlyAfterChapterExperience()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 20);
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.enteredValzan"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.jessicaNamedInScroll"));

            PlaythroughSupport.FinishChapter21(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.enteredValzan"));
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.moonStoneGleamCup"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.jessicaNamedInScroll"));

            PlaythroughSupport.FinishChapter22(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.jessicaNamedInScroll"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.autherveinNamed"));
        }

        [Test]
        public void PlaceAnchorReadsInterruptAndKeepMissingFragments()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 20);
            Assert.AreEqual("v1.ch021", session.Save.ChapterId);

            var wrongPlace = session.AttemptRecordRead("record.ch021.menu");
            Assert.AreEqual(RecordReadStatus.Interrupted, wrongPlace.Status);
            StringAssert.Contains("場域", wrongPlace.InterruptionReason);
            Assert.AreEqual("……", wrongPlace.DisplayedFragments.Last());

            session.Inspect("hotspot.ch021.rememberUnread");
            session.Inspect("hotspot.ch021.gateGuard");
            session.Inspect("hotspot.ch021.lookBackBoard");
            session.Perform("action.ch021.toStreet");
            session.Inspect("hotspot.ch021.unreadSigns");
            session.Inspect("hotspot.ch021.crackedSign");
            session.Perform("action.ch021.toTavern");
            var recorded = session.AttemptRecordRead("record.ch021.menu");
            Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
            Assert.AreEqual("裂杯。木牌上的數字。", recorded.DisplayedFragments[0]);
            CollectionAssert.Contains(recorded.DisplayedFragments, "……");

            PlaythroughSupport.FinishChapter21(session);
            session.Inspect("hotspot.ch022.hideNecklace");
            session.Inspect("hotspot.ch022.lodgingOffer");
            session.Inspect("hotspot.ch022.decideFollow");
            session.Perform("action.ch022.toStreet");
            session.Inspect("hotspot.ch022.elfEars");
            session.Inspect("hotspot.ch022.arriveHouse");
            session.Perform("action.ch022.toGuest");
            var arrayWrong = session.AttemptRecordRead("record.ch022.array");
            Assert.AreEqual(RecordReadStatus.Interrupted, arrayWrong.Status);
            session.Inspect("hotspot.ch022.checkEgg");
            session.Perform("action.ch022.toWorkshop");
            var array = session.AttemptRecordRead("record.ch022.array");
            Assert.AreEqual(RecordReadStatus.Recorded, array.Status);
            CollectionAssert.Contains(array.DisplayedFragments, "……");
        }

        [Test]
        public void SaveAndLoadAcrossChapterTwentyTwoKeepsEggAndErosion()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 21);
            session.Inspect("hotspot.ch022.hideNecklace");
            session.Inspect("hotspot.ch022.lodgingOffer");
            session.Inspect("hotspot.ch022.decideFollow");
            session.Perform("action.ch022.toStreet");

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m6_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);

                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                Assert.AreEqual("v1.ch022", restored.Save.ChapterId);
                Assert.AreEqual("scene.ch022.nightStreet", restored.Save.SceneId);
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                CollectionAssert.Contains(restored.Save.Inventory, "item.eggShaped");
                CollectionAssert.Contains(restored.Save.Inventory, "item.grayCloth");
                Assert.IsTrue(restored.Save.ErosionState.WrappedInCloth);
                CollectionAssert.Contains(restored.Save.Party, "char.lulunarde");
                Assert.AreEqual("視角：希拉達", restored.Snapshot().ViewpointLabel);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CompletedChapterTwentySaveAdvancesIntoChapterTwentyOne()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var save = SaveGame.NewGame();
            save.ChapterId = "v1.ch020";
            save.SceneId = "scene.ch020.bountyBoard";
            save.CurrentPlaceId = "place.ch020.bountyBoard";
            save.CompletedChapterIds = Enumerable.Range(0, 21).Select(i => $"v1.ch{i:000}").ToList();
            save.Flags["ch020.completed"] = true;
            save.Flags["ch03.rememberedName"] = true;
            save.Flags["lulu.present"] = true;
            save.Party = new List<string> { "char.shirada", "char.lulunarde" };
            save.Inventory = new List<string> { "item.moonStone", "item.badge30101", "item.eggShaped", "item.travelPack", "item.grayCloth" };
            save.ErosionState.MetalizedFingers = new List<string> { "右手食指", "右手中指" };
            save.ErosionState.WrappedInCloth = true;
            save.ErosionState.DetectedRateText = "1.1%";

            var session = new GameSession(content);
            session.Restore(save);
            Assert.AreEqual("v1.ch021", session.Save.ChapterId);
            Assert.AreEqual("scene.ch021.southGate", session.Save.SceneId);
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            CollectionAssert.Contains(session.Save.Inventory, "item.eggShaped");
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch021.rememberUnread"));
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
            Assert.IsFalse(session.Snapshot().FirstSectionComplete);
        }

        [Test]
        public void CompletedChapterTwentyFiveKeepsSaveAndShowsSectionClose()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 25);

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m6_end_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);
                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                CollectionAssert.Contains(restored.Save.CompletedChapterIds, "v1.ch025");
                Assert.AreEqual("v1.ch025", restored.Save.ChapterId);
                Assert.IsTrue(restored.Snapshot().FirstSectionComplete);
                StringAssert.Contains("待原著匯入", restored.Snapshot().FirstSectionClosingText);
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                Assert.AreEqual(PlayableState.BodyUnavailable, content.GetChapter("v1.ch026")?.PlayableState);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void SchemaZeroStillMigratesAndCanReachLaterEntry()
        {
            var v0 = new SaveGameV0
            {
                SaveSchemaVersion = 0,
                Chapter = 1,
                Flags = new Dictionary<string, bool> { ["ch000.completed"] = true },
                Inventory = new List<string>()
            };
            var migrated = new SaveMigrator().Migrate(JsonConvert.SerializeObject(v0));
            Assert.AreEqual(1, migrated.SaveSchemaVersion);
            Assert.AreEqual("v1.ch001", migrated.ChapterId);
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.Restore(migrated);
            Assert.AreEqual("scene.ch001.cocoon", session.Save.SceneId);
        }

        [Test]
        public void ReservedCombatStillDoesNotPretendBattleExists()
        {
            var outcome = new ReservedCombatModule().Resolve(new EncounterRequest
            {
                EncounterId = "enc.ch025.thunderWolf",
                Mode = EncounterMode.Observe,
                Participants = new List<string> { "char.shirada", "char.lulunarde" },
                DutyId = "duty.thunderWolf.observe",
                CombatProfileId = null
            });
            Assert.IsFalse(outcome.Resolved);
            StringAssert.Contains("尚未接入", outcome.Summary);
        }
    }
}
