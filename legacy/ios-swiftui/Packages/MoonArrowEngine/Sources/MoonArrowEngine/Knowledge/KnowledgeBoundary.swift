import Foundation

/// 知情邊界：作者層與角色已知嚴格分離。記錄本／圖鑑只顯示角色已親歷。
public struct KnowledgeBoundary: Sendable {
    public var viewpointCharacterId: String

    public init(viewpointCharacterId: String = "char.shirada") {
        self.viewpointCharacterId = viewpointCharacterId
    }

    public func isVisibleToPlayer(
        fact: Fact,
        flags: [String: Bool],
        experiencedFactIds: Set<String>
    ) -> Bool {
        switch fact.layer {
        case .author:
            return false
        case .player:
            return true
        case .character:
            if let reveal = fact.revealFlag, flags[reveal] != true {
                return false
            }
            if !fact.knownBy.isEmpty
                && !fact.knownBy.contains(viewpointCharacterId)
                && !fact.knownBy.contains("char.unknownTraveler")
                && !fact.knownBy.contains("char.shirada") {
                // 露露感知輔助：若條目標 knownBy 含露露且同行旗標成立，仍須角色層且已親歷。
                let luluAssist = flags["lulu.present"] == true && fact.knownBy.contains("char.lulunarde")
                if !luluAssist {
                    return false
                }
            }
            return experiencedFactIds.contains(fact.id)
        }
    }

    /// 圖鑑／記錄本過濾。作者層一律排除。
    public func visibleFacts(
        from facts: [Fact],
        flags: [String: Bool],
        experiencedFactIds: Set<String>
    ) -> [Fact] {
        facts.filter { fact in
            guard fact.layer != .author else { return false }
            if fact.layer == .player { return true }
            if let reveal = fact.revealFlag, flags[reveal] != true {
                return false
            }
            return experiencedFactIds.contains(fact.id)
        }
    }

    public func visibleJournal(_ entries: [JournalEntry]) -> [JournalEntry] {
        entries.filter(\.experienced)
    }

    public func leaksAuthorText(_ text: String, authorFacts: [Fact]) -> Bool {
        authorFacts.contains { fact in
            fact.layer == .author && !fact.text.isEmpty && text.contains(fact.text)
        }
    }
}
