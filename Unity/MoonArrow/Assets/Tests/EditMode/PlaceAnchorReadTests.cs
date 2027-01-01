using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Record;
using MoonArrow.Engine.Save;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class PlaceAnchorReadTests
    {
        private static readonly RecordDefinition SampleDefinition = new RecordDefinition
        {
            Id = "record.ch002.moonStone.sample",
            PlaceId = "place.ch002.crystalCave",
            AnchorItemId = "item.moonStone",
            Fragments = new List<RecordFragment>
            {
                new RecordFragment("月之石…", false),
                new RecordFragment("", true)
            },
            MissingMask = new List<string> { "後半句缺失" },
            CharacterVisible = true
        };

        [Test]
        public void SuccessfulReadKeepsMissingFragments()
        {
            var reader = new PlaceAnchorReader();
            var result = reader.Read(
                SampleDefinition,
                "place.ch002.crystalCave",
                new[] { "item.moonStone" },
                true);

            Assert.AreEqual(RecordReadStatus.Recorded, result.Status);
            Assert.AreEqual("月之石…", result.DisplayedFragments[0]);
            Assert.AreEqual("……", result.DisplayedFragments[1]);
            Assert.IsFalse(string.Concat(result.DisplayedFragments).Contains("導師"));
        }

        [Test]
        public void MissingPlaceInterruptsWithoutCompleting()
        {
            var reader = new PlaceAnchorReader();
            var result = reader.Read(
                SampleDefinition,
                "place.ch001.bonePlain",
                new[] { "item.moonStone" },
                true);

            Assert.AreEqual(RecordReadStatus.Interrupted, result.Status);
            StringAssert.Contains("場域", result.InterruptionReason);
            Assert.AreEqual("……", result.DisplayedFragments.Last());
        }

        [Test]
        public void MissingAnchorInterruptsWithoutCompleting()
        {
            var reader = new PlaceAnchorReader();
            var result = reader.Read(
                SampleDefinition,
                "place.ch002.crystalCave",
                Array.Empty<string>(),
                false);

            Assert.AreEqual(RecordReadStatus.Interrupted, result.Status);
            Assert.AreEqual("……", result.DisplayedFragments.Last());
        }

        [Test]
        public void PackSampleUsesUnifiedFormat()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var pack = content.DataPacks["v1.pack.ch002"];
            Assert.AreEqual(1, pack.FormatVersion);
            Assert.AreEqual("place.ch002.crystalCave", pack.Records.FirstOrDefault()?.PlaceId);
            Assert.AreEqual("item.moonStone", pack.Records.FirstOrDefault()?.AnchorItemId);

            Assert.IsTrue(content.DataPacks["v1.pack.ch006"].Interactive);
            Assert.AreEqual("record.ch006.terminal", content.DataPacks["v1.pack.ch006"].Records.FirstOrDefault()?.Id);
            Assert.IsTrue(content.DataPacks["v1.pack.ch011"].Interactive);
            Assert.AreEqual("record.ch011.evacuate", content.DataPacks["v1.pack.ch011"].Records.FirstOrDefault()?.Id);
            Assert.IsTrue(content.DataPacks["v1.pack.ch016"].Interactive);
            Assert.AreEqual("record.ch016.templeRecall", content.DataPacks["v1.pack.ch016"].Records.FirstOrDefault()?.Id);
            Assert.IsTrue(content.DataPacks["v1.pack.ch021"].Interactive);
            Assert.AreEqual("record.ch021.menu", content.DataPacks["v1.pack.ch021"].Records.FirstOrDefault()?.Id);
            Assert.IsTrue(content.DataPacks["v1.pack.ch025"].Interactive);
        }

        [Test]
        public void SampleReadDoesNotMutatePlayerSessionOrSaveSlot()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var player = new GameSession(content);
            player.StartNewGame();
            player.Inspect("hotspot.ch000.eighthPillar");
            var before = player.Save.Clone();

            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_test_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                store.Save(player.Save);

                var interrupted = RecordReadSample.Evaluate(
                    content,
                    "place.ch001.bonePlain",
                    new[] { "item.moonStone" });
                Assert.AreEqual(RecordReadStatus.Interrupted, interrupted.Status);

                var recorded = RecordReadSample.Evaluate(
                    content,
                    "place.ch002.crystalCave",
                    new[] { "item.moonStone" });
                Assert.AreEqual(RecordReadStatus.Recorded, recorded.Status);
                CollectionAssert.Contains(recorded.DisplayedFragments, "……");

                Assert.AreEqual(before.ChapterId, player.Save.ChapterId);
                Assert.AreEqual(before.SceneId, player.Save.SceneId);
                Assert.AreEqual(before.CurrentPlaceId, player.Save.CurrentPlaceId);
                CollectionAssert.AreEqual(before.Inventory, player.Save.Inventory);

                var loaded = store.Load();
                Assert.AreEqual(before.ChapterId, loaded.ChapterId);
                Assert.AreEqual(before.SceneId, loaded.SceneId);
                Assert.AreEqual(before.CurrentPlaceId, loaded.CurrentPlaceId);
                CollectionAssert.AreEqual(before.Inventory, loaded.Inventory);
                CollectionAssert.AreEqual(before.Records.Select(r => r.Id).ToList(), loaded.Records.Select(r => r.Id).ToList());
                CollectionAssert.DoesNotContain(loaded.Inventory, "item.moonStone");
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }
    }
}
