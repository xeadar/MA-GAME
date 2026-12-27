import Foundation
import Testing
@testable import MoonArrowEngine

struct Milestone5BoundaryAndSaveTests {
    @Test func chapterSixteenToTwentyPacksAndScriptsLoad() throws {
        let content = try BundleContentLoader().loadCatalog()
        for index in 16...20 {
            let chapter = try #require(content.chapter(id: ChapterID.v1(index)))
            #expect(chapter.isPlayable)
            #expect(content.script(for: chapter) != nil)
            let pack = try #require(content.dataPacks["v1.pack.ch\(String(format: "%03d", index))"])
            #expect(pack.interactive)
            #expect(pack.formatVersion == 1)
            #expect(!pack.records.isEmpty)
        }
        #expect(content.chapter(id: "v1.ch021")?.isPlayable == false)
        #expect(content.dataPacks["v1.pack.ch021"]?.interactive == false)
        #expect(content.dataPacks["v1.pack.ch016"]?.items.contains(where: { $0.id == "item.eggShaped" && $0.playerVisibleName == "蛋形物" }) == true)
        #expect(content.dataPacks["v1.pack.ch017"]?.items.contains(where: { $0.id == "item.potteryShards" }) == true)
        #expect(content.dataPacks["v1.pack.ch020"]?.items.contains(where: { $0.id == "item.travelPack" }) == true)
    }

    @Test func knowledgeBoundaryHoldsThroughChapter20() throws {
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
        PlaythroughSupport.finishChapter16(session)
        PlaythroughSupport.finishChapter17(session)
        PlaythroughSupport.finishChapter18(session)
        PlaythroughSupport.finishChapter19(session)
        PlaythroughSupport.finishChapter20(session)

        let facts = session.visibleCodexFacts()
        #expect(facts.contains(where: { $0.layer == .author }) == false)
        #expect(facts.contains(where: { $0.text.contains("傑西卡即露露的導師") }) == false)
        #expect(facts.contains(where: { $0.text.contains("露露納德已死") }) == false)
        #expect(facts.contains(where: { $0.text.contains("1998") }) == false)
        #expect(facts.contains(where: { $0.text.contains("天音") }) == false)
        #expect(facts.contains(where: { $0.id == "fact.character.defenseHoles" }))
        #expect(facts.contains(where: { $0.id == "fact.character.noSuccessor" }))
        #expect(facts.contains(where: { $0.id == "fact.character.lockeJenny" }))
        #expect(facts.contains(where: { $0.id == "fact.character.halfRation" }))
        #expect(facts.contains(where: { $0.id == "fact.character.bountyRecorded" }))
        #expect(facts.contains(where: { $0.id == "fact.character.freeGuildAndCup" }))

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
        #expect(blob.contains("祀月曆") == false)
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
        PlaythroughSupport.finishChapter11(session)
        PlaythroughSupport.finishChapter12(session)
        PlaythroughSupport.finishChapter13(session)
        PlaythroughSupport.finishChapter14(session)
        PlaythroughSupport.finishChapter15(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.defenseHoles" }) == false)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.noSuccessor" }) == false)

        PlaythroughSupport.finishChapter16(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.defenseHoles" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.wallFigure" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.noSuccessor" }) == false)

        PlaythroughSupport.finishChapter17(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.noSuccessor" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.lockeJenny" }) == false)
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
        PlaythroughSupport.finishChapter11(session)
        PlaythroughSupport.finishChapter12(session)
        PlaythroughSupport.finishChapter13(session)
        PlaythroughSupport.finishChapter14(session)
        PlaythroughSupport.finishChapter15(session)
        #expect(session.save.chapterId == "v1.ch016")

        let wrongPlace = session.attemptRecordRead(recordId: "record.ch016.templeRecall")
        #expect(wrongPlace.status == .interrupted)
        #expect(wrongPlace.interruptionReason.contains("場域"))
        #expect(wrongPlace.displayedFragments.last == "……")

        session.inspect(hotspotId: "hotspot.ch016.enterGap")
        session.inspect(hotspotId: "hotspot.ch016.stoneSlots")
        session.inspect(hotspotId: "hotspot.ch016.eggStuck")
        session.inspect(hotspotId: "hotspot.ch016.clearedPath")
        session.perform(actionId: "action.ch016.toDefense")
        let recorded = session.attemptRecordRead(recordId: "record.ch016.templeRecall")
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments[0] == "懸浮神庭。淡金色輪廓。")
        #expect(recorded.displayedFragments.contains("……"))

        PlaythroughSupport.finishChapter16(session)
        session.inspect(hotspotId: "hotspot.ch017.figureLeaves")
        session.inspect(hotspotId: "hotspot.ch017.noStairs")
        session.inspect(hotspotId: "hotspot.ch017.blackWall")
        session.perform(actionId: "action.ch017.enterRoom")
        let pottery = session.attemptRecordRead(recordId: "record.ch017.pottery")
        #expect(pottery.status == .recorded)
        #expect(pottery.displayedFragments.contains("……"))

        PlaythroughSupport.finishChapter17(session)
        session.inspect(hotspotId: "hotspot.ch018.lockSpeaks")
        session.inspect(hotspotId: "hotspot.ch018.askPurpose")
        session.inspect(hotspotId: "hotspot.ch018.noMemory")
        let plaqueWrong = session.attemptRecordRead(recordId: "record.ch018.plaque")
        #expect(plaqueWrong.status == .interrupted)
        session.perform(actionId: "action.ch018.toPlaque")
        let plaque = session.attemptRecordRead(recordId: "record.ch018.plaque")
        #expect(plaque.status == .recorded)
        #expect(plaque.displayedFragments.contains("……"))
    }

    @Test func saveAndLoadAcrossChapterSeventeenKeepsPotteryAndErosion() throws {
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
        PlaythroughSupport.finishChapter16(session)
        session.inspect(hotspotId: "hotspot.ch017.figureLeaves")
        session.inspect(hotspotId: "hotspot.ch017.noStairs")
        session.inspect(hotspotId: "hotspot.ch017.blackWall")
        session.perform(actionId: "action.ch017.enterRoom")
        session.inspect(hotspotId: "hotspot.ch017.slitWatch")
        session.inspect(hotspotId: "hotspot.ch017.emptyRoom")
        session.inspect(hotspotId: "hotspot.ch017.bootPrints")
        session.inspect(hotspotId: "hotspot.ch017.unreadablePlaque")
        session.inspect(hotspotId: "hotspot.ch017.closedDoor")
        session.inspect(hotspotId: "hotspot.ch017.hiddenNiche")
        session.inspect(hotspotId: "hotspot.ch017.readPottery")

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)

        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.chapterId == "v1.ch017")
        #expect(restored.save.inventory.contains("item.potteryShards"))
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(restored.save.inventory.contains("item.eggShaped"))
        #expect(restored.save.erosionState.notes.contains(where: { $0.contains("割裂痛") }))
        #expect(restored.save.party.contains("char.lulunarde"))
        #expect(restored.snapshot().viewpointLabel == "視角：希拉達")
    }

    @Test func completedChapterFifteenSaveAdvancesIntoChapterSixteen() throws {
        let content = try BundleContentLoader().loadCatalog()
        var save = SaveGame.newGame()
        save.chapterId = "v1.ch015"
        save.sceneId = "scene.ch015.giantGate"
        save.currentPlaceId = "place.ch015.giantGate"
        save.completedChapterIds = [
            "v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004",
            "v1.ch005", "v1.ch006", "v1.ch007", "v1.ch008", "v1.ch009", "v1.ch010",
            "v1.ch011", "v1.ch012", "v1.ch013", "v1.ch014", "v1.ch015"
        ]
        save.flags["ch015.completed"] = true
        save.flags["ch03.rememberedName"] = true
        save.flags["lulu.present"] = true
        save.party = ["char.shirada", "char.lulunarde"]
        save.inventory = ["item.moonStone", "item.badge30101", "item.eggShaped"]
        save.erosionState.metalizedFingers = ["右手食指", "右手中指"]
        save.erosionState.detectedRateText = "1.1%"
        let session = GameSession(content: content)
        session.restore(save)
        #expect(session.save.chapterId == "v1.ch016")
        #expect(session.save.sceneId == "scene.ch016.collapsedGate")
        #expect(session.save.inventory.contains("item.moonStone"))
        #expect(session.save.inventory.contains("item.eggShaped"))
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch016.enterGap" }))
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
                encounterId: "enc.ch020.bountyBoard",
                mode: .observe,
                participants: ["char.shirada", "char.lulunarde"],
                dutyId: "duty.bounty.observe",
                combatProfileId: nil
            )
        )
        #expect(outcome.resolved == false)
        #expect(outcome.summary.contains("尚未接入"))
    }
}
