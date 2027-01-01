using System;

namespace MoonArrow.Engine.Combat
{
    public enum CombatPhase
    {
        Fighting,
        Break,
        Victory,
        Defeat
    }

    public enum CombatActionResult
    {
        Applied,
        NotEnoughOrbs,
        FightOver
    }

    /// <summary>
    /// 前期簡單戰鬥：基本攻擊取珠，能力卡耗珠，打破防護條進入 Break。
    /// 數值見 ProvisionalCombatTuning，皆為暫定（吹吹）。
    /// </summary>
    public sealed class SimpleCombatSession
    {
        public string EncounterId { get; }
        public string FoeLabel { get; }
        public int PlayerHp { get; private set; }
        public int EnemyHp { get; private set; }
        public int Guard { get; private set; }
        public int Orbs { get; private set; }
        public CombatPhase Phase { get; private set; }
        public int BreakActionsLeft { get; private set; }
        public OrbKind OrbKind { get; } = OrbKind.Undetermined;

        public SimpleCombatSession(string encounterId, string foeLabel)
        {
            EncounterId = encounterId ?? string.Empty;
            FoeLabel = foeLabel ?? string.Empty;
            ResetFight();
        }

        public void ResetFight()
        {
            PlayerHp = ProvisionalCombatTuning.PlayerHp;
            EnemyHp = ProvisionalCombatTuning.EnemyHp;
            Guard = ProvisionalCombatTuning.GuardMax;
            Orbs = 0;
            Phase = CombatPhase.Fighting;
            BreakActionsLeft = 0;
        }

        public CombatActionResult BasicAttack()
        {
            if (Phase == CombatPhase.Victory || Phase == CombatPhase.Defeat)
            {
                return CombatActionResult.FightOver;
            }

            if (Phase != CombatPhase.Break || ProvisionalCombatTuning.GainOrbsDuringBreak)
            {
                Orbs = Math.Min(ProvisionalCombatTuning.OrbCap, Orbs + ProvisionalCombatTuning.OrbsPerBasicAttack);
            }

            AfterPlayerAction();
            return CombatActionResult.Applied;
        }

        public CombatActionResult PlayAbilityCard()
        {
            if (Phase == CombatPhase.Victory || Phase == CombatPhase.Defeat)
            {
                return CombatActionResult.FightOver;
            }

            if (Orbs < ProvisionalCombatTuning.AbilityCardCost)
            {
                return CombatActionResult.NotEnoughOrbs;
            }

            Orbs -= ProvisionalCombatTuning.AbilityCardCost;
            var guardHit = Phase == CombatPhase.Break
                ? ProvisionalCombatTuning.GuardDamageFromCardDuringBreak
                : ProvisionalCombatTuning.GuardDamageFromCard;
            var hpHit = Phase == CombatPhase.Break
                ? ProvisionalCombatTuning.DamageFromCardDuringBreak
                : ProvisionalCombatTuning.DamageFromCard;

            Guard = Math.Max(0, Guard - guardHit);
            EnemyHp = Math.Max(0, EnemyHp - hpHit);

            if (Guard == 0 && Phase == CombatPhase.Fighting)
            {
                Phase = CombatPhase.Break;
                BreakActionsLeft = ProvisionalCombatTuning.BreakActions;
            }

            if (EnemyHp <= 0)
            {
                Phase = CombatPhase.Victory;
                return CombatActionResult.Applied;
            }

            AfterPlayerAction();
            return CombatActionResult.Applied;
        }

        public void RetryAfterDefeat()
        {
            if (!ProvisionalCombatTuning.DefeatRetriesFight) return;
            ResetFight();
        }

        private void AfterPlayerAction()
        {
            if (Phase == CombatPhase.Break)
            {
                BreakActionsLeft = Math.Max(0, BreakActionsLeft - 1);
                if (BreakActionsLeft == 0 && EnemyHp > 0)
                {
                    Phase = CombatPhase.Fighting;
                    Guard = ProvisionalCombatTuning.GuardMax;
                }
            }

            if (Phase == CombatPhase.Victory || Phase == CombatPhase.Defeat) return;

            PlayerHp = Math.Max(0, PlayerHp - ProvisionalCombatTuning.EnemyHitDamage);
            if (PlayerHp <= 0)
            {
                Phase = CombatPhase.Defeat;
            }
        }
    }
}
