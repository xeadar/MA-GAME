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
}

/// 舊版存檔（schema 0）：章次用整數，尚無知情欄位。
public struct SaveGameV0: Codable, Sendable, Equatable {
    public var saveSchemaVersion: Int
    public var chapter: Int
    public var flags: [String: Bool]
    public var inventory: [String]
}
