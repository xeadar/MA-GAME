import Foundation
import Testing
@testable import MoonArrowEngine

struct Milestone4BoundaryAndSaveTests {
    @Test func chapterElevenToFifteenPacksAndScriptsLoad() throws {
        let content = try BundleContentLoader().loadCatalog()
        for index in 11...15 {
            let chapter = try #require(content.chapter(id: ChapterID.v1(index)))
            #expect(chapter.isPlayable)
            #expect(content.script(for: chapter) != nil)
            let pack = try #require(content.dataPacks["v1.pack.ch\(String(format: "%03d", index))"])
            #expect(pack.interactive)
            #expect(pack.formatVersion == 1)
            #expect(!pack.records.isEmpty)
        }
        #expect(content.chapter(id: "v1.ch016")?.isPlayable == true)
        #expect(content.dataPacks["v1.pack.ch016"]?.interactive == true)
        #expect(content.chapter(id: "v1.ch021")?.isPlayable == false)
        #expect(content.dataPacks["v1.pack.ch021"]?.interactive == false)
        #expect(content.dataPacks["v1.pack.ch013"]?.items.contains(where: { $0.id == "item.eggShaped" && $0.playerVisibleName == "蛋形物" }) == true)
    }

    @Test func knowledgeBoundaryHoldsThroughChapter15() throws {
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
        PlaythroughSupport.finishChapter11(session)
        PlaythroughSupport.finishChapter12(session)
        PlaythroughSupport.finishChapter13(session)
        PlaythroughSupport.finishChapter14(session)
        PlaythroughSupport.finishChapter15(session)

        let facts = session.visibleCodexFacts()
        #expect(facts.contains(where: { $0.layer == .author }) == false)
        #expect(facts.contains(where: { $0.text.contains("傑西卡即露露的導師") }) == false)
        #expect(facts.contains(where: { $0.text.contains("露露納德已死") }) == false)
        #expect(facts.contains(where: { $0.text.contains("1998") }) == false)
        #expect(facts.contains(where: { $0.text.contains("天音") }) == false)
        #expect(facts.contains(where: { $0.id == "fact.character.placeAndThing" }))
        #expect(facts.contains(where: { $0.id == "fact.character.arrivedCrackPass" }))
        #expect(facts.contains(where: { $0.id == "fact.character.jessicaUnconfirmed" }))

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
        #expect(blob.contains("蛋形物"))

        let moonStoneTexts = content.scripts.values.flatMap(\.scenes).flatMap { scene in
            scene.hotspots.map(\.inspectText) + scene.actions.map(\.resultText) + scene.narration
        }.joined()
        let moonStoneLines = moonStoneTexts.split(separator: "。").filter { $0.contains("月之石") }
        for line in moonStoneLines {
            #expect(line.contains("發熱") == false)
        }
    }

    @Test func characterFactsUnlockOnlyAfterChapterExperience() throws {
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
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.evacuateCall" }) == false)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.placeAndThing" }) == false)

        PlaythroughSupport.finishChapter11(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.evacuateCall" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.middleFingerMetal" }) == false)

        PlaythroughSupport.finishChapter12(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.middleFingerMetal" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.eggFound" }) == false)
    }

    @Test func placeAnchorReadsInterruptAndKeepMissingFragments() throws {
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

        session.inspect(hotspotId: "hotspot.ch011.pulledBack")
        session.inspect(hotspotId: "hotspot.ch011.briefWake")
        session.inspect(hotspotId: "hotspot.ch011.terminal")
        let recorded = session.attemptRecordRead(recordId: "record.ch011.evacuate")
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments[0] == "撤離觀測區。外部關口、身份校正。")
        #expect(recorded.displayedFragments.contains("……"))

        PlaythroughSupport.finishChapter11(session)
        PlaythroughSupport.finishChapter12(session)
        PlaythroughSupport.finishChapter13(session)

        session.inspect(hotspotId: "hotspot.ch014.cannotCross")
        session.inspect(hotspotId: "hotspot.ch014.findPavilion")
        session.perform(actionId: "action.ch014.enterPavilion")
        session.inspect(hotspotId: "hotspot.ch014.wallMarks")
        session.inspect(hotspotId: "hotspot.ch014.drawMap")
        session.inspect(hotspotId: "hotspot.ch014.jessicaName")
        session.inspect(hotspotId: "hotspot.ch014.moonStoneRecord")
        let mapRead = session.attemptRecordRead(recordId: "record.ch014.mapLines")
        #expect(mapRead.status == .recorded)
        #expect(mapRead.displayedFragments.contains("……"))

        session.inspect(hotspotId: "hotspot.ch014.recordRules")
        session.perform(actionId: "action.ch014.continueTalk")
        session.inspect(hotspotId: "hotspot.ch014.recorderWord")
        session.inspect(hotspotId: "hotspot.ch014.memoryBreak")
        session.inspect(hotspotId: "hotspot.ch014.eggOnMap")
        session.inspect(hotspotId: "hotspot.ch014.redraw")
        session.perform(actionId: "action.ch014.finish")
        #expect(session.save.chapterId == "v1.ch015")

        let wrongPlace = session.attemptRecordRead(recordId: "record.ch015.mapRecall")
        #expect(wrongPlace.status == .interrupted)
        #expect(wrongPlace.interruptionReason.contains("場域"))
        #expect(wrongPlace.displayedFragments.last == "……")
    }

    @Test func saveAndLoadAcrossChapterThirteenKeepsEggAndErosion() throws {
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
        PlaythroughSupport.finishChapter11(session)
        PlaythroughSupport.finishChapter12(session)
        session.inspect(hotspotId: "hotspot.ch013.risingWater")
        session.inspect(hotspotId: "hotspot.ch013.oldPath")
        session.inspect(hotspotId: "hotspot.ch013.findEgg")
        session.inspect(hotspotId: "hotspot.ch013.pullEgg")

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)

        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.chapterId == "v1.ch013")
        #expect(restored.save.inventory.contains("item.eggShaped"))
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(restored.save.erosionState.metalizedFingers.contains("右手中指"))
        #expect(restored.save.party.contains("char.lulunarde"))
        #expect(restored.snapshot().viewpointLabel == "視角：希拉達")
    }

    @Test func completedChapterTenSaveAdvancesIntoChapterEleven() throws {
        let content = try BundleContentLoader().loadCatalog()
        var save = SaveGame.newGame()
        save.chapterId = "v1.ch010"
        save.sceneId = "scene.ch010.standby"
        save.currentPlaceId = "place.ch010.standby"
        save.completedChapterIds = [
            "v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004",
            "v1.ch005", "v1.ch006", "v1.ch007", "v1.ch008", "v1.ch009", "v1.ch010"
        ]
        save.flags["ch010.completed"] = true
        save.flags["ch03.rememberedName"] = true
        save.flags["lulu.present"] = true
        save.party = ["char.shirada", "char.lulunarde"]
        save.inventory = ["item.moonStone", "item.badge30101"]
        save.erosionState.metalizedFingers = ["右手食指"]
        save.erosionState.detectedRateText = "1.1%"
        let session = GameSession(content: content)
        session.restore(save)
        #expect(session.save.chapterId == "v1.ch011")
        #expect(session.save.sceneId == "scene.ch011.standbyBreak")
        #expect(session.save.inventory.contains("item.moonStone"))
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch011.pulledBack" }))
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
    }

    @Test func reservedCombatStillDoesNotPretendBattleExists() {
        let outcome = ReservedCombatModule().resolve(
            EncounterRequest(
                encounterId: "enc.ch011.inspector",
                mode: .observe,
                participants: ["char.shirada", "char.lulunarde"],
                dutyId: "duty.inspector.observeTower",
                combatProfileId: nil
            )
        )
        #expect(outcome.resolved == false)
        #expect(outcome.summary.contains("尚未接入"))
    }
}
