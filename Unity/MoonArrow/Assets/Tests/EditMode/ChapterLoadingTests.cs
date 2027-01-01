using System.Linq;
using MoonArrow.Engine.Models;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class ChapterLoadingTests
    {
        [Test]
        public void LoadsFullVolumeCatalogWithStableIds()
        {
            var content = PlaythroughSupport.LoadCatalog();
            Assert.AreEqual(121, content.Catalog.Chapters.Count);
            Assert.AreEqual(7, content.Catalog.Arcs.Count);
            Assert.AreEqual("楔子", content.GetChapter("v1.ch000")?.TitleFromOutline);
            Assert.AreEqual("甦醒", content.GetChapter("v1.ch001")?.TitleFromOutline);
            Assert.AreEqual("雷狼", content.GetChapter("v1.ch025")?.TitleFromOutline);
            Assert.AreEqual("v1.ch054", content.GetChapter("v1.ch054")?.Id);
            Assert.AreEqual("v1.ch104", content.GetChapter("v1.ch104")?.Id);
            Assert.AreEqual(ContentStatus.Reserved, content.GetChapter("v1.ch116")?.ContentStatus);
            Assert.AreEqual(PlayableState.ReservedSlot, content.GetChapter("v1.ch120")?.PlayableState);
        }

        [Test]
        public void FirstSectionCoversChapter00To25()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var section = content.Catalog.GameSections.FirstOrDefault(s => s.Id == "v1.section.exploration");
            Assert.NotNull(section);
            Assert.AreEqual("第一大章", section.Title);
            Assert.AreEqual("第一節（探索篇）", section.Subtitle);
            Assert.AreEqual(0, section.ChapterStart);
            Assert.AreEqual(25, section.ChapterEnd);

            var playable = content.Catalog.Chapters.Where(c => c.IsPlayable).Select(c => c.Id).ToArray();
            var expected = Enumerable.Range(0, 26).Select(i => $"v1.ch{i:000}").ToArray();
            CollectionAssert.AreEqual(expected, playable);
        }

        [Test]
        public void LaterChaptersStayHonestlyUnplayable()
        {
            var content = PlaythroughSupport.LoadCatalog();
            Assert.AreEqual(PlayableState.Playable, content.GetChapter("v1.ch021")?.PlayableState);
            Assert.AreEqual(PlayableState.Playable, content.GetChapter("v1.ch025")?.PlayableState);
            Assert.AreEqual(PlayableState.BodyUnavailable, content.GetChapter("v1.ch026")?.PlayableState);
            Assert.AreEqual(PlayableState.BodyUnavailable, content.GetChapter("v1.ch027")?.PlayableState);
            Assert.AreEqual(ContentStatus.Outline, content.GetChapter("v1.ch028")?.ContentStatus);
            Assert.IsTrue(content.Scripts.ContainsKey("v1.script.ch021"));
            Assert.IsTrue(content.DataPacks["v1.pack.ch021"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch025"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch016"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch006"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch011"].Interactive);
            Assert.IsTrue(content.DataPacks["v1.pack.ch013"].Items.Any(i => i.PlayerVisibleName == "蛋形物"));
            Assert.AreEqual("鏡中的求救聲", content.GetChapter("v1.ch002")?.TitleFromOutline);
            Assert.AreEqual("不知道先生", content.GetChapter("v1.ch003")?.TitleFromOutline);
            Assert.AreEqual("藍色果實", content.GetChapter("v1.ch004")?.TitleFromOutline);
            Assert.AreEqual("遠方的燈火", content.GetChapter("v1.ch005")?.TitleFromOutline);
            Assert.AreEqual("侵蝕", content.GetChapter("v1.ch006")?.TitleFromOutline);
            Assert.AreEqual("機械共鳴", content.GetChapter("v1.ch010")?.TitleFromOutline);
            Assert.AreEqual("逃亡", content.GetChapter("v1.ch011")?.TitleFromOutline);
            Assert.AreEqual("裂痕關", content.GetChapter("v1.ch015")?.TitleFromOutline);
            Assert.AreEqual("邊境之門", content.GetChapter("v1.ch016")?.TitleFromOutline);
            Assert.AreEqual("無人接替", content.GetChapter("v1.ch017")?.TitleFromOutline);
            Assert.AreEqual("火光", content.GetChapter("v1.ch018")?.TitleFromOutline);
            Assert.AreEqual("一半", content.GetChapter("v1.ch019")?.TitleFromOutline);
            Assert.AreEqual("懸賞榜", content.GetChapter("v1.ch020")?.TitleFromOutline);
        }

        [Test]
        public void PlayableScriptsLoadForOpeningChapters()
        {
            var content = PlaythroughSupport.LoadCatalog();
            Assert.AreEqual("scene.ch000.wedge", content.GetScript(content.GetChapter("v1.ch000"))?.StartSceneId);
            Assert.AreEqual(4, content.GetScript(content.GetChapter("v1.ch001"))?.Scenes.Count);
            Assert.AreEqual("scene.ch002.dust", content.GetScript(content.GetChapter("v1.ch002"))?.StartSceneId);
            Assert.AreEqual("scene.ch005.afterFruit", content.GetScript(content.GetChapter("v1.ch005"))?.StartSceneId);
            Assert.AreEqual("record.ch002.moonStone.sample", content.GetScript(content.GetChapter("v1.ch002"))?.Records.FirstOrDefault()?.Id);
            Assert.AreEqual("scene.ch006.villageStart", content.GetScript(content.GetChapter("v1.ch006"))?.StartSceneId);
            Assert.AreEqual("scene.ch010.controlAfter", content.GetScript(content.GetChapter("v1.ch010"))?.StartSceneId);
            Assert.AreEqual("item.badge30101", content.GetScript(content.GetChapter("v1.ch008"))?.Records.FirstOrDefault()?.AnchorItemId);
            Assert.AreEqual("scene.ch011.standbyBreak", content.GetScript(content.GetChapter("v1.ch011"))?.StartSceneId);
            Assert.AreEqual("scene.ch013.recessMorning", content.GetScript(content.GetChapter("v1.ch013"))?.StartSceneId);
            Assert.AreEqual("scene.ch015.leavePavilion", content.GetScript(content.GetChapter("v1.ch015"))?.StartSceneId);
            Assert.AreEqual("place.ch014.pavilion", content.GetScript(content.GetChapter("v1.ch015"))?.Records.FirstOrDefault()?.PlaceId);
            Assert.AreEqual("scene.ch016.collapsedGate", content.GetScript(content.GetChapter("v1.ch016"))?.StartSceneId);
            Assert.AreEqual("place.ch018.plaque", content.GetScript(content.GetChapter("v1.ch018"))?.Records.FirstOrDefault()?.PlaceId);
            Assert.AreEqual("scene.ch020.cityRoad", content.GetScript(content.GetChapter("v1.ch020"))?.StartSceneId);
            Assert.AreEqual("record.ch020.bounty", content.GetScript(content.GetChapter("v1.ch020"))?.Records.FirstOrDefault()?.Id);
            Assert.AreEqual("scene.ch021.southGate", content.GetScript(content.GetChapter("v1.ch021"))?.StartSceneId);
            Assert.AreEqual("scene.ch023.morningHouse", content.GetScript(content.GetChapter("v1.ch023"))?.StartSceneId);
            Assert.AreEqual("scene.ch025.canalAlley", content.GetScript(content.GetChapter("v1.ch025"))?.StartSceneId);
            Assert.AreEqual("record.ch025.dutyBoard", content.GetScript(content.GetChapter("v1.ch025"))?.Records.FirstOrDefault()?.Id);
        }
    }
}
