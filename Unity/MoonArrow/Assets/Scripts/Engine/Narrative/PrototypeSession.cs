using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Nodes;

namespace MoonArrow.Engine.Narrative
{
    public enum PrototypeScreen
    {
        Cg,
        NodeMap,
        Combat
    }

    /// <summary>
    /// 節點地圖可玩樣本的純邏輯狀態。畫面層只讀這裡。
    /// </summary>
    public sealed class PrototypeSession
    {
        public NodeTravelSession Travel { get; } = new NodeTravelSession();
        public CgSequence Cg { get; private set; }
        public SimpleCombatSession Combat { get; private set; }
        public PrototypeScreen Screen { get; private set; } = PrototypeScreen.Cg;
        public bool OpeningDone { get; private set; }
        public string LastCgId { get; private set; }

        public PrototypeSession()
        {
            BeginOpening();
        }

        public void BeginOpening()
        {
            Cg = CgSequence.Opening();
            Cg.Start();
            Screen = PrototypeScreen.Cg;
            Travel.CgPlaying = true;
            LastCgId = "cg.enter.world";
        }

        public void TapAdvance()
        {
            if (Screen != PrototypeScreen.Cg || Cg == null) return;
            var still = Cg.Advance();
            if (!still) FinishCg();
        }

        public void SkipCg()
        {
            if (Screen != PrototypeScreen.Cg || Cg == null) return;
            Cg.Skip();
            FinishCg();
        }

        public void ReplayLastCg()
        {
            if (string.IsNullOrEmpty(LastCgId)) return;
            if (LastCgId == "cg.enter.world" || LastCgId == "cg.ch01.void")
            {
                BeginOpening();
                return;
            }

            Cg = CgSequence.ForNodeArrival(Travel.CurrentNodeId);
            if (Cg.Beats.Count == 0) return;
            Cg.Start();
            Screen = PrototypeScreen.Cg;
            Travel.CgPlaying = true;
        }

        public NodeMoveResult TryTapNode(string targetId)
        {
            if (Screen != PrototypeScreen.NodeMap) return NodeMoveResult.BlockedDuringCg;
            var from = Travel.CurrentNodeId;
            var result = Travel.TryMove(targetId);
            if (result != NodeMoveResult.Moved) return result;

            TryStartArrivalCg(targetId);
            return result;
        }

        /// <summary>
        /// 塔主 2027-01-02 00:59：樣本只在骨原打一場，對手是同一個佔位敵人。沒有鏡壁戰鬥。
        /// </summary>
        public bool CanOfferFight()
        {
            if (Screen != PrototypeScreen.NodeMap) return false;
            return Travel.CurrentNodeId == RiftNodeIds.Bone && Travel.HasPlayed("cg.ch01.beast");
        }

        public void StartFight()
        {
            if (!CanOfferFight()) return;
            Combat = new SimpleCombatSession("fight.bone", PlayerFacingCopy.PlaceholderFoe);
            Screen = PrototypeScreen.Combat;
        }

        public void CombatBasicAttack()
        {
            Combat?.BasicAttack();
            if (Combat != null && Combat.Phase == CombatPhase.Victory) LeaveCombat();
        }

        public void CombatAbilityCard()
        {
            Combat?.PlayAbilityCard();
            if (Combat != null && Combat.Phase == CombatPhase.Victory) LeaveCombat();
        }

        public void CombatRetry()
        {
            Combat?.RetryAfterDefeat();
        }

        public void LeaveCombat()
        {
            Combat = null;
            Screen = PrototypeScreen.NodeMap;
        }

        public void ForceShowNodeMap()
        {
            if (Cg != null && Cg.IsPlaying) Cg.Skip();
            Travel.CgPlaying = false;
            Screen = PrototypeScreen.NodeMap;
            OpeningDone = true;
        }

        public void ForceShowCgFrame()
        {
            BeginOpening();
            Cg.Advance();
            if (Cg.CurrentBeat != null && Cg.CurrentBeat.Kind == CgKind.Novel && string.IsNullOrEmpty(Cg.CurrentParagraph()))
            {
                Cg.Advance();
            }
        }

        public void ForceShowCombat()
        {
            ForceShowNodeMap();
            Travel.MarkPlayed("cg.ch01.wake");
            Travel.TryMove(RiftNodeIds.Bone);
            Travel.MarkPlayed("cg.ch01.beast");
            StartFight();
        }

        public void ForceShowBreak()
        {
            ForceShowCombat();
            var steps = 0;
            while (Combat != null && Combat.Phase == CombatPhase.Fighting && steps < 40)
            {
                if (Combat.Orbs >= ProvisionalCombatTuning.AbilityCardCost) Combat.PlayAbilityCard();
                else Combat.BasicAttack();
                if (Combat.Phase == CombatPhase.Defeat) Combat.RetryAfterDefeat();
                steps++;
            }
        }

        private void TryStartArrivalCg(string nodeId)
        {
            var seq = CgSequence.ForNodeArrival(nodeId);
            if (seq.Beats.Count == 0) return;
            var id = seq.Beats[0].Id;
            if (Travel.HasPlayed(id)) return;
            StartCg(seq, id);
        }

        private void StartCg(CgSequence sequence, string id)
        {
            Cg = sequence;
            Cg.Start();
            LastCgId = id;
            Screen = PrototypeScreen.Cg;
            Travel.CgPlaying = true;
        }

        private void FinishCg()
        {
            if (Cg != null)
            {
                foreach (var beat in Cg.Beats) Travel.MarkPlayed(beat.Id);
            }

            Travel.CgPlaying = false;
            if (!OpeningDone)
            {
                OpeningDone = true;
                TryStartArrivalCg(RiftNodeIds.Spawn);
                if (Screen == PrototypeScreen.Cg) return;
            }

            Screen = PrototypeScreen.NodeMap;
        }
    }
}
