namespace MoonArrow.Engine.Combat
{
    /// <summary>
    /// 暫定（吹吹）：戰鬥數值、Break 細則、戰敗重來。不是正典，畫面上不寫成設定。
    /// </summary>
    public static class ProvisionalCombatTuning
    {
        public const int OrbsPerBasicAttack = 1;
        public const int OrbCap = 6;
        public const int AbilityCardCost = 3;
        public const int GuardMax = 6;
        public const int GuardDamageFromCard = 3;
        public const int GuardDamageFromCardDuringBreak = 6;
        public const int EnemyHp = 8;
        public const int DamageFromCard = 2;
        public const int DamageFromCardDuringBreak = 4;
        public const int PlayerHp = 12;
        public const int EnemyHitDamage = 1;
        public const int BreakActions = 2;
        public const bool GainOrbsDuringBreak = true;
        public const bool DefeatRetriesFight = true;
    }
}
