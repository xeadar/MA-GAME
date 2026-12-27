import Foundation
import Testing
@testable import MoonArrowEngine

struct Milestone2BoundaryAndSaveTests {
    @Test func knowledgeBoundaryHoldsThroughChapter05() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)
        PlaythroughSupport.finishChapter04(session)
        PlaythroughSupport.finishChapter05(session)
        PlaythroughSupport.finishChapter06(session)
        PlaythroughSupport.finishChapter07(session)
        PlaythroughSupport.finishChapter08(session)
        PlaythroughSupport.finishChapter09(session)
        PlaythroughSupport.finishChapter10(session)

        let facts = session.visibleCodexFacts()
        #expect(facts.contains(where: { $0.layer == .author }) == false)
        #expect(facts.contains(where: { $0.id == "fact.character.luluName" }))
        #expect(facts.contains(where: { $0.id == "fact.character.azureEyes" }))
        #expect(facts.contains(where: { $0.id == "fact.character.rememberedName" }))
        #expect(facts.contains(where: { $0.id == "fact.character.jessicaName" }))
        #expect(facts.contains(where: { $0.id == "fact.character.erosionDetect" }))
        #expect(facts.contains(where: { $0.id == "fact.character.skyWithoutMoon" }))
        #expect(facts.contains(where: { $0.id == "fact.character.inspectorDuty" }))
        #expect(facts.contains(where: { $0.id == "fact.character.mechSync" }))
        #expect(facts.contains(where: { $0.text.contains("傑西卡即露露的導師") }) == false)
        #expect(facts.contains(where: { $0.text.contains("露露納德已死") }) == false)
        #expect(facts.contains(where: { $0.text.contains("1998") }) == false)
        #expect(facts.contains(where: { $0.text.contains("天音") }) == false)

        let blob = session.snapshot().journal.map { $0.title + $0.body }.joined()
            + facts.map(\.text).joined()
            + session.snapshot().narration.joined()
            + session.lastMessage
        #expect(blob.contains("已死") == false)
        #expect(blob.contains("1998") == false)
        #expect(blob.contains("傑西卡即") == false)
        #expect(blob.contains("龍蛋") == false)
        #expect(blob.contains("天引") == false)
        #expect(blob.contains("天音") == false)

        let moonStoneTexts = content.scripts.values.flatMap(\.scenes).flatMap { scene in
            scene.hotspots.map(\.inspectText) + scene.actions.map(\.resultText) + scene.narration
        }.joined()
        #expect(moonStoneTexts.contains("月之石") )
        let moonStoneLines = moonStoneTexts.split(separator: "。").filter { $0.contains("月之石") }
        for line in moonStoneLines {
            #expect(line.contains("發熱") == false)
        }
    }

    @Test func characterFactsUnlockOnlyAfterExperience() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.luluName" }) == false)

        session.inspect(hotspotId: "hotspot.ch002.cry")
        session.perform(actionId: "action.ch002.enterCave")
        session.inspect(hotspotId: "hotspot.ch002.girl")
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.girlInCrystal" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.luluName" }) == false)
    }

    @Test func inPlayPlaceAnchorReadInterruptsAndRecords() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        session.inspect(hotspotId: "hotspot.ch002.cry")
        session.perform(actionId: "action.ch002.enterCave")

        let missingAnchor = session.attemptRecordRead(recordId: "record.ch002.moonStone.sample")
        #expect(missingAnchor.status == .interrupted)
        #expect(missingAnchor.displayedFragments.last == "……")

        session.inspect(hotspotId: "hotspot.ch002.girl")
        session.inspect(hotspotId: "hotspot.ch002.pillar")
        session.perform(actionId: "action.ch002.askHow")
        session.perform(actionId: "action.ch002.smash")
        session.perform(actionId: "action.ch002.pry")
        session.perform(actionId: "action.ch002.dig")
        session.inspect(hotspotId: "hotspot.ch002.pendantHint")
        session.inspect(hotspotId: "hotspot.ch002.pendant")

        let recorded = session.attemptRecordRead(recordId: "record.ch002.moonStone.sample")
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments[0] == "月之石…")
        #expect(recorded.displayedFragments.contains("……"))
        #expect(recorded.displayedFragments.joined().contains("導師") == false)

        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)
        let wrongPlace = session.attemptRecordRead(recordId: "record.ch002.moonStone.sample")
        #expect(wrongPlace.status == .interrupted)
        #expect(wrongPlace.interruptionReason.contains("場域"))
    }

    @Test func saveAndLoadAcrossChaptersKeepsPartyAndErosion() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)

        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.chapterId == "v1.ch004")
        #expect(restored.save.sceneId == "scene.ch004.mouth")
        #expect(restored.save.party.contains("char.lulunarde"))
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(restored.save.erosionState.metalizedFingers.contains("右手食指"))
        #expect(restored.snapshot().viewpointLabel == "視角：希拉達")

        PlaythroughSupport.finishChapter04(restored)
        #expect(restored.save.chapterId == "v1.ch005")
        try store.save(restored.save)
        let again = try store.load()
        #expect(again.chapterId == "v1.ch005")
        #expect(again.erosionState.notes.contains(where: { $0.contains("劇烈發熱") }))
    }

    @Test func completedChapterOneSaveAdvancesIntoChapterTwo() throws {
        let content = try BundleContentLoader().loadCatalog()
        var save = SaveGame.newGame()
        save.chapterId = "v1.ch001"
        save.sceneId = "scene.ch001.mirrorWall"
        save.currentPlaceId = "place.ch001.mirrorWall"
        save.completedChapterIds = ["v1.ch000", "v1.ch001"]
        save.flags["ch001.completed"] = true
        save.erosionState.metalizedFingers = ["右手食指"]
        let session = GameSession(content: content)
        session.restore(save)
        #expect(session.save.chapterId == "v1.ch002")
        #expect(session.save.sceneId == "scene.ch002.dust")
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch002.cry" }))
    }

    @Test func completedChapterFiveSaveAdvancesIntoChapterSix() throws {
        let content = try BundleContentLoader().loadCatalog()
        var save = SaveGame.newGame()
        save.chapterId = "v1.ch005"
        save.sceneId = "scene.ch005.village"
        save.currentPlaceId = "place.ch005.village"
        save.completedChapterIds = ["v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004", "v1.ch005"]
        save.flags["ch005.completed"] = true
        save.flags["ch03.rememberedName"] = true
        save.flags["lulu.present"] = true
        save.party = ["char.shirada", "char.lulunarde"]
        save.inventory = ["item.moonStone"]
        save.erosionState.metalizedFingers = ["右手食指"]
        let session = GameSession(content: content)
        session.restore(save)
        #expect(session.save.chapterId == "v1.ch006")
        #expect(session.save.sceneId == "scene.ch006.villageStart")
        #expect(session.save.inventory.contains("item.moonStone"))
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch006.movingLight" }))
        #expect(session.snapshot().viewpointLabel == "視角：希拉達")
    }

    @Test func schemaZeroStillMigratesAndCanReachLaterEntry() throws {
        let v0 = SaveGameV0(
            saveSchemaVersion: 0,
            chapter: 1,
            flags: ["ch000.completed": true],
            inventory: []
        )
        let data = try JSONEncoder().encode(v0)
        let migrated = try SaveMigrator().migrate(data: data)
        #expect(migrated.saveSchemaVersion == 1)
        #expect(migrated.chapterId == "v1.ch001")
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.restore(migrated)
        #expect(session.save.sceneId == "scene.ch001.cocoon")
        session.perform(actionId: "action.ch001.wake")
        #expect(session.save.sceneId == "scene.ch001.bonePlain")
    }
}
