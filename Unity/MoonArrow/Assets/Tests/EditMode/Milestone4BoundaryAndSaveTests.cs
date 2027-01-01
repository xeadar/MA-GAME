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
    public sealed class Milestone4BoundaryAndSaveTests
    {
        [Test]
        public void ChapterElevenToFifteenPacksAndScriptsLoad()
        {
            var content = PlaythroughSupport.LoadCatalog();
            for (var index = 11; index <= 15; index++)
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
            Assert.IsTrue(content.GetChapter("v1.ch016")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch016"].Interactive);
            Assert.IsTrue(content.GetChapter("v1.ch021")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch021"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch013"].Items.Any(i => i.Id == "item.eggShaped" && i.PlayerVisibleName == "蛋形物"));
        }

        [Test]
        public void KnowledgeBoundaryHoldsThroughChapter15()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 15);

            var facts = session.VisibleCodexFacts();
            Assert.IsFalse(facts.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("傑西卡即露露的導師")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("露露納德已死")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("1998")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("天音")));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.placeAndThing"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.arrivedCrackPass"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.jessicaUnconfirmed"));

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
            StringAssert.Contains("蛋形物", blob);

            var moonStoneTexts = string.Concat(content.Scripts.Values.SelectMany(s => s.Scenes).SelectMany(scene =>
                scene.Hotspots.Select(h => h.InspectText)
                    .Concat(scene.Actions.Select(a => a.ResultText))
                    .Concat(scene.Narration)));
            foreach (var line in moonStoneTexts.Split('。').Where(l => l.Contains("月之石")))
            {
                Assert.IsFalse(line.Contains("發熱"));
            }
        }

        [Test]
        public void CharacterFactsUnlockOnlyAfterChapterExperience()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 10);
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.evacuateCall"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.placeAndThing"));

            PlaythroughSupport.FinishChapter11(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.evacuateCall"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.middleFingerMetal"));

            PlaythroughSupport.FinishChapter12(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.middleFingerMetal"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.eggFound"));
        }

        [Test]
        public void PlaceAnchorReadsInterruptAndKeepMissingFragments()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 10);

            session.Inspect("hotspot.ch011.pulledBack");
            session.Inspect("hotspot.ch011.briefWake");
            session.Inspect("hotspot.ch011.terminal");
            var recorded = session.AttemptRecordRead("record.ch011.evacuate");
            Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
            Assert.AreEqual("撤離觀測區。外部關口、身份校正。", recorded.DisplayedFragments[0]);
            CollectionAssert.Contains(recorded.DisplayedFragments, "……");

            PlaythroughSupport.FinishChapter11(session);
            PlaythroughSupport.FinishChapter12(session);
            PlaythroughSupport.FinishChapter13(session);

            session.Inspect("hotspot.ch014.cannotCross");
            session.Inspect("hotspot.ch014.findPavilion");
            session.Perform("action.ch014.enterPavilion");
            session.Inspect("hotspot.ch014.wallMarks");
            session.Inspect("hotspot.ch014.drawMap");
            session.Inspect("hotspot.ch014.jessicaName");
            session.Inspect("hotspot.ch014.moonStoneRecord");
            var mapRead = session.AttemptRecordRead("record.ch014.mapLines");
            Assert.AreEqual(RecordReadStatus.Recorded, mapRead.Status);
            CollectionAssert.Contains(mapRead.DisplayedFragments, "……");

            session.Inspect("hotspot.ch014.recordRules");
            session.Perform("action.ch014.continueTalk");
            session.Inspect("hotspot.ch014.recorderWord");
            session.Inspect("hotspot.ch014.memoryBreak");
            session.Inspect("hotspot.ch014.eggOnMap");
            session.Inspect("hotspot.ch014.redraw");
            session.Perform("action.ch014.finish");
            Assert.AreEqual("v1.ch015", session.Save.ChapterId);

            var wrongPlace = session.AttemptRecordRead("record.ch015.mapRecall");
            Assert.AreEqual(RecordReadStatus.Interrupted, wrongPlace.Status);
            StringAssert.Contains("場域", wrongPlace.InterruptionReason);
            Assert.AreEqual("……", wrongPlace.DisplayedFragments.Last());
        }

        [Test]
        public void SaveAndLoadAcrossChapterThirteenKeepsEggAndErosion()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 12);
            session.Inspect("hotspot.ch013.risingWater");
            session.Inspect("hotspot.ch013.oldPath");
            session.Inspect("hotspot.ch013.findEgg");
            session.Inspect("hotspot.ch013.pullEgg");

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m4_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);

                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                Assert.AreEqual("v1.ch013", restored.Save.ChapterId);
                CollectionAssert.Contains(restored.Save.Inventory, "item.eggShaped");
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                CollectionAssert.Contains(restored.Save.ErosionState.MetalizedFingers, "右手中指");
                CollectionAssert.Contains(restored.Save.Party, "char.lulunarde");
                Assert.AreEqual("視角：希拉達", restored.Snapshot().ViewpointLabel);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CompletedChapterTenSaveAdvancesIntoChapterEleven()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var save = SaveGame.NewGame();
            save.ChapterId = "v1.ch010";
            save.SceneId = "scene.ch010.standby";
            save.CurrentPlaceId = "place.ch010.standby";
            save.CompletedChapterIds = Enumerable.Range(0, 11).Select(i => $"v1.ch{i:000}").ToList();
            save.Flags["ch010.completed"] = true;
            save.Flags["ch03.rememberedName"] = true;
            save.Flags["lulu.present"] = true;
            save.Party = new List<string> { "char.shirada", "char.lulunarde" };
            save.Inventory = new List<string> { "item.moonStone", "item.badge30101" };
            save.ErosionState.MetalizedFingers = new List<string> { "右手食指" };
            save.ErosionState.DetectedRateText = "1.1%";

            var session = new GameSession(content);
            session.Restore(save);
            Assert.AreEqual("v1.ch011", session.Save.ChapterId);
            Assert.AreEqual("scene.ch011.standbyBreak", session.Save.SceneId);
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch011.pulledBack"));
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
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
                EncounterId = "enc.ch011.inspector",
                Mode = EncounterMode.Observe,
                Participants = new List<string> { "char.shirada", "char.lulunarde" },
                DutyId = "duty.inspector.observeTower",
                CombatProfileId = null
            });
            Assert.IsFalse(outcome.Resolved);
            StringAssert.Contains("尚未接入", outcome.Summary);
        }
    }
}
