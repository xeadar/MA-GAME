using System.Collections.Generic;
using System.Linq;
using MoonArrow.Engine.Models;

namespace MoonArrow.Engine.Knowledge
{
    /// <summary>
    /// 知情邊界：作者層與角色已知嚴格分離。記錄本／圖鑑只顯示角色已親歷。
    /// </summary>
    public sealed class KnowledgeBoundary
    {
        public string ViewpointCharacterId { get; }

        public KnowledgeBoundary(string viewpointCharacterId = "char.shirada")
        {
            ViewpointCharacterId = viewpointCharacterId;
        }

        public bool IsVisibleToPlayer(
            Fact fact,
            IReadOnlyDictionary<string, bool> flags,
            ISet<string> experiencedFactIds)
        {
            if (fact == null) return false;
            switch (fact.Layer)
            {
                case KnowledgeLayer.Author:
                    return false;
                case KnowledgeLayer.Player:
                    return true;
                case KnowledgeLayer.Character:
                    if (!string.IsNullOrEmpty(fact.RevealFlag) && !IsFlagTrue(flags, fact.RevealFlag))
                    {
                        return false;
                    }
                    if (fact.KnownBy != null && fact.KnownBy.Count > 0
                        && !fact.KnownBy.Contains(ViewpointCharacterId)
                        && !fact.KnownBy.Contains("char.unknownTraveler")
                        && !fact.KnownBy.Contains("char.shirada"))
                    {
                        var luluAssist = IsFlagTrue(flags, "lulu.present") && fact.KnownBy.Contains("char.lulunarde");
                        if (!luluAssist)
                        {
                            return false;
                        }
                    }
                    return experiencedFactIds != null && experiencedFactIds.Contains(fact.Id);
                default:
                    return false;
            }
        }

        /// <summary>
        /// 圖鑑／記錄本過濾。作者層一律排除。
        /// </summary>
        public List<Fact> VisibleFacts(
            IEnumerable<Fact> facts,
            IReadOnlyDictionary<string, bool> flags,
            ISet<string> experiencedFactIds)
        {
            if (facts == null) return new List<Fact>();
            var result = new List<Fact>();
            foreach (var fact in facts)
            {
                if (fact == null || fact.Layer == KnowledgeLayer.Author) continue;
                if (fact.Layer == KnowledgeLayer.Player)
                {
                    result.Add(fact);
                    continue;
                }
                if (!string.IsNullOrEmpty(fact.RevealFlag) && !IsFlagTrue(flags, fact.RevealFlag))
                {
                    continue;
                }
                if (experiencedFactIds != null && experiencedFactIds.Contains(fact.Id))
                {
                    result.Add(fact);
                }
            }
            return result;
        }

        public List<JournalEntry> VisibleJournal(IEnumerable<JournalEntry> entries)
        {
            if (entries == null) return new List<JournalEntry>();
            return entries.Where(e => e != null && e.Experienced).ToList();
        }

        public bool LeaksAuthorText(string text, IEnumerable<Fact> authorFacts)
        {
            if (string.IsNullOrEmpty(text) || authorFacts == null) return false;
            return authorFacts.Any(fact =>
                fact != null
                && fact.Layer == KnowledgeLayer.Author
                && !string.IsNullOrEmpty(fact.Text)
                && text.Contains(fact.Text));
        }

        private static bool IsFlagTrue(IReadOnlyDictionary<string, bool> flags, string key)
        {
            return flags != null && flags.TryGetValue(key, out var val) && val;
        }
    }
}
