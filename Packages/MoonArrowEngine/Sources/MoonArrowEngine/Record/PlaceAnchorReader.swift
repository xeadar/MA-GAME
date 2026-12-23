import Foundation

public enum RecordReadStatus: String, Codable, Sendable {
    case recorded
    case interrupted
}

public struct RecordReadResult: Codable, Sendable, Equatable {
    public var status: RecordReadStatus
    public var recordId: String?
    public var displayedFragments: [String]
    public var interruptionReason: String
}

/// 地方＋東西讀取。條件不足則中斷，不補譯、不補完。
public struct PlaceAnchorReader: Sendable {
    public init() {}

    public func read(
        definition: RecordDefinition,
        currentPlaceId: String?,
        inventory: [String],
        moonStonePresent: Bool
    ) -> RecordReadResult {
        let placeMatched = currentPlaceId == definition.placeId
        let anchorHeld = inventory.contains(definition.anchorItemId)
        let moonStoneOK = moonStonePresent || inventory.contains("item.moonStone")

        if !placeMatched || !anchorHeld || !moonStoneOK {
            return RecordReadResult(
                status: .interrupted,
                recordId: definition.id,
                displayedFragments: interruptedFragments(from: definition),
                interruptionReason: interruptionReason(
                    placeMatched: placeMatched,
                    anchorHeld: anchorHeld,
                    moonStoneOK: moonStoneOK
                )
            )
        }

        let lines = definition.fragments.map { fragment in
            fragment.missing ? missingDisplay(fragment.text) : fragment.text
        }
        return RecordReadResult(
            status: .recorded,
            recordId: definition.id,
            displayedFragments: lines,
            interruptionReason: ""
        )
    }

    public func recordPresentMoment(
        id: String,
        chapterId: String,
        title: String,
        body: String
    ) -> JournalEntry {
        JournalEntry(
            id: id,
            chapterId: chapterId,
            title: title,
            body: body,
            experienced: true
        )
    }

    private func interruptedFragments(from definition: RecordDefinition) -> [String] {
        if definition.fragments.isEmpty {
            return ["……"]
        }
        // 只保留開頭殘句，後半中斷，不補完。
        let first = definition.fragments[0]
        let head = first.missing ? missingDisplay(first.text) : first.text
        return [head, "……"]
    }

    private func missingDisplay(_ text: String) -> String {
        if text.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty {
            return "……"
        }
        return text
    }

    private func interruptionReason(placeMatched: Bool, anchorHeld: Bool, moonStoneOK: Bool) -> String {
        if !moonStoneOK {
            return "缺少可對應的記錄媒介，讀取中斷。"
        }
        if !placeMatched && !anchorHeld {
            return "地方與東西皆不足，讀取中斷。"
        }
        if !placeMatched {
            return "尚未位於對應場域，讀取中斷。"
        }
        return "缺少對應錨點，讀取中斷。"
    }
}
