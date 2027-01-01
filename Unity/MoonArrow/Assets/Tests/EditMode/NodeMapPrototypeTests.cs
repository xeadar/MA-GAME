using System.Linq;
using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Narrative;
using MoonArrow.Engine.Nodes;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class NodeMapPrototypeTests
    {
        [Test]
        public void SampleMapOnlyWalksSpawnAndBone()
        {
            var travel = new NodeTravelSession();
            Assert.AreEqual(RiftNodeIds.Spawn, travel.CurrentNodeId);
            Assert.AreEqual(NodeMoveResult.NotAdjacent, travel.TryMove(RiftNodeIds.Mirror));
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Bone));
            Assert.AreEqual(NodeMoveResult.Locked, travel.TryMove(RiftNodeIds.Cliff));
            Assert.AreEqual(NodeMoveResult.NotAdjacent, travel.TryMove(RiftNodeIds.Mirror));
            Assert.AreEqual(RiftNodeIds.Bone, travel.CurrentNodeId);
            Assert.IsTrue(NodeTravelSession.IsSampleNode(RiftNodeIds.Spawn));
            Assert.IsTrue(NodeTravelSession.IsSampleNode(RiftNodeIds.Bone));
            Assert.IsFalse(NodeTravelSession.IsSampleNode(RiftNodeIds.Cliff));
        }

        [Test]
        public void VisitedNodesStayOpenAndEdgeStops()
        {
            var travel = new NodeTravelSession();
            travel.TryMove(RiftNodeIds.Bone);
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Spawn));
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Bone));
            Assert.AreEqual(NodeMoveResult.EdgeStopped, travel.TryMove(RiftNodeIds.EdgeLower));
            Assert.AreEqual(RiftNodeIds.Bone, travel.CurrentNodeId);
        }

        [Test]
        public void GraphOmitsSite7AndKeepsCrystalCaveClosedInChapter01()
        {
            var graph = new RiftNodeGraph();
            Assert.IsFalse(graph.HasSite7);
            var travel = new NodeTravelSession(graph);
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cave));
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cliff));
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Mirror));
            travel.ChapterIndex = 2;
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cave));
        }

        [Test]
        public void OpeningPlaysEntryClipThenVoidTextAndCanSkipReplay()
        {
            var cg = CgSequence.Opening();
            cg.Start();
            Assert.AreEqual("cg.enter.world", cg.CurrentBeat.Id);
            Assert.AreEqual(CgKind.EntryClip, cg.CurrentBeat.Kind);
            cg.Advance();
            Assert.AreEqual("cg.ch01.void", cg.CurrentBeat.Id);
            Assert.AreEqual("躁動。", cg.CurrentParagraph());
            cg.Skip();
            Assert.IsFalse(cg.IsPlaying);
            cg.Replay();
            Assert.IsTrue(cg.IsPlaying);
            Assert.AreEqual(CgKind.EntryClip, cg.CurrentBeat.Kind);
            Assert.IsFalse(cg.ContainsCrystalRescue);
        }

        [Test]
        public void NovelTextAdvancesParagraphByParagraph()
        {
            var cg = new CgSequence(new[]
            {
                new CgBeat("cg.ch01.void", CgKind.Novel, Ch01NovelScript.Void)
            });
            cg.Start();
            Assert.AreEqual(Ch01NovelScript.Void[0], cg.CurrentParagraph());
            cg.Advance();
            Assert.AreEqual(Ch01NovelScript.Void[1], cg.CurrentParagraph());
        }

        [Test]
        public void BasicAttackGainsOrbsCardSpendsThemAndBreaksGuard()
        {
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            Assert.AreEqual(0, fight.Orbs);
            fight.BasicAttack();
            Assert.AreEqual(ProvisionalCombatTuning.OrbsPerBasicAttack, fight.Orbs);
            Assert.AreEqual(CombatActionResult.NotEnoughOrbs, fight.PlayAbilityCard());

            while (fight.Orbs < ProvisionalCombatTuning.AbilityCardCost && fight.Phase != CombatPhase.Defeat)
            {
                fight.BasicAttack();
            }

            if (fight.Phase == CombatPhase.Defeat) fight.RetryAfterDefeat();
            while (fight.Orbs < ProvisionalCombatTuning.AbilityCardCost) fight.BasicAttack();

            var before = fight.Orbs;
            Assert.AreEqual(CombatActionResult.Applied, fight.PlayAbilityCard());
            Assert.AreEqual(before - ProvisionalCombatTuning.AbilityCardCost, fight.Orbs);
            Assert.Less(fight.Guard, ProvisionalCombatTuning.GuardMax);
        }

        [Test]
        public void GuardBreakEntersBreakPhase()
        {
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            var guard = 0;
            while (fight.Phase == CombatPhase.Fighting && guard < 40)
            {
                if (fight.Orbs >= ProvisionalCombatTuning.AbilityCardCost) fight.PlayAbilityCard();
                else fight.BasicAttack();
                if (fight.Phase == CombatPhase.Defeat) fight.RetryAfterDefeat();
                guard++;
            }

            Assert.AreEqual(CombatPhase.Break, fight.Phase);
            Assert.AreEqual(0, fight.Guard);
            Assert.Greater(fight.PlayerHp, 0);
        }

        [Test]
        public void DefeatRetriesWithoutNewEnding()
        {
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            var steps = 0;
            while (fight.Phase != CombatPhase.Defeat && steps < 40)
            {
                fight.BasicAttack();
                steps++;
            }

            Assert.AreEqual(CombatPhase.Defeat, fight.Phase);
            fight.RetryAfterDefeat();
            Assert.AreEqual(CombatPhase.Fighting, fight.Phase);
            Assert.AreEqual(ProvisionalCombatTuning.PlayerHp, fight.PlayerHp);
        }

        [Test]
        public void EightElementsHaveNoCountersAndTravelerOrbColorIsUndetermined()
        {
            Assert.IsFalse(ElementCatalog.HasCounters);
            Assert.AreEqual(8, ElementCatalog.CanonNames.Count);
            Assert.AreEqual("待塔主定", ElementCatalog.BasicAttackOrbColorRuling);
            Assert.AreEqual(OrbKind.Undetermined, new SimpleCombatSession("x", "y").OrbKind);
            Assert.AreEqual("珠", ElementCatalog.UndeterminedOrbLabel);
        }

        [Test]
        public void SampleOffersOnlyBoneFightWithOnePlaceholderEnemy()
        {
            var session = new PrototypeSession();
            session.ForceShowNodeMap();
            session.Travel.MarkPlayed("cg.ch01.wake");
            Assert.IsFalse(session.CanOfferFight());

            session.Travel.TryMove(RiftNodeIds.Bone);
            session.Travel.MarkPlayed("cg.ch01.beast");
            Assert.IsTrue(session.CanOfferFight());
            session.StartFight();
            Assert.AreEqual("fight.bone", session.Combat.EncounterId);
            Assert.AreEqual(PlayerFacingCopy.PlaceholderFoe, session.Combat.FoeLabel);
            Assert.AreEqual("敵人", session.Combat.FoeLabel);
            session.LeaveCombat();

            Assert.AreEqual(NodeMoveResult.Locked, session.Travel.TryMove(RiftNodeIds.Cliff));
            session.Travel.MarkPlayed("cg.ch01.cry");
            Assert.IsTrue(session.CanOfferFight());
            Assert.AreEqual(RiftNodeIds.Bone, session.Travel.CurrentNodeId);
        }

        [Test]
        public void PlayerFacingPrototypeStringsAvoidForbiddenWordsAndUseTravelerTitle()
        {
            Assert.AreEqual("無名旅者", PlayerFacingCopy.PlayerTitle);
            foreach (var text in PlayerFacingCopy.AllPrototypePlayerStrings())
            {
                Assert.IsFalse(PlayerFacingCopy.ContainsForbidden(text), text);
                StringAssert.DoesNotContain("Astra", text);
                StringAssert.DoesNotContain("觀測者", text);
            }
        }

        [Test]
        public void PrototypeSessionReachesMapCombatAndBreak()
        {
            var session = new PrototypeSession();
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
            session.ForceShowCgFrame();
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
            Assert.AreEqual("躁動。", session.Cg.CurrentParagraph());
            session.ForceShowNodeMap();
            Assert.AreEqual(PrototypeScreen.NodeMap, session.Screen);
            session.ForceShowCombat();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            session.ForceShowBreak();
            Assert.AreEqual(CombatPhase.Break, session.Combat.Phase);
        }

        [Test]
        public void CrystalRescueStaysOutOfChapter01Script()
        {
            var joined = string.Join("\n", Ch01NovelScript.AllPlayerLines());
            StringAssert.DoesNotContain("晶柱", joined);
            StringAssert.DoesNotContain("月之石", joined);
            Assert.IsFalse(CgSequence.ForNodeArrival(RiftNodeIds.Cave).Beats.Any());
        }
    }
}
