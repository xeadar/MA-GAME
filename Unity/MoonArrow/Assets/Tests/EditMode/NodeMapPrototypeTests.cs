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
        public void SampleMapOnlyWalksBoneAndMirrorAfterFight()
        {
            var travel = new NodeTravelSession();
            Assert.AreEqual(RiftNodeIds.Bone, travel.CurrentNodeId);
            Assert.AreEqual(NodeMoveResult.Locked, travel.TryMove(RiftNodeIds.Mirror));
            travel.MarkCleared(RiftNodeIds.Bone);
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Mirror));
            Assert.AreEqual(RiftNodeIds.Mirror, travel.CurrentNodeId);
            Assert.IsTrue(NodeTravelSession.IsSampleNode(RiftNodeIds.Bone));
            Assert.IsTrue(NodeTravelSession.IsSampleNode(RiftNodeIds.Mirror));
            Assert.IsFalse(NodeTravelSession.IsSampleNode(RiftNodeIds.Spawn));
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cliff));
        }

        [Test]
        public void VisitedNodesStayOpenAfterClear()
        {
            var travel = new NodeTravelSession();
            travel.MarkCleared(RiftNodeIds.Bone);
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Mirror));
            travel.MarkCleared(RiftNodeIds.Mirror);
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Bone));
            Assert.AreEqual(NodeMoveResult.Moved, travel.TryMove(RiftNodeIds.Mirror));
        }

        [Test]
        public void GraphOmitsSite7AndKeepsCrystalCaveClosedInChapter01()
        {
            var graph = new RiftNodeGraph();
            Assert.IsFalse(graph.HasSite7);
            var travel = new NodeTravelSession(graph);
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cave));
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cliff));
            travel.ChapterIndex = 2;
            Assert.IsFalse(travel.IsOpen(RiftNodeIds.Cave));
        }

        [Test]
        public void OpeningPlaysEntryClipThenNodeOneSequence()
        {
            var session = new PrototypeSession();
            Assert.AreEqual(PrototypeScreen.EntryClip, session.Screen);
            session.TapAdvance();
            Assert.AreEqual(RiftNodeIds.Bone, session.Travel.CurrentNodeId);
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
            Assert.AreEqual("CG1", session.CurrentStep.CgLabel);
            Assert.AreEqual("cg1", session.CurrentStep.CgId);
            session.TapAdvance();
            Assert.AreEqual(PrototypeScreen.Dialogue, session.Screen);
            session.TapAdvance();
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
            Assert.AreEqual("CG2醒來", session.CurrentStep.CgLabel);
            session.SkipCg();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            session.ReplayLastCg();
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
            Assert.AreEqual("CG1", session.CurrentStep.CgLabel);
        }

        [Test]
        public void NodeOneFollowsCgDialogueFightOrder()
        {
            var steps = NodeSequenceCatalog.Bone.Steps;
            CollectionAssert.AreEqual(
                new[]
                {
                    NodeStepKind.Cg,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Cg,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Cg,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Fight
                },
                steps.Select(s => s.Kind).ToArray());
            Assert.AreEqual("CG1", steps[0].CgLabel);
            Assert.AreEqual("CG2醒來", steps[2].CgLabel);
            Assert.AreEqual("CG3", steps[4].CgLabel);
            Assert.AreEqual("白髮少年漂在虛無中，黃帶轉成紅能量", steps[0].ShotName);
            Assert.AreEqual("雨中泥地醒來，四周是巨大肋骨", steps[2].ShotName);
            Assert.AreEqual("奔跑、爬進肋骨下躲藏，烏鴉飛過", steps[4].ShotName);
            foreach (var step in steps.Where(s => s.Kind == NodeStepKind.Dialogue))
            {
                Assert.AreEqual("台詞佔位", step.DialogueText);
            }
        }

        [Test]
        public void NodeTwoFollowsCgDialogueFightOrderAndMarksProvisional()
        {
            var steps = NodeSequenceCatalog.Mirror.Steps;
            CollectionAssert.AreEqual(
                new[]
                {
                    NodeStepKind.Cg,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Cg,
                    NodeStepKind.Dialogue,
                    NodeStepKind.Fight
                },
                steps.Select(s => s.Kind).ToArray());
            Assert.AreEqual("紅衣貓耳少女凍在冰中，藍色墜飾碎冰", steps[0].ShotName);
            Assert.AreEqual("銀色裝置在表面做出液態波紋與紅色裂紋", steps[2].ShotName);
            Assert.AreEqual("暫定（吹吹）", steps[0].ProvisionalNote);
            Assert.AreEqual("暫定（吹吹）", steps[2].ProvisionalNote);
            Assert.AreEqual("台詞佔位", steps[1].DialogueText);
            Assert.AreEqual("台詞佔位", steps[3].DialogueText);
        }

        [Test]
        public void CannotMoveToNodeTwoUntilBoneFightEnds()
        {
            var session = new PrototypeSession();
            session.TapAdvance();
            session.SkipCg();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            Assert.AreEqual(NodeMoveResult.BlockedDuringCg, session.TryTapNode(RiftNodeIds.Mirror));
            FinishFight(session);
            Assert.AreEqual(PrototypeScreen.NodeMap, session.Screen);
            Assert.IsTrue(session.Travel.HasCleared(RiftNodeIds.Bone));
            Assert.AreEqual(NodeMoveResult.Moved, session.TryTapNode(RiftNodeIds.Mirror));
            Assert.AreEqual(RiftNodeIds.Mirror, session.Travel.CurrentNodeId);
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
        }

        [Test]
        public void BothFightsUseTheSamePlaceholderEnemy()
        {
            var session = new PrototypeSession();
            session.ForceShowCombat();
            Assert.AreEqual("fight.bone", session.Combat.EncounterId);
            Assert.AreEqual("敵人", session.Combat.FoeLabel);
            FinishFight(session);
            session.TryTapNode(RiftNodeIds.Mirror);
            session.SkipCg();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            Assert.AreEqual("fight.mirror", session.Combat.EncounterId);
            Assert.AreEqual("敵人", session.Combat.FoeLabel);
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
            Assert.Less(fight.EnemyHp, ProvisionalCombatTuning.EnemyHp);
        }

        [Test]
        public void SecondAbilityCardNeedsItsOwnOrbCost()
        {
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            Assert.AreEqual(CombatActionResult.NotEnoughOrbs, fight.PlayAbilityCard(1));
            while (fight.Orbs < ProvisionalCombatTuning.AbilityCard2Cost && fight.Phase == CombatPhase.Fighting)
            {
                fight.BasicAttack();
            }

            var before = fight.Orbs;
            Assert.AreEqual(CombatActionResult.Applied, fight.PlayAbilityCard(1));
            Assert.AreEqual(before - ProvisionalCombatTuning.AbilityCard2Cost, fight.Orbs);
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
        public void HealthBarFillTracksPlayerHp()
        {
            Assert.AreEqual(1f, CombatHudSync.HealthFill(ProvisionalCombatTuning.PlayerHp, ProvisionalCombatTuning.PlayerHp));
            Assert.AreEqual(0.5f, CombatHudSync.HealthFill(10, 20));
            Assert.AreEqual(0f, CombatHudSync.HealthFill(0, 20));
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            var start = CombatHudSync.HealthFill(fight.PlayerHp, ProvisionalCombatTuning.PlayerHp);
            fight.EnemyStrike();
            var after = CombatHudSync.HealthFill(fight.PlayerHp, ProvisionalCombatTuning.PlayerHp);
            Assert.Less(fight.PlayerHp, ProvisionalCombatTuning.PlayerHp);
            Assert.Less(after, start);
            Assert.AreEqual((float)fight.PlayerHp / ProvisionalCombatTuning.PlayerHp, after);
        }

        [Test]
        public void BreakStopsEnemyStrikesAndRaisesDamage()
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
            var hp = fight.PlayerHp;
            fight.EnemyStrike();
            fight.Tick(ProvisionalCombatTuning.EnemyAttackInterval + 0.1f);
            Assert.AreEqual(hp, fight.PlayerHp);
            var enemy = fight.EnemyHp;
            fight.BasicAttack();
            Assert.AreEqual(enemy - ProvisionalCombatTuning.BasicAttackDamageDuringBreak, fight.EnemyHp);
            Assert.Greater(ProvisionalCombatTuning.BasicAttackDamageDuringBreak, ProvisionalCombatTuning.BasicAttackDamage);
        }

        [Test]
        public void VictoryRequiresEnemyHpZeroBeforeLeavingCombat()
        {
            var session = new PrototypeSession();
            session.ForceShowCombat();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            var guard = 0;
            while (session.Combat != null && session.Combat.Phase != CombatPhase.Victory && guard < 80)
            {
                if (session.Combat.Phase == CombatPhase.Defeat) session.CombatRetry();
                else if (session.Combat.Orbs >= ProvisionalCombatTuning.AbilityCardCost) session.CombatAbilityCard();
                else session.CombatBasicAttack();
                guard++;
            }

            Assert.AreEqual(CombatPhase.Victory, session.Combat.Phase);
            Assert.AreEqual(0, session.Combat.EnemyHp);
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            session.LeaveCombat();
            Assert.AreEqual(PrototypeScreen.NodeMap, session.Screen);
            Assert.IsTrue(session.Travel.HasCleared(RiftNodeIds.Bone));
        }

        [Test]
        public void DefeatRetriesWithoutNewEnding()
        {
            var fight = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            var steps = 0;
            while (fight.Phase != CombatPhase.Defeat && steps < 40)
            {
                fight.EnemyStrike();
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
        public void PrototypeSessionReachesEachNodeOneStepCombatAndNodeTwo()
        {
            var session = new PrototypeSession();
            Assert.AreEqual(PrototypeScreen.EntryClip, session.Screen);
            session.ForceShowNodeStep(RiftNodeIds.Bone, 0);
            Assert.AreEqual("CG1", session.CurrentStep.CgLabel);
            session.ForceShowNodeStep(RiftNodeIds.Bone, 1);
            Assert.AreEqual("台詞佔位", session.CurrentStep.DialogueText);
            session.ForceShowCombat();
            Assert.AreEqual(PrototypeScreen.Combat, session.Screen);
            session.ForceShowBreak();
            Assert.AreEqual(CombatPhase.Break, session.Combat.Phase);
            session.ForceShowNodeTwo();
            Assert.AreEqual(RiftNodeIds.Mirror, session.Travel.CurrentNodeId);
            Assert.AreEqual(PrototypeScreen.Cg, session.Screen);
        }

        [Test]
        public void CrystalRescueStaysOutOfChapter01Script()
        {
            var joined = string.Join("\n", Ch01NovelScript.AllPlayerLines());
            StringAssert.DoesNotContain("晶柱", joined);
            StringAssert.DoesNotContain("月之石", joined);
            Assert.IsFalse(CgSequence.ForNodeArrival(RiftNodeIds.Cave).Beats.Any());
        }

        private static void FinishFight(PrototypeSession session)
        {
            var guard = 0;
            while (session.Combat != null && session.Combat.Phase != CombatPhase.Victory && guard < 80)
            {
                if (session.Combat.Phase == CombatPhase.Defeat) session.CombatRetry();
                else if (session.Combat.Orbs >= ProvisionalCombatTuning.AbilityCardCost) session.CombatAbilityCard();
                else session.CombatBasicAttack();
                guard++;
            }

            Assert.IsNotNull(session.Combat);
            Assert.AreEqual(CombatPhase.Victory, session.Combat.Phase);
            Assert.AreEqual(0, session.Combat.EnemyHp);
            session.LeaveCombat();
            Assert.IsTrue(session.Travel.HasCleared(session.Travel.CurrentNodeId) || session.Screen == PrototypeScreen.NodeMap);
            Assert.AreEqual(PrototypeScreen.NodeMap, session.Screen);
        }
    }
}
