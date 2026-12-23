import Foundation

public struct JournalEntry: Codable, Sendable, Equatable, Identifiable {
    public var id: String
    public var chapterId: String
    public var title: String
    public var body: String
    public var experienced: Bool
}

public struct ErosionState: Codable, Sendable, Equatable {
    public var metalizedFingers: [String]
    public var wrappedInCloth: Bool
    public var detectedRateText: String?
    public var notes: [String]

    public static let opening = ErosionState(
        metalizedFingers: [],
        wrappedInCloth: false,
        detectedRateText: nil,
        notes: []
    )
}

public struct SaveGame: Codable, Sendable, Equatable {
    public var saveSchemaVersion: Int
    public var engineVersion: String
    public var contentPackVersions: [String: String]
    public var volumeId: String
    public var chapterId: String
    public var sceneId: String
    public var beatId: String?
    public var flags: [String: Bool]
    public var party: [String]
    public var inventory: [String]
    public var records: [JournalEntry]
    public var experiencedHotspotIds: [String]
    public var experiencedFactIds: [String]
    public var erosionState: ErosionState
    public var weaponFormsUnlocked: [String]
    public var jobState: String?
    public var guildState: String?
    public var encounterOutcomes: [String: String]
    public var completedChapterIds: [String]
    public var currentPlaceId: String?
    public var settings: [String: String]
    public var legacy: [String: String]

    public static let currentSchemaVersion = 1
    public static let currentEngineVersion = "0.1.0"

    public static func newGame() -> SaveGame {
        SaveGame(
            saveSchemaVersion: currentSchemaVersion,
            engineVersion: currentEngineVersion,
            contentPackVersions: ["v1.core": "0.1.0"],
            volumeId: "v1",
            chapterId: "v1.ch000",
            sceneId: "scene.ch000.wedge",
            beatId: "v1.ch000.beat.wedge",
            flags: [
                "pov.shirada": true,
                "lulu.present": false
            ],
            party: ["char.unknownTraveler"],
            inventory: [],
            records: [],
            experiencedHotspotIds: [],
            experiencedFactIds: [],
            erosionState: .opening,
            weaponFormsUnlocked: [],
            jobState: nil,
            guildState: nil,
            encounterOutcomes: [:],
            completedChapterIds: [],
            currentPlaceId: "place.ch000.wedge",
            settings: [:],
            legacy: [:]
        )
    }

    public init(
        saveSchemaVersion: Int,
        engineVersion: String,
        contentPackVersions: [String: String],
        volumeId: String,
        chapterId: String,
        sceneId: String,
        beatId: String?,
        flags: [String: Bool],
        party: [String],
        inventory: [String],
        records: [JournalEntry],
        experiencedHotspotIds: [String],
        experiencedFactIds: [String],
        erosionState: ErosionState,
        weaponFormsUnlocked: [String],
        jobState: String?,
        guildState: String?,
        encounterOutcomes: [String: String],
        completedChapterIds: [String],
        currentPlaceId: String?,
        settings: [String: String],
        legacy: [String: String]
    ) {
        self.saveSchemaVersion = saveSchemaVersion
        self.engineVersion = engineVersion
        self.contentPackVersions = contentPackVersions
        self.volumeId = volumeId
        self.chapterId = chapterId
        self.sceneId = sceneId
        self.beatId = beatId
        self.flags = flags
        self.party = party
        self.inventory = inventory
        self.records = records
        self.experiencedHotspotIds = experiencedHotspotIds
        self.experiencedFactIds = experiencedFactIds
        self.erosionState = erosionState
        self.weaponFormsUnlocked = weaponFormsUnlocked
        self.jobState = jobState
        self.guildState = guildState
        self.encounterOutcomes = encounterOutcomes
        self.completedChapterIds = completedChapterIds
        self.currentPlaceId = currentPlaceId
        self.settings = settings
        self.legacy = legacy
    }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        saveSchemaVersion = try container.decode(Int.self, forKey: .saveSchemaVersion)
        engineVersion = try container.decode(String.self, forKey: .engineVersion)
        contentPackVersions = try container.decode([String: String].self, forKey: .contentPackVersions)
        volumeId = try container.decode(String.self, forKey: .volumeId)
        chapterId = try container.decode(String.self, forKey: .chapterId)
        sceneId = try container.decode(String.self, forKey: .sceneId)
        beatId = try container.decodeIfPresent(String.self, forKey: .beatId)
        flags = try container.decode([String: Bool].self, forKey: .flags)
        party = try container.decode([String].self, forKey: .party)
        inventory = try container.decode([String].self, forKey: .inventory)
        records = try container.decode([JournalEntry].self, forKey: .records)
        experiencedHotspotIds = try container.decode([String].self, forKey: .experiencedHotspotIds)
        experiencedFactIds = try container.decodeIfPresent([String].self, forKey: .experiencedFactIds) ?? []
        erosionState = try container.decode(ErosionState.self, forKey: .erosionState)
        weaponFormsUnlocked = try container.decode([String].self, forKey: .weaponFormsUnlocked)
        jobState = try container.decodeIfPresent(String.self, forKey: .jobState)
        guildState = try container.decodeIfPresent(String.self, forKey: .guildState)
        encounterOutcomes = try container.decode([String: String].self, forKey: .encounterOutcomes)
        completedChapterIds = try container.decode([String].self, forKey: .completedChapterIds)
        currentPlaceId = try container.decodeIfPresent(String.self, forKey: .currentPlaceId)
        settings = try container.decode([String: String].self, forKey: .settings)
        legacy = try container.decode([String: String].self, forKey: .legacy)
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(saveSchemaVersion, forKey: .saveSchemaVersion)
        try container.encode(engineVersion, forKey: .engineVersion)
        try container.encode(contentPackVersions, forKey: .contentPackVersions)
        try container.encode(volumeId, forKey: .volumeId)
        try container.encode(chapterId, forKey: .chapterId)
        try container.encode(sceneId, forKey: .sceneId)
        try container.encodeIfPresent(beatId, forKey: .beatId)
        try container.encode(flags, forKey: .flags)
        try container.encode(party, forKey: .party)
        try container.encode(inventory, forKey: .inventory)
        try container.encode(records, forKey: .records)
        try container.encode(experiencedHotspotIds, forKey: .experiencedHotspotIds)
        try container.encode(experiencedFactIds, forKey: .experiencedFactIds)
        try container.encode(erosionState, forKey: .erosionState)
        try container.encode(weaponFormsUnlocked, forKey: .weaponFormsUnlocked)
        try container.encodeIfPresent(jobState, forKey: .jobState)
        try container.encodeIfPresent(guildState, forKey: .guildState)
        try container.encode(encounterOutcomes, forKey: .encounterOutcomes)
        try container.encode(completedChapterIds, forKey: .completedChapterIds)
        try container.encodeIfPresent(currentPlaceId, forKey: .currentPlaceId)
        try container.encode(settings, forKey: .settings)
        try container.encode(legacy, forKey: .legacy)
    }

    private enum CodingKeys: String, CodingKey {
        case saveSchemaVersion, engineVersion, contentPackVersions, volumeId
        case chapterId, sceneId, beatId, flags, party, inventory, records
        case experiencedHotspotIds, experiencedFactIds, erosionState
        case weaponFormsUnlocked, jobState, guildState, encounterOutcomes
        case completedChapterIds, currentPlaceId, settings, legacy
    }
}

/// 舊版存檔（schema 0）：章次用整數，尚無知情欄位。
public struct SaveGameV0: Codable, Sendable, Equatable {
    public var saveSchemaVersion: Int
    public var chapter: Int
    public var flags: [String: Bool]
    public var inventory: [String]
}
