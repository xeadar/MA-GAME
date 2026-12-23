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
    }

    @Test func rejectsUnknownFutureSchema() throws {
        let payload = Data(#"{"saveSchemaVersion":99}"#.utf8)
        #expect(throws: SaveError.unsupportedSchema(99)) {
            try SaveMigrator().migrate(data: payload)
        }
    }
}
