import Foundation

/// 知情層級。玩家介面預設只讀角色層與玩家層。
public enum KnowledgeLayer: String, Codable, Sendable, CaseIterable {
    case author
    case character
    case player
}

/// 一條可入庫的事實。作者層條目可先入庫，但不得進入記錄本或圖鑑。
public struct Fact: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var layer: KnowledgeLayer
    public var knownBy: [String]
    public var revealFlag: String?
    public var text: String

    public init(
        id: String,
        layer: KnowledgeLayer,
        knownBy: [String] = [],
        revealFlag: String? = nil,
        text: String
    ) {
        self.id = id
        self.layer = layer
        self.knownBy = knownBy
        self.revealFlag = revealFlag
        self.text = text
    }
}
