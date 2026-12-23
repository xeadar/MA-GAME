import Foundation

/// 章節內容狀態。引擎一律用同一章節物件承載。
public enum ContentStatus: String, Codable, Sendable, CaseIterable {
    /// 總綱標正文完成，且已指定可用正文版本。
    case sealed
    /// 僅有底稿。可作脈絡；正式文案待指定版本。
    case draft
    /// 總綱僅綱要規劃。只進章名與槽位。
    case outline
    /// 卷末保留或尚未定稿。
    case reserved
}

/// 正文是否已接入本輪遊戲資料。
public enum BodyAccess: String, Codable, Sendable {
    case draft
    case unavailable
    case outlineOnly
    case reserved
}

/// 玩家可見的誠實狀態，不得假裝未完成章節已可玩。
public enum PlayableState: String, Codable, Sendable {
    case playable
    case indexedNotInteractive
    case bodyUnavailable
    case outlineSlot
    case reservedSlot
}
