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
    public sealed class Milestone5BoundaryAndSaveTests
    {
        [Test]
        public void ChapterSixteenToTwentyPacksAndScriptsLoad()
        {
            var content = PlaythroughSupport.LoadCatalog();
            for (var index = 16; index <= 20; index++)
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
            Assert.IsTrue(content.GetChapter("v1.ch021")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch021"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch016"].Items.Any(i => i.Id == "item.eggShaped" && i.PlayerVisibleName == "蛋形物"));
            Assert.IsTrue(content.DataPacks["v1.pack.ch017"].Items.Any(i => i.Id == "item.potteryShards"));
            Assert.IsTrue(content.DataPacks["v1.pack.ch020"].Items.Any(i => i.Id == "item.travelPack"));
        }

        [Test]
        public void KnowledgeBoundaryHoldsThroughChapter20()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 20);

            var facts = session.VisibleCodexFacts();
            Assert.IsFalse(facts.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("傑西卡即露露的導師")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("露露納德已死")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("1998")));
            Assert.IsFalse(facts.Any(f => f.Text.Contains("天音")));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.defenseHoles"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.noSuccessor"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.lockeJenny"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.halfRation"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.bountyRecorded"));
            Assert.IsTrue(facts.Any(f => f.Id == "fact.character.freeGuildAndCup"));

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
            PlaythroughSupport.PlayThroughChapter(session, 15);
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.defenseHoles"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.noSuccessor"));

            PlaythroughSupport.FinishChapter16(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.defenseHoles"));
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.wallFigure"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.noSuccessor"));

            PlaythroughSupport.FinishChapter17(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.noSuccessor"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.lockeJenny"));
        }

        [Test]
        public void PlaceAnchorReadsInterruptAndKeepMissingFragments()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 15);
            Assert.AreEqual("v1.ch016", session.Save.ChapterId);

            var wrongPlace = session.AttemptRecordRead("record.ch016.templeRecall");
            Assert.AreEqual(RecordReadStatus.Interrupted, wrongPlace.Status);
            StringAssert.Contains("場域", wrongPlace.InterruptionReason);
            Assert.AreEqual("……", wrongPlace.DisplayedFragments.Last());

            session.Inspect("hotspot.ch016.enterGap");
            session.Inspect("hotspot.ch016.stoneSlots");
            session.Inspect("hotspot.ch016.eggStuck");
            session.Inspect("hotspot.ch016.clearedPath");
            session.Perform("action.ch016.toDefense");
            var recorded = session.AttemptRecordRead("record.ch016.templeRecall");
            Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
            Assert.AreEqual("懸浮神庭。淡金色輪廓。", recorded.DisplayedFragments[0]);
            CollectionAssert.Contains(recorded.DisplayedFragments, "……");

            PlaythroughSupport.FinishChapter16(session);
            session.Inspect("hotspot.ch017.figureLeaves");
            session.Inspect("hotspot.ch017.noStairs");
            session.Inspect("hotspot.ch017.blackWall");
            session.Perform("action.ch017.enterRoom");
            var pottery = session.AttemptRecordRead("record.ch017.pottery");
            Assert.AreEqual(RecordReadStatus.Recorded, pottery.Status);
            CollectionAssert.Contains(pottery.DisplayedFragments, "……");

            PlaythroughSupport.FinishChapter17(session);
            session.Inspect("hotspot.ch018.lockSpeaks");
            session.Inspect("hotspot.ch018.askPurpose");
            session.Inspect("hotspot.ch018.noMemory");
            var plaqueWrong = session.AttemptRecordRead("record.ch018.plaque");
            Assert.AreEqual(RecordReadStatus.Interrupted, plaqueWrong.Status);
            session.Perform("action.ch018.toPlaque");
            var plaque = session.AttemptRecordRead("record.ch018.plaque");
            Assert.AreEqual(RecordReadStatus.Recorded, plaque.Status);
            CollectionAssert.Contains(plaque.DisplayedFragments, "……");
        }

        [Test]
        public void SaveAndLoadAcrossChapterSeventeenKeepsPotteryAndErosion()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 16);
            session.Inspect("hotspot.ch017.figureLeaves");
            session.Inspect("hotspot.ch017.noStairs");
            session.Inspect("hotspot.ch017.blackWall");
            session.Perform("action.ch017.enterRoom");
            session.Inspect("hotspot.ch017.slitWatch");
            session.Inspect("hotspot.ch017.emptyRoom");
            session.Inspect("hotspot.ch017.bootPrints");
            session.Inspect("hotspot.ch017.unreadablePlaque");
            session.Inspect("hotspot.ch017.closedDoor");
            session.Inspect("hotspot.ch017.hiddenNiche");
            session.Inspect("hotspot.ch017.readPottery");

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m5_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);

                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                Assert.AreEqual("v1.ch017", restored.Save.ChapterId);
                CollectionAssert.Contains(restored.Save.Inventory, "item.potteryShards");
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                CollectionAssert.Contains(restored.Save.Inventory, "item.eggShaped");
                Assert.IsTrue(restored.Save.ErosionState.Notes.Any(n => n.Contains("割裂痛")));
                CollectionAssert.Contains(restored.Save.Party, "char.lulunarde");
                Assert.AreEqual("視角：希拉達", restored.Snapshot().ViewpointLabel);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CompletedChapterFifteenSaveAdvancesIntoChapterSixteen()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var save = SaveGame.NewGame();
            save.ChapterId = "v1.ch015";
            save.SceneId = "scene.ch015.giantGate";
            save.CurrentPlaceId = "place.ch015.giantGate";
            save.CompletedChapterIds = Enumerable.Range(0, 16).Select(i => $"v1.ch{i:000}").ToList();
            save.Flags["ch015.completed"] = true;
            save.Flags["ch03.rememberedName"] = true;
            save.Flags["lulu.present"] = true;
            save.Party = new List<string> { "char.shirada", "char.lulunarde" };
            save.Inventory = new List<string> { "item.moonStone", "item.badge30101", "item.eggShaped" };
            save.ErosionState.MetalizedFingers = new List<string> { "右手食指", "右手中指" };
            save.ErosionState.DetectedRateText = "1.1%";

            var session = new GameSession(content);
            session.Restore(save);
            Assert.AreEqual("v1.ch016", session.Save.ChapterId);
            Assert.AreEqual("scene.ch016.collapsedGate", session.Save.SceneId);
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            CollectionAssert.Contains(session.Save.Inventory, "item.eggShaped");
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch016.enterGap"));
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
                EncounterId = "enc.ch020.bountyBoard",
                Mode = EncounterMode.Observe,
                Participants = new List<string> { "char.shirada", "char.lulunarde" },
                DutyId = "duty.bounty.observe",
                CombatProfileId = null
            });
            Assert.IsFalse(outcome.Resolved);
            StringAssert.Contains("尚未接入", outcome.Summary);
        }
    }
}
