using System.Linq;
using MoonArrow.Engine.Narrative;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class ChapterContinuityTests
    {
        [Test]
        public void Chapter00Through05StayContinuous()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.FinishOpening(session);
            Assert.AreEqual("v1.ch002", session.Save.ChapterId);
            Assert.AreEqual("視角：無名旅者", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter02(session);
            Assert.AreEqual("v1.ch003", session.Save.ChapterId);
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            Assert.IsTrue(session.Save.Flags["lulu.present"]);
            Assert.AreEqual("視角：無名旅者", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter03(session);
            Assert.AreEqual("v1.ch004", session.Save.ChapterId);
            Assert.IsTrue(session.Save.Flags["ch03.rememberedName"]);
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
            CollectionAssert.Contains(session.Save.Party, "char.shirada");

            PlaythroughSupport.FinishChapter04(session);
            Assert.AreEqual("v1.ch005", session.Save.ChapterId);
            Assert.IsTrue(session.Save.ErosionState.Notes.Any(n => n.Contains("劇烈發熱")));

            PlaythroughSupport.FinishChapter05(session);
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch005");
            Assert.AreEqual("v1.ch006", session.Save.ChapterId);
            Assert.AreEqual("scene.ch006.villageStart", session.Save.SceneId);
            Assert.IsTrue(content.GetChapter("v1.ch006")?.IsPlayable ?? false);
        }

        [Test]
        public void Chapter00Through10StayContinuous()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 5);
            Assert.AreEqual("v1.ch006", session.Save.ChapterId);

            PlaythroughSupport.FinishChapter06(session);
            Assert.AreEqual("v1.ch007", session.Save.ChapterId);
            Assert.AreEqual("1.1%", session.Save.ErosionState.DetectedRateText);
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter07(session);
            Assert.AreEqual("v1.ch008", session.Save.ChapterId);

            PlaythroughSupport.FinishChapter08(session);
            Assert.AreEqual("v1.ch009", session.Save.ChapterId);
            CollectionAssert.Contains(session.Save.Inventory, "item.badge30101");

            PlaythroughSupport.FinishChapter09(session);
            Assert.AreEqual("v1.ch010", session.Save.ChapterId);

            PlaythroughSupport.FinishChapter10(session);
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch010");
            Assert.AreEqual("v1.ch011", session.Save.ChapterId);
            Assert.AreEqual("scene.ch011.standbyBreak", session.Save.SceneId);
            Assert.IsTrue(content.GetChapter("v1.ch011")?.IsPlayable ?? false);
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
        }

        [Test]
        public void Chapter00Through15StayContinuous()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 10);
            Assert.AreEqual("v1.ch011", session.Save.ChapterId);
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter11(session);
            Assert.AreEqual("v1.ch012", session.Save.ChapterId);
            Assert.AreEqual("scene.ch012.breakMirror", session.Save.SceneId);

            PlaythroughSupport.FinishChapter12(session);
            Assert.AreEqual("v1.ch013", session.Save.ChapterId);
            CollectionAssert.Contains(session.Save.ErosionState.MetalizedFingers, "右手中指");

            PlaythroughSupport.FinishChapter13(session);
            Assert.AreEqual("v1.ch014", session.Save.ChapterId);
            CollectionAssert.Contains(session.Save.Inventory, "item.eggShaped");

            PlaythroughSupport.FinishChapter14(session);
            Assert.AreEqual("v1.ch015", session.Save.ChapterId);
            Assert.AreEqual("scene.ch015.leavePavilion", session.Save.SceneId);

            PlaythroughSupport.FinishChapter15(session);
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch015");
            Assert.AreEqual("v1.ch016", session.Save.ChapterId);
            Assert.AreEqual("scene.ch016.collapsedGate", session.Save.SceneId);
            Assert.IsTrue(content.GetChapter("v1.ch016")?.IsPlayable ?? false);
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            CollectionAssert.Contains(session.Save.Inventory, "item.eggShaped");
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
        }

        [Test]
        public void Chapter00Through20StayContinuous()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 15);
            Assert.AreEqual("v1.ch016", session.Save.ChapterId);
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter16(session);
            Assert.AreEqual("v1.ch017", session.Save.ChapterId);
            Assert.AreEqual("scene.ch017.followFigure", session.Save.SceneId);

            PlaythroughSupport.FinishChapter17(session);
            Assert.AreEqual("v1.ch018", session.Save.ChapterId);
            CollectionAssert.Contains(session.Save.Inventory, "item.potteryShards");

            PlaythroughSupport.FinishChapter18(session);
            Assert.AreEqual("v1.ch019", session.Save.ChapterId);
            Assert.IsTrue(session.Save.Flags["ch018.fingerSeen"]);

            PlaythroughSupport.FinishChapter19(session);
            Assert.AreEqual("v1.ch020", session.Save.ChapterId);
            Assert.AreEqual("scene.ch020.cityRoad", session.Save.SceneId);

            PlaythroughSupport.FinishChapter20(session);
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch020");
            Assert.AreEqual("v1.ch021", session.Save.ChapterId);
            Assert.AreEqual("scene.ch021.southGate", session.Save.SceneId);
            Assert.IsTrue(content.GetChapter("v1.ch021")?.IsPlayable ?? false);
            CollectionAssert.Contains(session.Save.Inventory, "item.travelPack");
            CollectionAssert.Contains(session.Save.Inventory, "item.grayCloth");
            Assert.IsTrue(session.Save.ErosionState.WrappedInCloth);
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
        }

        [Test]
        public void Chapter00Through25StayContinuous()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.PlayThroughChapter(session, 20);
            Assert.AreEqual("v1.ch021", session.Save.ChapterId);
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);

            PlaythroughSupport.FinishChapter21(session);
            Assert.AreEqual("v1.ch022", session.Save.ChapterId);
            Assert.AreEqual("scene.ch022.afterCup", session.Save.SceneId);

            PlaythroughSupport.FinishChapter22(session);
            Assert.AreEqual("v1.ch023", session.Save.ChapterId);
            Assert.AreEqual("scene.ch023.morningHouse", session.Save.SceneId);

            PlaythroughSupport.FinishChapter23(session);
            Assert.AreEqual("v1.ch024", session.Save.ChapterId);
            Assert.AreEqual("scene.ch024.leaveGuild", session.Save.SceneId);

            PlaythroughSupport.FinishChapter24(session);
            Assert.AreEqual("v1.ch025", session.Save.ChapterId);
            Assert.AreEqual("scene.ch025.canalAlley", session.Save.SceneId);
            Assert.IsTrue(session.Save.ErosionState.Notes.Any(n => n.Contains("赤紅細光")));

            PlaythroughSupport.FinishChapter25(session);
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch025");
            Assert.AreEqual("v1.ch025", session.Save.ChapterId);
            Assert.IsTrue(session.Save.Flags["section.exploration.complete"]);
            Assert.IsTrue(session.Snapshot().FirstSectionComplete);
            StringAssert.Contains("第一大章探索暫告段落", session.LastMessage);
            StringAssert.Contains("Ch.26", session.LastMessage);
            StringAssert.Contains("存檔已保留", session.LastMessage);
            Assert.IsFalse(content.GetChapter("v1.ch026")?.IsPlayable ?? true);
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            CollectionAssert.Contains(session.Save.Inventory, "item.moonStone");
            CollectionAssert.Contains(session.Save.Inventory, "item.eggShaped");
            Assert.AreEqual("視角：希拉達", session.Snapshot().ViewpointLabel);
        }

        [Test]
        public void LuluJoinsOnlyAfterRescue()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            PlaythroughSupport.FinishOpening(session);
            CollectionAssert.DoesNotContain(session.Save.Party, "char.lulunarde");
            session.Inspect("hotspot.ch002.cry");
            session.Perform("action.ch002.enterCave");
            session.Inspect("hotspot.ch002.girl");
            Assert.IsFalse(session.Save.Flags.TryGetValue("lulu.present", out var p) && p);
            session.Inspect("hotspot.ch002.pillar");
            session.Perform("action.ch002.askHow");
            session.Perform("action.ch002.smash");
            session.Perform("action.ch002.pry");
            session.Perform("action.ch002.dig");
            session.Inspect("hotspot.ch002.pendantHint");
            session.Inspect("hotspot.ch002.pendant");
            session.Perform("action.ch002.showPendant");
            session.Perform("action.ch002.openPillar");
            CollectionAssert.Contains(session.Save.Party, "char.lulunarde");
            StringAssert.Contains("露露", session.Snapshot().PartySummary);
        }
    }
}
