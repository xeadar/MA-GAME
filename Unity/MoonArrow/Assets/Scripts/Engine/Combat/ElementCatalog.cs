using System.Collections.Generic;

namespace MoonArrow.Engine.Combat
{
    /// <summary>
    /// 八屬性名稱來自《職業系統》ATTR-01、EL-01～EL-08。
    /// 塔主 2027-01-02 00:49：前期沒有屬性相剋。
    /// </summary>
    public enum CanonElement
    {
        Flame = 0,
        Cold = 1,
        Water = 2,
        Earth = 3,
        Wind = 4,
        Thunder = 5,
        Light = 6,
        Dark = 7
    }

    /// <summary>
    /// 無名旅者基本攻擊取得哪一種珠色：待塔主定。
    /// 原型用未定珠，不指定八屬性之一，也不把未定珠寫成正典。
    /// </summary>
    public enum OrbKind
    {
        Undetermined = 0
    }

    public static class ElementCatalog
    {
        public static readonly IReadOnlyList<string> CanonNames = new[]
        {
            "炎", "冷", "水", "土", "風", "雷", "光", "闇"
        };

        public const string UndeterminedOrbLabel = "珠";
        public const string AbilityCardLabel = "能力卡";
        public const string AbilityCard2Label = "重擊卡";
        public const string BasicAttackLabel = "基本攻擊";

        /// <summary>
        /// 待塔主定：基本攻擊珠色。此常數只標記未裁定，不是屬性名。
        /// </summary>
        public const string BasicAttackOrbColorRuling = "待塔主定";

        public static bool HasCounters => false;

        public static string CanonName(CanonElement element)
        {
            return CanonNames[(int)element];
        }
    }
}
