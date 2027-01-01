using System.Collections.Generic;
using System.Linq;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Models;

namespace MoonArrow.Engine.Record
{
    /// <summary>
    /// 記錄讀取示範。只依傳入的地方與物品判定，不改寫玩家進度，也不寫入正式存檔槽。
    /// </summary>
    public static class RecordReadSample
    {
        public const string MoonStoneSampleId = "record.ch002.moonStone.sample";

        public static RecordReadResult Evaluate(
            LoadedContent content,
            string placeId,
            IReadOnlyCollection<string> inventory,
            string recordId = MoonStoneSampleId)
        {
            var definition = FindRecord(recordId, content);
            if (definition == null)
            {
                return new RecordReadResult
                {
                    Status = RecordReadStatus.Interrupted,
                    RecordId = recordId,
                    DisplayedFragments = new List<string> { "……" },
                    InterruptionReason = "沒有對應的記錄。"
                };
            }

            var inv = inventory ?? new List<string>();
            return new PlaceAnchorReader().Read(
                definition,
                placeId,
                inv,
                inv.Contains("item.moonStone"));
        }

        private static RecordDefinition FindRecord(string id, LoadedContent content)
        {
            if (content == null) return null;
            foreach (var script in content.Scripts.Values)
            {
                var match = script.Records?.FirstOrDefault(r => r.Id == id);
                if (match != null) return match;
            }
            foreach (var pack in content.DataPacks.Values)
            {
                var match = pack.Records?.FirstOrDefault(r => r.Id == id);
                if (match != null) return match;
            }
            return null;
        }
    }
}
