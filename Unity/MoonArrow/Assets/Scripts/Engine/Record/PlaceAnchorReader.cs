using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using MoonArrow.Engine.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MoonArrow.Engine.Record
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum RecordReadStatus
    {
        [EnumMember(Value = "recorded")] Recorded,
        [EnumMember(Value = "interrupted")] Interrupted
    }

    public sealed class RecordReadResult
    {
        [JsonProperty("status")] public RecordReadStatus Status { get; set; }
        [JsonProperty("recordId")] public string RecordId { get; set; }
        [JsonProperty("displayedFragments")] public List<string> DisplayedFragments { get; set; } = new List<string>();
        [JsonProperty("interruptionReason")] public string InterruptionReason { get; set; } = string.Empty;
    }

    /// <summary>
    /// 地方＋東西讀取。條件不足則中斷，不補譯、不補完。
    /// </summary>
    public sealed class PlaceAnchorReader
    {
        public RecordReadResult Read(
            RecordDefinition definition,
            string currentPlaceId,
            IReadOnlyCollection<string> inventory,
            bool moonStonePresent)
        {
            var inv = inventory ?? new List<string>();
            var placeMatched = currentPlaceId == definition.PlaceId;
            var anchorHeld = inv.Contains(definition.AnchorItemId);
            var moonStoneOk = moonStonePresent || inv.Contains("item.moonStone");

            if (!placeMatched || !anchorHeld || !moonStoneOk)
            {
                return new RecordReadResult
                {
                    Status = RecordReadStatus.Interrupted,
                    RecordId = definition.Id,
                    DisplayedFragments = InterruptedFragments(definition),
                    InterruptionReason = InterruptionReason(placeMatched, anchorHeld, moonStoneOk)
                };
            }

            var lines = (definition.Fragments ?? new List<RecordFragment>())
                .Select(f => f.Missing ? MissingDisplay(f.Text) : f.Text)
                .ToList();

            return new RecordReadResult
            {
                Status = RecordReadStatus.Recorded,
                RecordId = definition.Id,
                DisplayedFragments = lines,
                InterruptionReason = string.Empty
            };
        }

        public JournalEntry RecordPresentMoment(string id, string chapterId, string title, string body)
        {
            return new JournalEntry
            {
                Id = id,
                ChapterId = chapterId,
                Title = title,
                Body = body,
                Experienced = true
            };
        }

        private static List<string> InterruptedFragments(RecordDefinition definition)
        {
            if (definition.Fragments == null || definition.Fragments.Count == 0)
            {
                return new List<string> { "……" };
            }
            var first = definition.Fragments[0];
            var head = first.Missing ? MissingDisplay(first.Text) : first.Text;
            return new List<string> { head, "……" };
        }

        private static string MissingDisplay(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "……" : text;
        }

        private static string InterruptionReason(bool placeMatched, bool anchorHeld, bool moonStoneOk)
        {
            if (!moonStoneOk)
            {
                return "缺少可對應的記錄媒介，讀取中斷。";
            }
            if (!placeMatched && !anchorHeld)
            {
                return "地方與東西皆不足，讀取中斷。";
            }
            if (!placeMatched)
            {
                return "尚未位於對應場域，讀取中斷。";
            }
            return "缺少對應錨點，讀取中斷。";
        }
    }
}
