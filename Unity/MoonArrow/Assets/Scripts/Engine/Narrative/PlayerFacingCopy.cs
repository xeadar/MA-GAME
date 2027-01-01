using System.Collections.Generic;
using System.Linq;

namespace MoonArrow.Engine.Narrative
{
    public static class PlayerFacingCopy
    {
        public const string PlayerTitle = "無名旅者";
        public const string PlaceholderClipLabel = "PV 片段";
        public const string SkipLabel = "跳過";
        public const string ReplayLabel = "重看";
        public const string TapHint = "點一下繼續";
        /// <summary>
        /// 塔主 2027-01-02 00:59：樣本只有骨原一場，對手是同一個佔位敵人。
        /// </summary>
        public const string PlaceholderFoe = "敵人";
        public const string BreakLabel = "Break";
        public const string RetryLabel = "再試一次";

        public static readonly string[] ForbiddenWords =
        {
            "天音", "天引", "龍蛋", "1998", "已死", "傑西卡即", "祀月曆",
            "輪迴裂隙", "結界", "第八石柱", "Astra", "觀測者", "希拉達",
            "露露納德", "阿斯特拉", "鳳凰"
        };

        public static bool ContainsForbidden(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            return ForbiddenWords.Any(word => text.Contains(word));
        }

        public static IEnumerable<string> AllPrototypePlayerStrings()
        {
            yield return PlayerTitle;
            yield return PlaceholderClipLabel;
            yield return SkipLabel;
            yield return ReplayLabel;
            yield return TapHint;
            yield return PlaceholderFoe;
            yield return BreakLabel;
            yield return RetryLabel;
            yield return Combat.ElementCatalog.UndeterminedOrbLabel;
            yield return Combat.ElementCatalog.AbilityCardLabel;
            yield return Combat.ElementCatalog.BasicAttackLabel;
            foreach (var line in Ch01NovelScript.AllPlayerLines())
            {
                yield return line;
            }
        }
    }
}
