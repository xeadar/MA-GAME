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
    /// 前期簡單戰鬥：點畫面基本攻擊取珠並造成傷害，兩張能力卡耗珠打防護。
    /// 敵人即時循環：蓄力、出手、旅者受傷。防護歸零進入 Break。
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
        public int LastDamageDealt { get; private set; }
        public int LastOrbsGained { get; private set; }
        public int LastCardIndex { get; private set; } = -1;
        public int ActionSerial { get; private set; }
        public int EnemyStrikeSerial { get; private set; }
        public float EnemyClock { get; private set; }
        public bool EnemyWindingUp =>
            Phase == CombatPhase.Fighting
            && EnemyClock >= ProvisionalCombatTuning.EnemyAttackInterval - ProvisionalCombatTuning.EnemyWindupSeconds;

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
            LastDamageDealt = 0;
            LastOrbsGained = 0;
            LastCardIndex = -1;
            ActionSerial = 0;
            EnemyStrikeSerial = 0;
            EnemyClock = 0f;
        }

        public CombatActionResult BasicAttack()
        {
            if (Phase == CombatPhase.Victory || Phase == CombatPhase.Defeat)
            {
                return CombatActionResult.FightOver;
            }

            LastCardIndex = -1;
            LastOrbsGained = 0;
            if (Phase != CombatPhase.Break || ProvisionalCombatTuning.GainOrbsDuringBreak)
            {
                var before = Orbs;
                Orbs = Math.Min(ProvisionalCombatTuning.OrbCap, Orbs + ProvisionalCombatTuning.OrbsPerBasicAttack);
                LastOrbsGained = Orbs - before;
            }

            var damage = Phase == CombatPhase.Break
                ? ProvisionalCombatTuning.BasicAttackDamageDuringBreak
                : ProvisionalCombatTuning.BasicAttackDamage;
            ApplyEnemyDamage(damage);
            ActionSerial++;
            return CombatActionResult.Applied;
        }

        public CombatActionResult PlayAbilityCard()
        {
            return PlayAbilityCard(0);
        }

        public CombatActionResult PlayAbilityCard(int cardIndex)
        {
            if (Phase == CombatPhase.Victory || Phase == CombatPhase.Defeat)
            {
                return CombatActionResult.FightOver;
            }

            var cost = cardIndex == 1
                ? ProvisionalCombatTuning.AbilityCard2Cost
                : ProvisionalCombatTuning.AbilityCardCost;
            if (Orbs < cost)
            {
                return CombatActionResult.NotEnoughOrbs;
            }

            Orbs -= cost;
            LastCardIndex = cardIndex;
            LastOrbsGained = 0;
            var guardHit = cardIndex == 1
                ? ProvisionalCombatTuning.GuardDamageFromCard2
                : ProvisionalCombatTuning.GuardDamageFromCard;
            var hpHit = cardIndex == 1
                ? ProvisionalCombatTuning.DamageFromCard2
                : ProvisionalCombatTuning.DamageFromCard;
            if (Phase == CombatPhase.Break)
            {
                guardHit = ProvisionalCombatTuning.GuardDamageFromCardDuringBreak;
                hpHit = cardIndex == 1
                    ? ProvisionalCombatTuning.DamageFromCard2DuringBreak
                    : ProvisionalCombatTuning.DamageFromCardDuringBreak;
            }

            Guard = Math.Max(0, Guard - guardHit);
            ApplyEnemyDamage(hpHit);

            if (Guard == 0 && Phase == CombatPhase.Fighting)
            {
                Phase = CombatPhase.Break;
                BreakActionsLeft = ProvisionalCombatTuning.BreakActions;
                EnemyClock = 0f;
            }

            ActionSerial++;
            return CombatActionResult.Applied;
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f) return;
            if (Phase != CombatPhase.Fighting) return;
            EnemyClock += deltaSeconds;
            if (EnemyClock < ProvisionalCombatTuning.EnemyAttackInterval) return;
            EnemyClock = 0f;
            EnemyStrike();
        }

        public void EnemyStrike()
        {
            if (Phase != CombatPhase.Fighting) return;
            PlayerHp = Math.Max(0, PlayerHp - ProvisionalCombatTuning.EnemyHitDamage);
            EnemyStrikeSerial++;
            if (PlayerHp <= 0)
            {
                Phase = CombatPhase.Defeat;
            }
        }

        public void RetryAfterDefeat()
        {
            if (!ProvisionalCombatTuning.DefeatRetriesFight) return;
            ResetFight();
        }

        public static int CardCost(int cardIndex)
        {
            return cardIndex == 1
                ? ProvisionalCombatTuning.AbilityCard2Cost
                : ProvisionalCombatTuning.AbilityCardCost;
        }

        private void ApplyEnemyDamage(int damage)
        {
            LastDamageDealt = Math.Max(0, damage);
            EnemyHp = Math.Max(0, EnemyHp - LastDamageDealt);
            if (EnemyHp <= 0)
            {
                Phase = CombatPhase.Victory;
            }
        }
    }
}
