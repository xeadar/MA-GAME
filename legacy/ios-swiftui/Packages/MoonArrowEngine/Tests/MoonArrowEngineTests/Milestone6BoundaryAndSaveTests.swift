import Foundation
import Testing
@testable import MoonArrowEngine

struct Milestone6BoundaryAndSaveTests {
    @Test func chapterTwentyOneToTwentyFivePacksAndScriptsLoad() throws {
        let content = try BundleContentLoader().loadCatalog()
        for index in 21...25 {
            let chapter = try #require(content.chapter(id: ChapterID.v1(index)))
            #expect(chapter.isPlayable)
            #expect(content.script(for: chapter) != nil)
            let pack = try #require(content.dataPacks["v1.pack.ch\(String(format: "%03d", index))"])
            #expect(pack.interactive)
            #expect(pack.formatVersion == 1)
            #expect(!pack.records.isEmpty)
        }
        #expect(content.chapter(id: "v1.ch026")?.isPlayable == false)
        #expect(content.dataPacks["v1.pack.ch026"] == nil || content.dataPacks["v1.pack.ch026"]?.interactive == false)
        #expect(content.dataPacks["v1.pack.ch021"]?.records.first?.id == "record.ch021.menu")
        #expect(content.dataPacks["v1.pack.ch022"]?.records.first?.placeId == "place.ch022.workshop")
        #expect(content.dataPacks["v1.pack.ch025"]?.records.first?.id == "record.ch025.dutyBoard")
        #expect(content.dataPacks["v1.pack.ch022"]?.items.contains(where: { $0.id == "item.eggShaped" && $0.playerVisibleName == "蛋形物" }) == true)
    }

    @Test func knowledgeBoundaryHoldsThroughChapter25() throws {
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
        PlaythroughSupport.finishChapter21(session)
        PlaythroughSupport.finishChapter22(session)
        PlaythroughSupport.finishChapter23(session)
        PlaythroughSupport.finishChapter24(session)
        PlaythroughSupport.finishChapter25(session)

        let facts = session.visibleCodexFacts()
        #expect(facts.contains(where: { $0.layer == .author }) == false)
        #expect(facts.contains(where: { $0.text.contains("傑西卡即露露的導師") }) == false)
        #expect(facts.contains(where: { $0.text.contains("露露納德已死") }) == false)
        #expect(facts.contains(where: { $0.text.contains("1998") }) == false)
        #expect(facts.contains(where: { $0.text.contains("天音") }) == false)
        #expect(facts.contains(where: { $0.id == "fact.character.enteredValzan" }))
        #expect(facts.contains(where: { $0.id == "fact.character.jessicaNamedInScroll" }))
        #expect(facts.contains(where: { $0.id == "fact.character.mentorMemoryGap" }))
        #expect(facts.contains(where: { $0.id == "fact.character.stillVisitors" }))
        #expect(facts.contains(where: { $0.id == "fact.character.wolfMemberMissing" }))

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
        #expect(blob.contains("一千八百年") || session.snapshot().journal.contains(where: { $0.body.contains("一千八百年") }))

        let laterTexts = ["v1.script.ch021", "v1.script.ch022", "v1.script.ch023", "v1.script.ch024", "v1.script.ch025"]
            .compactMap { content.scripts[$0] }
            .flatMap(\.scenes)
            .flatMap { scene in
                scene.hotspots.map(\.inspectText) + scene.actions.map(\.resultText) + scene.narration
            }
            .joined()
        let moonStoneLines = laterTexts.split(separator: "。").filter { $0.contains("月之石") }
        for line in moonStoneLines {
            #expect(line.contains("發熱") == false)
        }
        #expect(laterTexts.contains("反光只亮了一瞬"))
        #expect(laterTexts.contains("極細的淡藍微光") || laterTexts.contains("細微光澤"))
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
        PlaythroughSupport.finishChapter16(session)
        PlaythroughSupport.finishChapter17(session)
        PlaythroughSupport.finishChapter18(session)
        PlaythroughSupport.finishChapter19(session)
        PlaythroughSupport.finishChapter20(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.enteredValzan" }) == false)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.jessicaNamedInScroll" }) == false)

        PlaythroughSupport.finishChapter21(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.enteredValzan" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.moonStoneGleamCup" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.jessicaNamedInScroll" }) == false)

        PlaythroughSupport.finishChapter22(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.jessicaNamedInScroll" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.autherveinNamed" }) == false)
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
        PlaythroughSupport.finishChapter16(session)
        PlaythroughSupport.finishChapter17(session)
        PlaythroughSupport.finishChapter18(session)
        PlaythroughSupport.finishChapter19(session)
        PlaythroughSupport.finishChapter20(session)
        #expect(session.save.chapterId == "v1.ch021")

        let wrongPlace = session.attemptRecordRead(recordId: "record.ch021.menu")
        #expect(wrongPlace.status == .interrupted)
        #expect(wrongPlace.interruptionReason.contains("場域"))
        #expect(wrongPlace.displayedFragments.last == "……")

        session.inspect(hotspotId: "hotspot.ch021.rememberUnread")
        session.inspect(hotspotId: "hotspot.ch021.gateGuard")
        session.inspect(hotspotId: "hotspot.ch021.lookBackBoard")
        session.perform(actionId: "action.ch021.toStreet")
        session.inspect(hotspotId: "hotspot.ch021.unreadSigns")
        session.inspect(hotspotId: "hotspot.ch021.crackedSign")
        session.perform(actionId: "action.ch021.toTavern")
        let recorded = session.attemptRecordRead(recordId: "record.ch021.menu")
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments[0] == "裂杯。木牌上的數字。")
        #expect(recorded.displayedFragments.contains("……"))

        PlaythroughSupport.finishChapter21(session)
        session.inspect(hotspotId: "hotspot.ch022.hideNecklace")
        session.inspect(hotspotId: "hotspot.ch022.lodgingOffer")
        session.inspect(hotspotId: "hotspot.ch022.decideFollow")
        session.perform(actionId: "action.ch022.toStreet")
        session.inspect(hotspotId: "hotspot.ch022.elfEars")
        session.inspect(hotspotId: "hotspot.ch022.arriveHouse")
        session.perform(actionId: "action.ch022.toGuest")
        let arrayWrong = session.attemptRecordRead(recordId: "record.ch022.array")
        #expect(arrayWrong.status == .interrupted)
        session.inspect(hotspotId: "hotspot.ch022.checkEgg")
        session.perform(actionId: "action.ch022.toWorkshop")
        let array = session.attemptRecordRead(recordId: "record.ch022.array")
        #expect(array.status == .recorded)
        #expect(array.displayedFragments.contains("……"))
    }

    @Test func saveAndLoadAcrossChapterTwentyTwoKeepsEggAndErosion() throws {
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
        PlaythroughSupport.finishChapter21(session)
        session.inspect(hotspotId: "hotspot.ch022.hideNecklace")
        session.inspect(hotspotId: "hotspot.ch022.lodgingOffer")
        session.inspect(hotspotId: "hotspot.ch022.decideFollow")
        session.perform(actionId: "action.ch022.toStreet")

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)

        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.chapterId == "v1.ch022")
        #expect(restored.save.sceneId == "scene.ch022.nightStreet")
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(restored.save.inventory.contains("item.eggShaped"))
        #expect(restored.save.inventory.contains("item.grayCloth"))
        #expect(restored.save.erosionState.wrappedInCloth)
        #expect(restored.save.party.contains("char.lulunarde"))
        #expect(restored.snapshot().viewpointLabel == "視角：希拉達")
    }

    @Test func completedChapterTwentySaveAdvancesIntoChapterTwentyOne() throws {
        let content = try BundleContentLoader().loadCatalog()
        var save = SaveGame.newGame()
        save.chapterId = "v1.ch020"
        save.sceneId = "scene.ch020.bountyBoard"
        save.currentPlaceId = "place.ch020.bountyBoard"
        save.completedChapterIds = (0...20).map { String(format: "v1.ch%03d", $0) }
        save.flags["ch020.completed"] = true
        save.flags["ch03.rememberedName"] = true
        save.flags["lulu.present"] = true
        save.party = ["char.shirada", "char.lulunarde"]
        save.inventory = ["item.moonStone", "item.badge30101", "item.eggShaped", "item.travelPack", "item.grayCloth"]
        save.erosionState.metalizedFingers = ["右手食指", "右手中指"]
        save.erosionState.wrappedInCloth = true
        save.erosionState.detectedRateText = "1.1%"
        let session = GameSession(content: content)
        session.restore(save)
        #expect(session.save.chapterId == "v1.ch021")
        #expect(session.save.sceneId == "scene.ch021.southGate")
        #expect(session.save.inventory.contains("item.moonStone"))
        #expect(session.save.inventory.contains("item.eggShaped"))
        #expect(session.snapshot().visibleHotspots.contains(where: { $0.id == "hotspot.ch021.rememberUnread" }))
        #expect(session.snapshot().viewpointLabel == "視角：希拉達")
        #expect(session.snapshot().firstSectionComplete == false)
    }

    @Test func completedChapterTwentyFiveKeepsSaveAndShowsSectionClose() throws {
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
        PlaythroughSupport.finishChapter21(session)
        PlaythroughSupport.finishChapter22(session)
        PlaythroughSupport.finishChapter23(session)
        PlaythroughSupport.finishChapter24(session)
        PlaythroughSupport.finishChapter25(session)

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)
        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.completedChapterIds.contains("v1.ch025"))
        #expect(restored.save.chapterId == "v1.ch025")
        #expect(restored.snapshot().firstSectionComplete)
        #expect(restored.snapshot().firstSectionClosingText.contains("待原著匯入"))
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(content.chapter(id: "v1.ch026")?.playableState == .bodyUnavailable)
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
                encounterId: "enc.ch025.thunderWolf",
                mode: .observe,
                participants: ["char.shirada", "char.lulunarde"],
                dutyId: "duty.thunderWolf.observe",
                combatProfileId: nil
            )
        )
        #expect(outcome.resolved == false)
        #expect(outcome.summary.contains("尚未接入"))
    }
}
