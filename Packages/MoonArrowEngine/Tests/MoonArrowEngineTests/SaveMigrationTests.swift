import Foundation
import Testing
@testable import MoonArrowEngine

struct SaveMigrationTests {
    @Test func roundTripCurrentSchema() throws {
        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        var save = SaveGame.newGame()
        save.flags["ch001.awake"] = true
        save.inventory = ["item.moonStone"]
        try store.save(save)
        let loaded = try store.load()
        #expect(loaded.saveSchemaVersion == 1)
        #expect(loaded.flags["ch001.awake"] == true)
        #expect(loaded.inventory == ["item.moonStone"])
        #expect(loaded.chapterId == "v1.ch000")
    }

    @Test func migratesSchemaZeroIntegerChapter() throws {
        let v0 = SaveGameV0(
            saveSchemaVersion: 0,
            chapter: 1,
            flags: ["ch000.completed": true],
            inventory: ["item.scrap"]
        )
        let data = try JSONEncoder().encode(v0)
        let migrated = try SaveMigrator().migrate(data: data)
        #expect(migrated.saveSchemaVersion == 1)
        #expect(migrated.chapterId == "v1.ch001")
        #expect(migrated.flags["ch000.completed"] == true)
        #expect(migrated.inventory == ["item.scrap"])
        #expect(migrated.legacy["migratedFrom"] == "0")
        #expect(migrated.legacy["v0.chapter"] == "1")
        #expect(migrated.sceneId == "scene.ch001.cocoon")
        #expect(migrated.currentPlaceId == "place.ch001.void")
    }

    @Test func restoredSchemaZeroChapterOneCanContinuePlay() throws {
        let v0 = SaveGameV0(
            saveSchemaVersion: 0,
            chapter: 1,
            flags: ["ch000.completed": true],
            inventory: []
        )
        let data = try JSONEncoder().encode(v0)
        let migrated = try SaveMigrator().migrate(data: data)
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.restore(migrated)

        #expect(session.save.chapterId == "v1.ch001")
        #expect(session.save.sceneId == "scene.ch001.cocoon")
        #expect(session.save.currentPlaceId == "place.ch001.void")
        let snapshot = session.snapshot()
        #expect(snapshot.scene?.id == "scene.ch001.cocoon")
        #expect(snapshot.visibleHotspots.contains(where: { $0.id == "hotspot.ch001.lightBands" }))
        #expect(snapshot.visibleActions.contains(where: { $0.id == "action.ch001.wake" }))

        session.inspect(hotspotId: "hotspot.ch001.lightBands")
        session.perform(actionId: "action.ch001.wake")
        #expect(session.save.sceneId == "scene.ch001.bonePlain")
        #expect(session.save.currentPlaceId == "place.ch001.bonePlain")
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch001.hands" }))
    }

    @Test func restoreRepairsMismatchedSceneForMigratedChapter() throws {
        let content = try BundleContentLoader().loadCatalog()
        var broken = SaveGame.newGame()
        broken.chapterId = "v1.ch001"
        broken.sceneId = "scene.ch000.wedge"
        broken.currentPlaceId = "place.ch000.wedge"
        let session = GameSession(content: content)
        session.restore(broken)
        #expect(session.save.sceneId == "scene.ch001.cocoon")
        #expect(session.snapshot().scene?.id == "scene.ch001.cocoon")
        session.perform(actionId: "action.ch001.wake")
        #expect(session.save.sceneId == "scene.ch001.bonePlain")
    }

    @Test func rejectsUnknownFutureSchema() throws {
        let payload = Data(#"{"saveSchemaVersion":99}"#.utf8)
        #expect(throws: SaveError.unsupportedSchema(99)) {
            try SaveMigrator().migrate(data: payload)
        }
    }
}
