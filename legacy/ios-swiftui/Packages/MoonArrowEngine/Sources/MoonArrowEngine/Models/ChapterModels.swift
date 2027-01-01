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
    /// 調查後角色親歷、可進入圖鑑的事實 ID。只填角色層或玩家層，不填作者層。
    public var revealsFactIds: [String]

    public init(
        id: String,
        name: String,
        inspectText: String,
        journalTitle: String? = nil,
        journalBody: String? = nil,
        requiresFlags: [String] = [],
        hiddenIfFlags: [String] = [],
        setsFlags: [String] = [],
        grantsItems: [String] = [],
        nextSceneId: String? = nil,
        erosionEvent: String? = nil,
        requiresItem: String? = nil,
        revealsFactIds: [String] = []
    ) {
        self.id = id
        self.name = name
        self.inspectText = inspectText
        self.journalTitle = journalTitle
        self.journalBody = journalBody
        self.requiresFlags = requiresFlags
        self.hiddenIfFlags = hiddenIfFlags
        self.setsFlags = setsFlags
        self.grantsItems = grantsItems
        self.nextSceneId = nextSceneId
        self.erosionEvent = erosionEvent
        self.requiresItem = requiresItem
        self.revealsFactIds = revealsFactIds
    }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        id = try container.decode(String.self, forKey: .id)
        name = try container.decode(String.self, forKey: .name)
        inspectText = try container.decode(String.self, forKey: .inspectText)
        journalTitle = try container.decodeIfPresent(String.self, forKey: .journalTitle)
        journalBody = try container.decodeIfPresent(String.self, forKey: .journalBody)
        requiresFlags = try container.decodeIfPresent([String].self, forKey: .requiresFlags) ?? []
        hiddenIfFlags = try container.decodeIfPresent([String].self, forKey: .hiddenIfFlags) ?? []
        setsFlags = try container.decodeIfPresent([String].self, forKey: .setsFlags) ?? []
        grantsItems = try container.decodeIfPresent([String].self, forKey: .grantsItems) ?? []
        nextSceneId = try container.decodeIfPresent(String.self, forKey: .nextSceneId)
        erosionEvent = try container.decodeIfPresent(String.self, forKey: .erosionEvent)
        requiresItem = try container.decodeIfPresent(String.self, forKey: .requiresItem)
        revealsFactIds = try container.decodeIfPresent([String].self, forKey: .revealsFactIds) ?? []
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(id, forKey: .id)
        try container.encode(name, forKey: .name)
        try container.encode(inspectText, forKey: .inspectText)
        try container.encodeIfPresent(journalTitle, forKey: .journalTitle)
        try container.encodeIfPresent(journalBody, forKey: .journalBody)
        try container.encode(requiresFlags, forKey: .requiresFlags)
        try container.encode(hiddenIfFlags, forKey: .hiddenIfFlags)
        try container.encode(setsFlags, forKey: .setsFlags)
        try container.encode(grantsItems, forKey: .grantsItems)
        try container.encodeIfPresent(nextSceneId, forKey: .nextSceneId)
        try container.encodeIfPresent(erosionEvent, forKey: .erosionEvent)
        try container.encodeIfPresent(requiresItem, forKey: .requiresItem)
        try container.encode(revealsFactIds, forKey: .revealsFactIds)
    }

    private enum CodingKeys: String, CodingKey {
        case id, name, inspectText, journalTitle, journalBody
        case requiresFlags, hiddenIfFlags, setsFlags, grantsItems
        case nextSceneId, erosionEvent, requiresItem, revealsFactIds
    }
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
    public var grantsItems: [String]
    /// 行動後角色親歷、可進入圖鑑的事實 ID。
    public var revealsFactIds: [String]

    public init(
        id: String,
        title: String,
        resultText: String,
        requiresFlags: [String] = [],
        hiddenIfFlags: [String] = [],
        setsFlags: [String] = [],
        nextSceneId: String? = nil,
        completesChapter: Bool = false,
        erosionEvent: String? = nil,
        grantsItems: [String] = [],
        revealsFactIds: [String] = []
    ) {
        self.id = id
        self.title = title
        self.resultText = resultText
        self.requiresFlags = requiresFlags
        self.hiddenIfFlags = hiddenIfFlags
        self.setsFlags = setsFlags
        self.nextSceneId = nextSceneId
        self.completesChapter = completesChapter
        self.erosionEvent = erosionEvent
        self.grantsItems = grantsItems
        self.revealsFactIds = revealsFactIds
    }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        id = try container.decode(String.self, forKey: .id)
        title = try container.decode(String.self, forKey: .title)
        resultText = try container.decode(String.self, forKey: .resultText)
        requiresFlags = try container.decodeIfPresent([String].self, forKey: .requiresFlags) ?? []
        hiddenIfFlags = try container.decodeIfPresent([String].self, forKey: .hiddenIfFlags) ?? []
        setsFlags = try container.decodeIfPresent([String].self, forKey: .setsFlags) ?? []
        nextSceneId = try container.decodeIfPresent(String.self, forKey: .nextSceneId)
        completesChapter = try container.decodeIfPresent(Bool.self, forKey: .completesChapter) ?? false
        erosionEvent = try container.decodeIfPresent(String.self, forKey: .erosionEvent)
        grantsItems = try container.decodeIfPresent([String].self, forKey: .grantsItems) ?? []
        revealsFactIds = try container.decodeIfPresent([String].self, forKey: .revealsFactIds) ?? []
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(id, forKey: .id)
        try container.encode(title, forKey: .title)
        try container.encode(resultText, forKey: .resultText)
        try container.encode(requiresFlags, forKey: .requiresFlags)
        try container.encode(hiddenIfFlags, forKey: .hiddenIfFlags)
        try container.encode(setsFlags, forKey: .setsFlags)
        try container.encodeIfPresent(nextSceneId, forKey: .nextSceneId)
        try container.encode(completesChapter, forKey: .completesChapter)
        try container.encodeIfPresent(erosionEvent, forKey: .erosionEvent)
        try container.encode(grantsItems, forKey: .grantsItems)
        try container.encode(revealsFactIds, forKey: .revealsFactIds)
    }

    private enum CodingKeys: String, CodingKey {
        case id, title, resultText, requiresFlags, hiddenIfFlags, setsFlags
        case nextSceneId, completesChapter, erosionEvent, grantsItems, revealsFactIds
    }
}

public struct SceneDefinition: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var title: String
    public var locationId: String
    public var narration: [String]
    public var hotspots: [HotspotDefinition]
    public var actions: [SceneAction]
    /// 本場可嘗試的地方＋東西讀取。條件不足則中斷。
    public var recordIds: [String]

    public init(
        id: String,
        title: String,
        locationId: String,
        narration: [String],
        hotspots: [HotspotDefinition],
        actions: [SceneAction],
        recordIds: [String] = []
    ) {
        self.id = id
        self.title = title
        self.locationId = locationId
        self.narration = narration
        self.hotspots = hotspots
        self.actions = actions
        self.recordIds = recordIds
    }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        id = try container.decode(String.self, forKey: .id)
        title = try container.decode(String.self, forKey: .title)
        locationId = try container.decode(String.self, forKey: .locationId)
        narration = try container.decode([String].self, forKey: .narration)
        hotspots = try container.decode([HotspotDefinition].self, forKey: .hotspots)
        actions = try container.decode([SceneAction].self, forKey: .actions)
        recordIds = try container.decodeIfPresent([String].self, forKey: .recordIds) ?? []
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(id, forKey: .id)
        try container.encode(title, forKey: .title)
        try container.encode(locationId, forKey: .locationId)
        try container.encode(narration, forKey: .narration)
        try container.encode(hotspots, forKey: .hotspots)
        try container.encode(actions, forKey: .actions)
        try container.encode(recordIds, forKey: .recordIds)
    }

    private enum CodingKeys: String, CodingKey {
        case id, title, locationId, narration, hotspots, actions, recordIds
    }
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
