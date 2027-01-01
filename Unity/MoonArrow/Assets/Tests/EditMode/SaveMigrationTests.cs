using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Save;
using Newtonsoft.Json;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class SaveMigrationTests
    {
        [Test]
        public void RoundTripCurrentSchema()
        {
            var dir = Path.Combine(Path.GetTempPath(), "moonarrow_save_" + Guid.NewGuid().ToString("N"));
            try
            {
                var store = new FileSaveStore(dir);
                var save = SaveGame.NewGame();
                save.Flags["ch001.awake"] = true;
                save.Inventory = new List<string> { "item.moonStone" };
                store.Save(save);
                var loaded = store.Load();
                Assert.AreEqual(1, loaded.SaveSchemaVersion);
                Assert.IsTrue(loaded.Flags["ch001.awake"]);
                CollectionAssert.AreEqual(new[] { "item.moonStone" }, loaded.Inventory);
                Assert.AreEqual("v1.ch000", loaded.ChapterId);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void MigratesSchemaZeroIntegerChapter()
        {
            var v0 = new SaveGameV0
            {
                SaveSchemaVersion = 0,
                Chapter = 1,
                Flags = new Dictionary<string, bool> { ["ch000.completed"] = true },
                Inventory = new List<string> { "item.scrap" }
            };
            var json = JsonConvert.SerializeObject(v0);
            var migrated = new SaveMigrator().Migrate(json);

            Assert.AreEqual(1, migrated.SaveSchemaVersion);
            Assert.AreEqual("v1.ch001", migrated.ChapterId);
            Assert.IsTrue(migrated.Flags["ch000.completed"]);
            CollectionAssert.AreEqual(new[] { "item.scrap" }, migrated.Inventory);
            Assert.AreEqual("0", migrated.Legacy["migratedFrom"]);
            Assert.AreEqual("1", migrated.Legacy["v0.chapter"]);
            Assert.AreEqual("scene.ch001.cocoon", migrated.SceneId);
            Assert.AreEqual("place.ch001.void", migrated.CurrentPlaceId);
        }

        [Test]
        public void RestoredSchemaZeroChapterOneCanContinuePlay()
        {
            var v0 = new SaveGameV0
            {
                SaveSchemaVersion = 0,
                Chapter = 1,
                Flags = new Dictionary<string, bool> { ["ch000.completed"] = true },
                Inventory = new List<string>()
            };
            var migrated = new SaveMigrator().Migrate(JsonConvert.SerializeObject(v0));
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.Restore(migrated);

            Assert.AreEqual("v1.ch001", session.Save.ChapterId);
            Assert.AreEqual("scene.ch001.cocoon", session.Save.SceneId);
            Assert.AreEqual("place.ch001.void", session.Save.CurrentPlaceId);
            var snapshot = session.Snapshot();
            Assert.AreEqual("scene.ch001.cocoon", snapshot.Scene?.Id);
            Assert.IsTrue(snapshot.VisibleHotspots.Any(h => h.Id == "hotspot.ch001.lightBands"));
            Assert.IsTrue(snapshot.VisibleActions.Any(a => a.Id == "action.ch001.wake"));

            session.Inspect("hotspot.ch001.lightBands");
            session.Perform("action.ch001.wake");
            Assert.AreEqual("scene.ch001.bonePlain", session.Save.SceneId);
            Assert.AreEqual("place.ch001.bonePlain", session.Save.CurrentPlaceId);
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch001.hands"));
        }

        [Test]
        public void RestoreRepairsMismatchedSceneForMigratedChapter()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var broken = SaveGame.NewGame();
            broken.ChapterId = "v1.ch001";
            broken.SceneId = "scene.ch000.wedge";
            broken.CurrentPlaceId = "place.ch000.wedge";
            var session = new GameSession(content);
            session.Restore(broken);
            Assert.AreEqual("scene.ch001.cocoon", session.Save.SceneId);
            Assert.AreEqual("scene.ch001.cocoon", session.Snapshot().Scene?.Id);
            session.Perform("action.ch001.wake");
            Assert.AreEqual("scene.ch001.bonePlain", session.Save.SceneId);
        }

        [Test]
        public void RejectsUnknownFutureSchema()
        {
            var ex = Assert.Throws<SaveException>(() =>
                new SaveMigrator().Migrate("{\"saveSchemaVersion\":99}"));
            Assert.AreEqual(SaveErrorCode.UnsupportedSchema, ex.Code);
            Assert.AreEqual(99, ex.SchemaVersion);
        }
    }
}
