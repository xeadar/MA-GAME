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
        case "v1.ch002":
            save.sceneId = "scene.ch002.dust"
            save.currentPlaceId = "place.ch002.crystalCave"
            save.beatId = "v1.ch002.beat.start"
        case "v1.ch003":
            save.sceneId = "scene.ch003.edge"
            save.currentPlaceId = "place.ch003.mirrorEdge"
            save.beatId = "v1.ch003.beat.start"
        case "v1.ch004":
            save.sceneId = "scene.ch004.mouth"
            save.currentPlaceId = "place.ch004.caveMouth"
            save.beatId = "v1.ch004.beat.start"
        case "v1.ch005":
            save.sceneId = "scene.ch005.afterFruit"
            save.currentPlaceId = "place.ch005.gearShade"
            save.beatId = "v1.ch005.beat.start"
        case "v1.ch006":
            save.sceneId = "scene.ch006.villageStart"
            save.currentPlaceId = "place.ch006.village"
            save.beatId = "v1.ch006.beat.start"
        case "v1.ch007":
            save.sceneId = "scene.ch007.plaza"
            save.currentPlaceId = "place.ch007.plaza"
            save.beatId = "v1.ch007.beat.start"
        case "v1.ch008":
            save.sceneId = "scene.ch008.towerApproach"
            save.currentPlaceId = "place.ch008.towerApproach"
            save.beatId = "v1.ch008.beat.start"
        case "v1.ch009":
            save.sceneId = "scene.ch009.rooftop"
            save.currentPlaceId = "place.ch009.rooftop"
            save.beatId = "v1.ch009.beat.start"
        case "v1.ch010":
            save.sceneId = "scene.ch010.controlAfter"
            save.currentPlaceId = "place.ch010.controlRoom"
            save.beatId = "v1.ch010.beat.start"
        case "v1.ch011":
            save.sceneId = "scene.ch011.standbyBreak"
            save.currentPlaceId = "place.ch011.standby"
            save.beatId = "v1.ch011.beat.start"
        case "v1.ch012":
            save.sceneId = "scene.ch012.breakMirror"
            save.currentPlaceId = "place.ch012.mirrorCliff"
            save.beatId = "v1.ch012.beat.start"
        case "v1.ch013":
            save.sceneId = "scene.ch013.recessMorning"
            save.currentPlaceId = "place.ch013.rockRecess"
            save.beatId = "v1.ch013.beat.start"
        case "v1.ch014":
            save.sceneId = "scene.ch014.platformDawn"
            save.currentPlaceId = "place.ch014.highPlatform"
            save.beatId = "v1.ch014.beat.start"
        case "v1.ch015":
            save.sceneId = "scene.ch015.leavePavilion"
            save.currentPlaceId = "place.ch015.oldRoad"
            save.beatId = "v1.ch015.beat.start"
        case "v1.ch016":
            save.sceneId = "scene.ch016.collapsedGate"
            save.currentPlaceId = "place.ch016.collapsedGate"
            save.beatId = "v1.ch016.beat.start"
        case "v1.ch017":
            save.sceneId = "scene.ch017.followFigure"
            save.currentPlaceId = "place.ch017.wallFoot"
            save.beatId = "v1.ch017.beat.start"
        case "v1.ch018":
            save.sceneId = "scene.ch018.meetScavengers"
            save.currentPlaceId = "place.ch018.observeRoom"
            save.beatId = "v1.ch018.beat.start"
        case "v1.ch019":
            save.sceneId = "scene.ch019.handSeen"
            save.currentPlaceId = "place.ch019.observeRoom"
            save.beatId = "v1.ch019.beat.start"
        case "v1.ch020":
            save.sceneId = "scene.ch020.cityRoad"
            save.currentPlaceId = "place.ch020.cityRoad"
            save.beatId = "v1.ch020.beat.start"
        case "v1.ch021":
            save.sceneId = "scene.ch021.southGate"
            save.currentPlaceId = "place.ch021.southGate"
            save.beatId = "v1.ch021.beat.start"
        case "v1.ch022":
            save.sceneId = "scene.ch022.afterCup"
            save.currentPlaceId = "place.ch022.crackedCup"
            save.beatId = "v1.ch022.beat.start"
        case "v1.ch023":
            save.sceneId = "scene.ch023.morningHouse"
            save.currentPlaceId = "place.ch023.morningHouse"
            save.beatId = "v1.ch023.beat.start"
        case "v1.ch024":
            save.sceneId = "scene.ch024.leaveGuild"
            save.currentPlaceId = "place.ch024.valzanStreet"
            save.beatId = "v1.ch024.beat.start"
        case "v1.ch025":
            save.sceneId = "scene.ch025.canalAlley"
            save.currentPlaceId = "place.ch025.canalAlley"
            save.beatId = "v1.ch025.beat.start"
        default:
            if save.sceneId.hasPrefix("scene.ch000") || (save.currentPlaceId?.hasPrefix("place.ch000") ?? false) {
                save.sceneId = ""
                save.currentPlaceId = nil
                save.beatId = nil
            }
        }
    }

    public static func normalize(_ save: inout SaveGame, content: LoadedContent) {
        if save.completedChapterIds.contains(save.chapterId),
           let nextId = nextPlayableChapterId(after: save.chapterId, content: content) {
            save.chapterId = nextId
            applyDefaultEntry(to: &save)
        }
        guard let chapter = content.chapter(id: save.chapterId) else { return }
        guard let script = content.script(for: chapter) else { return }
        let sceneExists = script.scenes.contains { $0.id == save.sceneId }
        if !sceneExists {
            save.sceneId = script.startSceneId
        }
        if let scene = script.scenes.first(where: { $0.id == save.sceneId }) {
            save.currentPlaceId = scene.locationId
        }
        syncParty(into: &save)
    }

    public static func nextPlayableChapterId(after chapterId: String, content: LoadedContent) -> String? {
        guard let chapter = content.chapter(id: chapterId) else { return nil }
        let next = content.catalog.chapters.first { $0.index == chapter.index + 1 }
        guard let next, next.isPlayable else { return nil }
        return next.id
    }

    public static func syncParty(into save: inout SaveGame) {
        if save.flags["ch03.rememberedName"] == true {
            save.party.removeAll { $0 == "char.unknownTraveler" }
            if !save.party.contains("char.shirada") {
                save.party.insert("char.shirada", at: 0)
            }
        }
        if save.flags["lulu.present"] == true, !save.party.contains("char.lulunarde") {
            save.party.append("char.lulunarde")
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
