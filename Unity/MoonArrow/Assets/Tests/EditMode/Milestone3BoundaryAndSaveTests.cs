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
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class Milestone3BoundaryAndSaveTests
    {
        [Test]
        public void ChapterSixToTenPacksAndScriptsLoad()
        {
            var content = PlaythroughSupport.LoadCatalog();
            for (var index = 6; index <= 10; index++)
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
            Assert.IsTrue(content.GetChapter("v1.ch011")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch011"].Interactive);
            Assert.IsTrue(content.GetChapter("v1.ch016")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch016"].Interactive);
            Assert.IsTrue(content.GetChapter("v1.ch021")?.IsPlayable ?? false);
            Assert.IsTrue(content.DataPacks["v1.pack.ch021"].Interactive);
        }

        [Test]
        public void KnowledgeBoundaryHoldsThroughChapter10()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 10);

            var facts = session.VisibleCodexFacts();
            Assert.IsFalse(facts.Any(f => f.Layer == KnowledgeLayer.Author));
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
            PlaythroughSupport.PlayThroughChapter(session, 5);
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.erosionDetect"));

            PlaythroughSupport.FinishChapter06(session);
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.erosionDetect"));
            Assert.IsFalse(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.skyWithoutMoon"));
        }

        [Test]
        public void PlaceAnchorReadsInterruptAndKeepMissingFragments()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 5);

            session.Inspect("hotspot.ch006.shadow");
            session.Inspect("hotspot.ch006.movingLight");
            session.Perform("action.ch006.followLight");
            session.Inspect("hotspot.ch006.cabinet");
            session.Inspect("hotspot.ch006.jars");
            session.Inspect("hotspot.ch006.hiddenSlot");
            session.Perform("action.ch006.fleeSmoke");

            var recorded = session.AttemptRecordRead("record.ch006.terminal");
            Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
            Assert.AreEqual("侵蝕反應：1.1%", recorded.DisplayedFragments[0]);
            CollectionAssert.Contains(recorded.DisplayedFragments, "……");

            PlaythroughSupport.FinishChapter06(session);
            var wrongPlace = session.AttemptRecordRead("record.ch006.terminal");
            Assert.AreEqual(RecordReadStatus.Interrupted, wrongPlace.Status);
            StringAssert.Contains("場域", wrongPlace.InterruptionReason);

            PlaythroughSupport.FinishChapter07(session);
            var missingBadge = session.AttemptRecordRead("record.ch008.badge30101");
            Assert.AreEqual(RecordReadStatus.Interrupted, missingBadge.Status);

            session.Inspect("hotspot.ch008.badge");
            var badgeRead = session.AttemptRecordRead("record.ch008.badge30101");
            Assert.AreEqual(RecordReadStatus.Recorded, badgeRead.Status);
            Assert.AreEqual("30101", badgeRead.DisplayedFragments[0]);
            Assert.IsFalse(string.Concat(badgeRead.DisplayedFragments).Contains("導師"));
        }

        [Test]
        public void SaveAndLoadAcrossChapterEightKeepsBadgeAndErosion()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 7);
            session.Inspect("hotspot.ch008.badge");

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_m3_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(session.Save);

                var loaded = store.Load();
                var restored = new GameSession(content);
                restored.Restore(loaded);
                Assert.AreEqual("v1.ch008", restored.Save.ChapterId);
                CollectionAssert.Contains(restored.Save.Inventory, "item.badge30101");
                CollectionAssert.Contains(restored.Save.Inventory, "item.moonStone");
                Assert.AreEqual("1.1%", restored.Save.ErosionState.DetectedRateText);
                CollectionAssert.Contains(restored.Save.Party, "char.lulunarde");
                Assert.AreEqual("視角：希拉達", restored.Snapshot().ViewpointLabel);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void ReservedCombatStillDoesNotPretendBattleExists()
        {
            var outcome = new ReservedCombatModule().Resolve(new EncounterRequest
            {
                EncounterId = "enc.ch009.inspector",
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
