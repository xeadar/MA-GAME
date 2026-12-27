import Foundation
import Testing
@testable import MoonArrowEngine

struct PlaceAnchorReadTests {
    private let definition = RecordDefinition(
        id: "record.ch002.moonStone.sample",
        placeId: "place.ch002.crystalCave",
        anchorItemId: "item.moonStone",
        fragments: [
            RecordFragment(text: "月之石…", missing: false),
            RecordFragment(text: "", missing: true)
        ],
        missingMask: ["後半句缺失"],
        characterVisible: true
    )

    @Test func successfulReadKeepsMissingFragments() {
        let reader = PlaceAnchorReader()
        let result = reader.read(
            definition: definition,
            currentPlaceId: "place.ch002.crystalCave",
            inventory: ["item.moonStone"],
            moonStonePresent: true
        )
        #expect(result.status == .recorded)
        #expect(result.displayedFragments[0] == "月之石…")
        #expect(result.displayedFragments[1] == "……")
        #expect(result.displayedFragments.joined().contains("導師") == false)
    }

    @Test func missingPlaceInterruptsWithoutCompleting() {
        let reader = PlaceAnchorReader()
        let result = reader.read(
            definition: definition,
            currentPlaceId: "place.ch001.bonePlain",
            inventory: ["item.moonStone"],
            moonStonePresent: true
        )
        #expect(result.status == .interrupted)
        #expect(result.interruptionReason.contains("場域"))
        #expect(result.displayedFragments.last == "……")
    }

    @Test func missingAnchorInterruptsWithoutCompleting() {
        let reader = PlaceAnchorReader()
        let result = reader.read(
            definition: definition,
            currentPlaceId: "place.ch002.crystalCave",
            inventory: [],
            moonStonePresent: false
        )
        #expect(result.status == .interrupted)
        #expect(result.displayedFragments.last == "……")
    }

    @Test func packSampleUsesUnifiedFormat() throws {
        let content = try BundleContentLoader().loadCatalog()
        let pack = try #require(content.dataPacks["v1.pack.ch002"])
        #expect(pack.formatVersion == 1)
        #expect(pack.records.first?.placeId == "place.ch002.crystalCave")
        #expect(pack.records.first?.anchorItemId == "item.moonStone")
        let later = try #require(content.dataPacks["v1.pack.ch006"])
        #expect(later.interactive == true)
        #expect(later.records.first?.id == "record.ch006.terminal")
        let stillLater = try #require(content.dataPacks["v1.pack.ch011"])
        #expect(stillLater.interactive == true)
        #expect(stillLater.records.first?.id == "record.ch011.evacuate")
        let stillPlayable = try #require(content.dataPacks["v1.pack.ch016"])
        #expect(stillPlayable.interactive == true)
        #expect(stillPlayable.records.first?.id == "record.ch016.templeRecall")
        let afterPlayable = try #require(content.dataPacks["v1.pack.ch021"])
        #expect(afterPlayable.interactive == true)
        #expect(afterPlayable.records.first?.id == "record.ch021.menu")
        let lastPlayable = try #require(content.dataPacks["v1.pack.ch025"])
        #expect(lastPlayable.interactive == true)
    }

    @Test func sampleReadDoesNotMutatePlayerSessionOrSaveSlot() throws {
        let content = try BundleContentLoader().loadCatalog()
        let player = GameSession(content: content)
        player.startNewGame()
        player.inspect(hotspotId: "hotspot.ch000.eighthPillar")
        let before = player.save

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(player.save)

        let interrupted = RecordReadSample.evaluate(
            content: content,
            placeId: "place.ch001.bonePlain",
            inventory: ["item.moonStone"]
        )
        #expect(interrupted.status == .interrupted)

        let recorded = RecordReadSample.evaluate(
            content: content,
            placeId: "place.ch002.crystalCave",
            inventory: ["item.moonStone"]
        )
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments.contains("……"))

        #expect(player.save == before)
        let loaded = try store.load()
        #expect(loaded.chapterId == before.chapterId)
        #expect(loaded.sceneId == before.sceneId)
        #expect(loaded.currentPlaceId == before.currentPlaceId)
        #expect(loaded.inventory == before.inventory)
        #expect(loaded.records.map(\.id) == before.records.map(\.id))
        #expect(loaded.inventory.contains("item.moonStone") == false)
    }
}
