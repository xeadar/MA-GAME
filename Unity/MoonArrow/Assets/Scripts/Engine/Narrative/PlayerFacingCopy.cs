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
        public const string DialoguePlaceholder = "台詞佔位";
        public const string NodeTwoProvisionalNote = "暫定（吹吹）";
        /// <summary>
        /// 塔主 2027-01-02 01:33：骨原與鏡壁兩場都用同一個佔位敵人。
        /// </summary>
        public const string PlaceholderFoe = "敵人";
        public const string BreakLabel = "BREAK";
        public const string RetryLabel = "再試一次";
        public const string NarratorName = "旁白";
        public const string ShotSpeaker = "鏡頭";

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
            yield return DialoguePlaceholder;
            yield return NodeTwoProvisionalNote;
            yield return PlaceholderFoe;
            foreach (var node in NodeSequenceCatalog.SampleNodes)
            {
                yield return node.PlayerLabel;
                foreach (var step in node.Steps)
                {
                    yield return step.CgLabel;
                    yield return step.ShotName;
                    yield return step.DialogueText;
                    yield return step.ProvisionalNote;
                }
            }
            yield return BreakLabel;
            yield return RetryLabel;
            yield return NarratorName;
            yield return ShotSpeaker;
            yield return Combat.ElementCatalog.UndeterminedOrbLabel;
            yield return Combat.ElementCatalog.AbilityCardLabel;
            yield return Combat.ElementCatalog.AbilityCard2Label;
            yield return Combat.ElementCatalog.BasicAttackLabel;
            foreach (var line in Ch01NovelScript.AllPlayerLines())
            {
                yield return line;
            }
        }
    }
}
