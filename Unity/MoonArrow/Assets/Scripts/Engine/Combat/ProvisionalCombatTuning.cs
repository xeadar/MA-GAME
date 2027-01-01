namespace MoonArrow.Engine.Combat
{
    /// <summary>
    /// 暫定（吹吹）：戰鬥數值、Break 細則、戰敗重來。不是正典，畫面上不寫成設定。
    /// </summary>
    public static class ProvisionalCombatTuning
    {
        public const int OrbsPerBasicAttack = 1;
        public const int OrbCap = 8;
        public const int AbilityCardCost = 3;
        public const int AbilityCard2Cost = 4;
        public const int GuardMax = 6;
        public const int GuardDamageFromCard = 3;
        public const int GuardDamageFromCard2 = 3;
        public const int GuardDamageFromCardDuringBreak = 6;
        public const int EnemyHp = 28;
        public const int BasicAttackDamage = 1;
        public const int BasicAttackDamageDuringBreak = 3;
        public const int DamageFromCard = 3;
        public const int DamageFromCardDuringBreak = 9;
        public const int DamageFromCard2 = 5;
        public const int DamageFromCard2DuringBreak = 15;
        public const int PlayerHp = 36;
        public const int EnemyHitDamage = 2;
        public const float EnemyAttackInterval = 2.4f;
        public const float EnemyWindupSeconds = 0.55f;
        public const int BreakActions = 99;
        public const bool GainOrbsDuringBreak = true;
        public const bool DefeatRetriesFight = true;
        public const bool BreakStopsEnemyAttacks = true;
        public const bool BreakLastsUntilFightEnds = true;
    }
}
