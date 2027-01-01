using System.IO;
using System.Linq;
using MoonArrow.Engine.Narrative;
using NUnit.Framework;
using UnityEngine;

namespace MoonArrow.Engine.Tests
{
    public sealed class AllJsonFilesAndCh01RuntimeTests
    {
        [Test]
        public void DeserializesAll175UnmodifiedJsonFilesCleanly()
        {
            var loader = PlaythroughSupport.CreateLoader();
            var root = loader.ResourceRootPath;
            var allJsonFiles = Directory.GetFiles(root, "*.json", SearchOption.AllDirectories);
            Assert.AreEqual(175, allJsonFiles.Length, "Expected exactly 175 JSON files under StreamingAssets/GameData.");

            var content = loader.LoadCatalog();
            Assert.NotNull(content.Manifest);
            Assert.AreEqual("v1", content.Manifest.VolumeId);
            Assert.AreEqual("第八石柱", content.Manifest.VolumeTitle);
            Assert.AreEqual(149, content.Bible.Facts.Count);
            Assert.AreEqual(2, content.Bible.Characters.Count);
            Assert.AreEqual(6, content.Bible.Items.Count);
            Assert.AreEqual("月矢", content.LocaleUi["appTitle"]);
            Assert.AreEqual(7, content.LocaleUi.Count);
            Assert.AreEqual(121, content.Catalog.Chapters.Count);
            Assert.AreEqual(24, content.DataPacks.Count);
            Assert.AreEqual(26, content.Scripts.Count);

            var chapterFiles = loader.LoadAllChapterFiles();
            Assert.AreEqual(121, chapterFiles.Count);
            for (var i = 0; i <= 120; i++)
            {
                var id = $"v1.ch{i:000}";
                Assert.IsTrue(chapterFiles.ContainsKey(id), $"Missing chapter file for {id}");
                Assert.AreEqual(content.GetChapter(id).TitleFromOutline, chapterFiles[id].TitleFromOutline);
            }

            // 1 manifest + 1 bible + 1 locale + 1 catalog + 121 chapters + 24 packs + 26 scripts = 175
            Assert.AreEqual(175, 1 + 1 + 1 + 1 + chapterFiles.Count + content.DataPacks.Count + content.Scripts.Count);
        }

        [Test]
        public void Ch01BonePlainToMirrorWallRuntimeFlowMatchesCanonScript()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartAtChapterScene("v1.ch001", "scene.ch001.bonePlain");

            var s0 = session.Snapshot();
            Assert.AreEqual("v1.ch001", s0.Chapter.Id);
            Assert.AreEqual("scene.ch001.bonePlain", s0.Scene.Id);
            Assert.AreEqual("骨原", s0.Scene.Title);
            Assert.AreEqual("視角：無名旅者", s0.ViewpointLabel);
            Assert.IsTrue(s0.VisibleHotspots.Any(h => h.Id == "hotspot.ch001.bones"));
            Assert.IsTrue(s0.VisibleHotspots.Any(h => h.Id == "hotspot.ch001.hands"));
            Assert.IsTrue(s0.VisibleHotspots.Any(h => h.Id == "hotspot.ch001.metalScraps"));

            session.Inspect("hotspot.ch001.bones");
            StringAssert.Contains("碎裂的骨片", session.LastMessage);

            session.Inspect("hotspot.ch001.hands");
            Assert.IsTrue(session.VisibleCodexFacts().Any(f => f.Id == "fact.character.noMemory"));

            session.Perform("action.ch001.hide");
            Assert.IsTrue(session.Snapshot().VisibleHotspots.Any(h => h.Id == "hotspot.ch001.beast"));
            session.Inspect("hotspot.ch001.beast");

            session.Perform("action.ch001.walk");
            Assert.AreEqual("scene.ch001.cliff", session.Save.SceneId);
            session.Inspect("hotspot.ch001.cry");

            session.Perform("action.ch001.approachMirror");
            Assert.AreEqual("scene.ch001.mirrorWall", session.Save.SceneId);
            Assert.AreEqual("鏡壁", session.Snapshot().Scene.Title);

            session.Inspect("hotspot.ch001.mirrors");
            session.Perform("action.ch001.touchMirror");
            CollectionAssert.Contains(session.Save.ErosionState.MetalizedFingers, "右手食指");
            Assert.IsTrue(session.Save.Flags["weapon.form.moonEclipse.fragment"]);

            session.Inspect("hotspot.ch001.finger");
            StringAssert.Contains("銀白色結構", session.LastMessage);
        }
    }
}
