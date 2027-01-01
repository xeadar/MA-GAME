using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Nodes;

namespace MoonArrow.Engine.Narrative
{
    public enum PrototypeScreen
    {
        EntryClip,
        NodeMap,
        Cg,
        Dialogue,
        Combat
    }

    /// <summary>
    /// 節點地圖可玩樣本的純邏輯狀態。畫面層只讀這裡。
    /// 塔主 2027-01-02 01:34：節點依序播 CG、台詞佔位、戰鬥。戰鬥結束才能去下一節點。
    /// 塔主 2027-01-02 01:58：戰鬥打到敵人 HP 歸零，畫面層播完敗北演出再回地圖。
    /// </summary>
    public sealed class PrototypeSession
    {
        public NodeTravelSession Travel { get; } = new NodeTravelSession();
        public SimpleCombatSession Combat { get; private set; }
        public PrototypeScreen Screen { get; private set; } = PrototypeScreen.EntryClip;
        public bool OpeningDone { get; private set; }
        public NodeSequence CurrentSequence { get; private set; }
        public int StepIndex { get; private set; }
        public string LastCgId { get; private set; }

        public NodeStep CurrentStep
        {
            get
            {
                if (CurrentSequence == null) return null;
                if (StepIndex < 0 || StepIndex >= CurrentSequence.Steps.Count) return null;
                return CurrentSequence.Steps[StepIndex];
            }
        }

        public PrototypeSession()
        {
            BeginOpening();
        }

        public void BeginOpening()
        {
            Combat = null;
            CurrentSequence = null;
            StepIndex = 0;
            Screen = PrototypeScreen.EntryClip;
            Travel.CgPlaying = true;
            LastCgId = "cg.enter.world";
            OpeningDone = false;
        }

        public void TapAdvance()
        {
            if (Screen == PrototypeScreen.EntryClip)
            {
                FinishOpening();
                return;
            }

            if (Screen != PrototypeScreen.Cg && Screen != PrototypeScreen.Dialogue) return;
            AdvanceStep();
        }

        public void SkipCg()
        {
            if (Screen == PrototypeScreen.EntryClip)
            {
                FinishOpening();
                return;
            }

            if (CurrentSequence == null) return;
            if (Screen != PrototypeScreen.Cg && Screen != PrototypeScreen.Dialogue) return;

            while (CurrentStep != null && CurrentStep.Kind != NodeStepKind.Fight)
            {
                Travel.MarkPlayed(CurrentStep.Id);
                StepIndex++;
            }

            PresentCurrentStep();
        }

        public void ReplayLastCg()
        {
            if (!OpeningDone)
            {
                BeginOpening();
                return;
            }

            var sequence = NodeSequenceCatalog.ForNode(Travel.CurrentNodeId);
            if (sequence == null) return;
            StartSequence(sequence);
        }

        public NodeMoveResult TryTapNode(string targetId)
        {
            if (Screen != PrototypeScreen.NodeMap) return NodeMoveResult.BlockedDuringCg;
            if (!Travel.CanLeaveCurrentNode()) return NodeMoveResult.Locked;

            var result = Travel.TryMove(targetId);
            if (result != NodeMoveResult.Moved) return result;

            var sequence = NodeSequenceCatalog.ForNode(targetId);
            if (sequence != null && !Travel.HasCleared(targetId))
            {
                StartSequence(sequence);
            }

            return result;
        }

        public bool CanOfferFight()
        {
            return Screen == PrototypeScreen.Combat && Combat != null;
        }

        public void StartFight()
        {
            var step = CurrentStep;
            if (step == null || step.Kind != NodeStepKind.Fight) return;
            Combat = new SimpleCombatSession(step.FightId, PlayerFacingCopy.PlaceholderFoe);
            Screen = PrototypeScreen.Combat;
            Travel.CgPlaying = true;
        }

        public void CombatBasicAttack()
        {
            Combat?.BasicAttack();
        }

        public void CombatAbilityCard()
        {
            Combat?.PlayAbilityCard(0);
        }

        public void CombatAbilityCard(int cardIndex)
        {
            Combat?.PlayAbilityCard(cardIndex);
        }

        public void CombatTick(float deltaSeconds)
        {
            Combat?.Tick(deltaSeconds);
        }

        public void CombatRetry()
        {
            Combat?.RetryAfterDefeat();
        }

        public void LeaveCombat()
        {
            if (Combat == null || Combat.Phase != CombatPhase.Victory) return;
            if (Combat.EnemyHp > 0) return;
            CompleteFightAndOpenMap();
        }

        public void ForceShowNodeMap()
        {
            OpeningDone = true;
            Travel.CgPlaying = false;
            Combat = null;
            CurrentSequence = null;
            Screen = PrototypeScreen.NodeMap;
        }

        public void ForceShowNodeStep(string nodeId, int stepIndex)
        {
            OpeningDone = true;
            Travel.ForceCurrent(nodeId);
            var sequence = NodeSequenceCatalog.ForNode(nodeId);
            CurrentSequence = sequence;
            StepIndex = stepIndex;
            Combat = null;
            PresentCurrentStep();
        }

        public void ForceShowCombat()
        {
            ForceShowNodeStep(RiftNodeIds.Bone, NodeSequenceCatalog.Bone.Steps.Count - 1);
        }

        public void ForceShowBreak()
        {
            ForceShowCombat();
            var steps = 0;
            while (Combat != null && Combat.Phase == CombatPhase.Fighting && steps < 40)
            {
                if (Combat.Orbs >= SimpleCombatSession.CardCost(0)) Combat.PlayAbilityCard(0);
                else Combat.BasicAttack();
                if (Combat.Phase == CombatPhase.Defeat) Combat.RetryAfterDefeat();
                steps++;
            }
        }

        public void ForceShowNodeTwo()
        {
            OpeningDone = true;
            Travel.MarkCleared(RiftNodeIds.Bone);
            Travel.ForceCurrent(RiftNodeIds.Mirror);
            StartSequence(NodeSequenceCatalog.Mirror);
        }

        private void FinishOpening()
        {
            OpeningDone = true;
            Travel.ForceCurrent(RiftNodeIds.Bone);
            StartSequence(NodeSequenceCatalog.Bone);
        }

        private void StartSequence(NodeSequence sequence)
        {
            CurrentSequence = sequence;
            StepIndex = 0;
            Combat = null;
            PresentCurrentStep();
        }

        private void AdvanceStep()
        {
            if (CurrentStep != null) Travel.MarkPlayed(CurrentStep.Id);
            StepIndex++;
            PresentCurrentStep();
        }

        private void PresentCurrentStep()
        {
            var step = CurrentStep;
            if (step == null)
            {
                Combat = null;
                Travel.CgPlaying = false;
                Screen = PrototypeScreen.NodeMap;
                return;
            }

            if (step.Kind == NodeStepKind.Cg)
            {
                LastCgId = step.CgId;
                Screen = PrototypeScreen.Cg;
                Travel.CgPlaying = true;
                return;
            }

            if (step.Kind == NodeStepKind.Dialogue)
            {
                Screen = PrototypeScreen.Dialogue;
                Travel.CgPlaying = true;
                return;
            }

            StartFight();
        }

        private void CompleteFightAndOpenMap()
        {
            if (CurrentStep != null) Travel.MarkPlayed(CurrentStep.Id);
            Travel.MarkCleared(Travel.CurrentNodeId);
            Combat = null;
            CurrentSequence = null;
            StepIndex = 0;
            Travel.CgPlaying = false;
            Screen = PrototypeScreen.NodeMap;
        }
    }
}
