import Foundation

/// 記錄讀取示範。只依傳入的地方與物品判定，不改寫玩家進度，也不寫入正式存檔槽。
public enum RecordReadSample {
    public static let moonStoneSampleId = "record.ch002.moonStone.sample"

    public static func evaluate(
        content: LoadedContent,
        recordId: String = moonStoneSampleId,
        placeId: String,
        inventory: [String]
    ) -> RecordReadResult {
        guard let definition = record(id: recordId, in: content) else {
            return RecordReadResult(
                status: .interrupted,
                recordId: recordId,
                displayedFragments: ["……"],
                interruptionReason: "沒有對應的記錄。"
            )
        }
        return PlaceAnchorReader().read(
            definition: definition,
            currentPlaceId: placeId,
            inventory: inventory,
            moonStonePresent: inventory.contains("item.moonStone")
        )
    }

    private static func record(id: String, in content: LoadedContent) -> RecordDefinition? {
        for script in content.scripts.values {
            if let match = script.records.first(where: { $0.id == id }) {
                return match
            }
        }
        for pack in content.dataPacks.values {
            if let match = pack.records.first(where: { $0.id == id }) {
                return match
            }
        }
        return nil
    }
}
