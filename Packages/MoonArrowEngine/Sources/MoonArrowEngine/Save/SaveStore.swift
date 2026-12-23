import Foundation

public protocol SaveMigrating: Sendable {
    func migrate(data: Data) throws -> SaveGame
}

public enum SaveError: Error, Equatable, LocalizedError {
    case unsupportedSchema(Int)
    case decodingFailed

    public var errorDescription: String? {
        switch self {
        case .unsupportedSchema(let version):
            return "不支援的存檔版本：\(version)"
        case .decodingFailed:
            return "存檔無法讀取。"
        }
    }
}

public struct SaveMigrator: SaveMigrating {
    public init() {}

    public func migrate(data: Data) throws -> SaveGame {
        let decoder = JSONDecoder()
        if let current = try? decoder.decode(SaveGame.self, from: data),
           current.saveSchemaVersion == SaveGame.currentSchemaVersion {
            return current
        }

        struct VersionProbe: Codable {
            var saveSchemaVersion: Int?
            var chapter: Int?
        }

        let probe = try decoder.decode(VersionProbe.self, from: data)
        let version = probe.saveSchemaVersion ?? 0

        switch version {
        case 0:
            let v0 = try decoder.decode(SaveGameV0.self, from: data)
            return migrateV0(v0)
        case 1:
            return try decoder.decode(SaveGame.self, from: data)
        default:
            throw SaveError.unsupportedSchema(version)
        }
    }

    public func migrateV0(_ v0: SaveGameV0) -> SaveGame {
        var save = SaveGame.newGame()
        save.chapterId = ChapterID.v1(v0.chapter)
        save.flags = v0.flags
        save.inventory = v0.inventory
        save.legacy["migratedFrom"] = "0"
        save.legacy["v0.chapter"] = String(v0.chapter)
        ChapterProgress.applyDefaultEntry(to: &save)
        return save
    }
}

/// 章節進度入口。遷移或還原時，場景與地點必須屬於目前章節。
public enum ChapterProgress {
    public static func applyDefaultEntry(to save: inout SaveGame) {
        switch save.chapterId {
        case "v1.ch000":
            save.sceneId = "scene.ch000.wedge"
            save.currentPlaceId = "place.ch000.wedge"
            save.beatId = "v1.ch000.beat.wedge"
        case "v1.ch001":
            save.sceneId = "scene.ch001.cocoon"
            save.currentPlaceId = "place.ch001.void"
            save.beatId = "v1.ch001.beat.start"
        default:
            if save.sceneId.hasPrefix("scene.ch000") || (save.currentPlaceId?.hasPrefix("place.ch000") ?? false) {
                save.sceneId = ""
                save.currentPlaceId = nil
                save.beatId = nil
            }
        }
    }

    public static func normalize(_ save: inout SaveGame, content: LoadedContent) {
        guard let chapter = content.chapter(id: save.chapterId) else { return }
        guard let script = content.script(for: chapter) else { return }
        let sceneExists = script.scenes.contains { $0.id == save.sceneId }
        if !sceneExists {
            save.sceneId = script.startSceneId
        }
        if let scene = script.scenes.first(where: { $0.id == save.sceneId }) {
            save.currentPlaceId = scene.locationId
        }
    }
}

public struct FileSaveStore: Sendable {
    public var directory: URL
    public var migrator: SaveMigrator
    public var slotName: String

    public init(
        directory: URL,
        migrator: SaveMigrator = SaveMigrator(),
        slotName: String = "slot1.json"
    ) {
        self.directory = directory
        self.migrator = migrator
        self.slotName = slotName
    }

    public var fileURL: URL {
        directory.appendingPathComponent(slotName)
    }

    public func hasSave() -> Bool {
        FileManager.default.fileExists(atPath: fileURL.path)
    }

    public func save(_ game: SaveGame) throws {
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        let data = try encoder.encode(game)
        try data.write(to: fileURL, options: .atomic)
    }

    public func load() throws -> SaveGame {
        let data = try Data(contentsOf: fileURL)
        return try migrator.migrate(data: data)
    }
}
