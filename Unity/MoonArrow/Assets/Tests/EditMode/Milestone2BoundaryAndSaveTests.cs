using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Record;
using MoonArrow.Engine.Save;
using Newtonsoft.Json;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class Milestone2BoundaryAndSaveTests
    {
        [Test]
        public void KnowledgeBoundaryHoldsThroughChapter05()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 10);

            var facts = session.VisibleCodexFacts();
            Assert.IsFalse(facts.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.luluName"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.azureEyes"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.rememberedName"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.jessicaName"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.erosionDetect"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.skyWithoutMoon"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.inspectorDuty"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.mechSync"));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("傑西卡即露露的導師")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("露露納德已死")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("1998")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("天音")));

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

            var moonStoneTexts = string.Concat(content.Scripts.Values.SelectMany(s => s.Scenes).SelectMany(scene =>
                scene.Hotspots.Select(h => h.InspectText)
                    .Concat(scene.Actions.Select(a => a.ResultText))
                    .Concat(scene.Narration)));
            StringAssert.Contains("月之石", moonStoneTexts);
            foreach (var line in moonStoneTexts.Split('。').Where(l => l.Contains("月之石")))
            {
                Assert.IsFalse(line.Contains("發熱"));
            }
        }

        [Test]
        public void CharacterFactsUnlockOnlyAfterExperience()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.FinishOpening(session);
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.luluName"));

            session.Inspect("hotspot.ch002.cry");
            session.Perform("action.ch002.enterCave");
            session.Inspect("hotspot.ch002.girl");
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.girlInCrystal"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.luluName"));
        }

        [Test]
        public void InPlayPlaceAnchorReadInterruptsAndRecords()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.FinishOpening(session);
            session.Inspect("hotspot.ch002.cry");
            session.Perform("action.ch002.enterCave");

            var missingAnchor = session.AttemptRecordRead("record.ch002.moonStone.sample");
            Assert.AreEqual(RecordReadStatus.Interrupted, missingAnchor.Status);
            Assert.AreEqual("……", missingAnchor.DisplayedFragments.Last());

            session.Inspect("hotspot.ch002.girl");
            session.Inspect("hotspot.ch002.pillar");
            session.Perform("action.ch002.askHow");
            session.Perform("action.ch002.smash");
            session.Perform("action.ch002.pry");
            session.Perform("action.ch002.dig");
            session.Inspect("hotspot.ch002.pendantHint");
            session.Inspect("hotspot.ch002.pendant");

            var recorded = session.AttemptRecordRead("record.ch002.moonStone.sample");
            Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
            Assert.AreEqual("月之石…", recorded.DisplayedFragments[0]);
            CollectionAssert.Contains(recorded.DisplayedFragments, "……");
            Assert.IsFalse(string.Concat(recorded.DisplayedFragments).Contains("導師"));

            PlaythroughSupport.FinishChapter02(session);
            PlaythroughSupport.FinishChapter03(session);
            var wrongPlace = session.AttemptRecordRead("record.ch002.moonStone.sample");
            Assert.AreEqual(RecordReadStatus.Interrupted, wrongPlace.Status);
            StringAssert.Contains("場域", wrongPlace.InterruptionReason);
        }

        [Test]
        public void SaveAndLoadAcrossChaptersKeepsPartyAndErosion()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 3);

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m2_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);

                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                Assert.AreEqual("v1.ch004", restored.Save.ChapterId);
                Assert.AreEqual("scene.ch004.mouth", restored.Save.SceneId);
                CollectionAssert.Contains(restored.Save.Party, "char.lulunarde");
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                CollectionAssert.Contains(restored.Save.ErosionState.MetalizedFingers, "右手食指");
                Assert.AreEqual("視角：希拉達", restored.Snapshot().ViewpointLabel);

                PlaythroughSupport.FinishChapter04(restored);
                Assert.AreEqual("v1.ch005", restored.Save.ChapterId);
                store.Save(restored.Save);
                var again = store.Load();
                Assert.AreEqual("v1.ch005", again.ChapterId);
                Assert.IsTrue(again.ErosionState.Notes.Any(n => n.Contains("劇烈發熱")));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CompletedChapterOneSaveAdvancesIntoChapterTwo()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var save = SaveGame.NewGame();
            save.ChapterId = "v1.ch001";
            save.SceneId = "scene.ch001.mirrorWall";
            save.CurrentPlaceId = "place.ch001.mirrorWall";
            save.CompletedChapterIds = new List<string> { "v1.ch000", "v1.ch001" };
            save.Flags["ch001.completed"] = true;
            save.ErosionState.MetalizedFingers = new List<string> { "右手食指" };

            var session = new GameSession(content);
            session.Restore(save);
            Assert.AreEqual("v1.ch002", session.Save.ChapterId);
            Assert.AreEqual("scene.ch002.dust", session.Save.SceneId);
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch002.cry"));
        }

        [Test]
        public void CompletedChapterFiveSaveAdvancesIntoChapterSix()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var save = SaveGame.NewGame();
            save.ChapterId = "v1.ch005";
            save.SceneId = "scene.ch005.village";
            save.CurrentPlaceId = "place.ch005.village";
            save.CompletedChapterIds = new List<string> { "v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004", "v1.ch005" };
            save.Flags["ch005.completed"] = true;
            save.Flags["ch03.rememberedName"] = true;
            save.Flags["lulu.present"] = true;
            save.Party = new List<string> { "char.shirada", "char.lulunarde" };
            save.Inventory = new List<string> { "item.moonStone" };
            save.ErosionState.MetalizedFingers = new List<string> { "右手食指" };

            var session = new GameSession(content);
            session.Restore(save);
            Assert.AreEqual("v1.ch006", session.Save.ChapterId);
            Assert.AreEqual("scene.ch006.villageStart", session.Save.SceneId);
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch006.movingLight"));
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
            session.Perform("action.ch001.wake");
            Assert.AreEqual("scene.ch001.bonePlain", session.Save.SceneId);
        }
    }
}
