import Foundation

public struct ContentManifest: Codable, Sendable, Equatable {
    public var schemaVersion: Int
    public var engineVersion: String
    public var volumeId: String
    public var volumeTitle: String
    public var packs: [PackRef]
}

public struct PackRef: Codable, Sendable, Equatable {
    public var packId: String
    public var version: String
    public var minEngineVersion: String
}

public struct ArcRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var volumeId: String
    public var index: Int
    public var title: String
    public var chapterStart: Int
    public var chapterEnd: Int
    public var outlineFocus: String
}

public struct GameSectionRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var title: String
    public var subtitle: String
    public var chapterStart: Int
    public var chapterEnd: Int
}

public struct ChapterBeat: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var summary: String
}

public struct ChapterRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var volumeId: String
    public var index: Int
    public var arcId: String
    public var gameSectionId: String?
    public var titleFromOutline: String
    public var outlineRecordStatus: String
    public var contentStatus: ContentStatus
    public var bodyAccess: BodyAccess
    public var playableState: PlayableState
    public var sourceRef: String
    public var unlockFlags: [String]
    public var beats: [ChapterBeat]
    public var playableScriptPackId: String?
    public var outlineCore: [String]
    public var notes: String?

    public var isPlayable: Bool {
        playableState == .playable && playableScriptPackId != nil
    }
}

public struct VolumeCatalog: Codable, Sendable, Equatable {
    public var volumeId: String
    public var arcs: [ArcRecord]
    public var gameSections: [GameSectionRecord]
    public var chapters: [ChapterRecord]
}

public struct LocationRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var arcId: String
    public var displayName: String
    public var modernAffiliation: String?
}

public struct ItemRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var playerVisibleName: String
    public var trueCategory: String?
    public var authorOnly: Bool
}

public struct RecordFragment: Codable, Sendable, Equatable {
    public var text: String
    public var missing: Bool
}

public struct RecordDefinition: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var placeId: String
    public var anchorItemId: String
    public var fragments: [RecordFragment]
    public var missingMask: [String]
    public var characterVisible: Bool
}

public struct HotspotDefinition: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var name: String
    public var inspectText: String
    public var journalTitle: String?
    public var journalBody: String?
    public var requiresFlags: [String]
    public var hiddenIfFlags: [String]
    public var setsFlags: [String]
    public var grantsItems: [String]
    public var nextSceneId: String?
    public var erosionEvent: String?
    public var requiresItem: String?
}

public struct SceneAction: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var title: String
    public var resultText: String
    public var requiresFlags: [String]
    public var hiddenIfFlags: [String]
    public var setsFlags: [String]
    public var nextSceneId: String?
    public var completesChapter: Bool
    public var erosionEvent: String?
}

public struct SceneDefinition: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var title: String
    public var locationId: String
    public var narration: [String]
    public var hotspots: [HotspotDefinition]
    public var actions: [SceneAction]
}

public struct ScriptPack: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var chapterId: String
    public var startSceneId: String
    public var locations: [LocationRecord]
    public var items: [ItemRecord]
    public var records: [RecordDefinition]
    public var scenes: [SceneDefinition]
}

/// Ch.02～Ch.25 統一資料包格式。可含場景與記錄槽，但若 `interactive` 為 false，不得當成可玩劇本。
public struct ChapterDataPack: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var chapterId: String
    public var formatVersion: Int
    public var interactive: Bool
    public var statusNote: String
    public var locations: [LocationRecord]
    public var items: [ItemRecord]
    public var records: [RecordDefinition]
    public var scenes: [SceneDefinition]
    public var outlineBeats: [ChapterBeat]
}

public struct BiblePack: Codable, Sendable, Equatable {
    public var facts: [Fact]
    public var characters: [CharacterRecord]
    public var items: [ItemRecord]
}

public struct CharacterRecord: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var names: [String]
    public var roleKnown: [String: String]
    public var authorOnly: [String: String]
}
