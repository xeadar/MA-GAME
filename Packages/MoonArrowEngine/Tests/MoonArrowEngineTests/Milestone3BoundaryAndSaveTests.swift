import Foundation
import Testing
@testable import MoonArrowEngine

struct Milestone3BoundaryAndSaveTests {
    @Test func chapterSixToTenPacksAndScriptsLoad() throws {
        let content = try BundleContentLoader().loadCatalog()
        for index in 6...10 {
            let chapter = try #require(content.chapter(id: ChapterID.v1(index)))
            #expect(chapter.isPlayable)
            #expect(content.script(for: chapter) != nil)
            let pack = try #require(content.dataPacks["v1.pack.ch\(String(format: "%03d", index))"])
            #expect(pack.interactive)
            #expect(pack.formatVersion == 1)
            #expect(!pack.records.isEmpty)
        }
        #expect(content.chapter(id: "v1.ch011")?.isPlayable == true)
        #expect(content.dataPacks["v1.pack.ch011"]?.interactive == true)
        #expect(content.chapter(id: "v1.ch016")?.isPlayable == true)
        #expect(content.dataPacks["v1.pack.ch016"]?.interactive == true)
        #expect(content.chapter(id: "v1.ch021")?.isPlayable == false)
        #expect(content.dataPacks["v1.pack.ch021"]?.interactive == false)
    }

    @Test func knowledgeBoundaryHoldsThroughChapter10() throws {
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
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.erosionDetect" }) == false)

        PlaythroughSupport.finishChapter06(session)
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.erosionDetect" }))
        #expect(session.visibleCodexFacts().contains(where: { $0.id == "fact.character.skyWithoutMoon" }) == false)
    }

    @Test func placeAnchorReadsInterruptAndKeepMissingFragments() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)
        PlaythroughSupport.finishChapter04(session)
        PlaythroughSupport.finishChapter05(session)

        session.inspect(hotspotId: "hotspot.ch006.shadow")
        session.inspect(hotspotId: "hotspot.ch006.movingLight")
        session.perform(actionId: "action.ch006.followLight")
        session.inspect(hotspotId: "hotspot.ch006.cabinet")
        session.inspect(hotspotId: "hotspot.ch006.jars")
        session.inspect(hotspotId: "hotspot.ch006.hiddenSlot")
        session.perform(actionId: "action.ch006.fleeSmoke")

        let recorded = session.attemptRecordRead(recordId: "record.ch006.terminal")
        #expect(recorded.status == .recorded)
        #expect(recorded.displayedFragments[0] == "侵蝕反應：1.1%")
        #expect(recorded.displayedFragments.contains("……"))

        PlaythroughSupport.finishChapter06(session)
        let wrongPlace = session.attemptRecordRead(recordId: "record.ch006.terminal")
        #expect(wrongPlace.status == .interrupted)
        #expect(wrongPlace.interruptionReason.contains("場域"))

        PlaythroughSupport.finishChapter07(session)
        let missingBadge = session.attemptRecordRead(recordId: "record.ch008.badge30101")
        #expect(missingBadge.status == .interrupted)

        session.inspect(hotspotId: "hotspot.ch008.badge")
        let badgeRead = session.attemptRecordRead(recordId: "record.ch008.badge30101")
        #expect(badgeRead.status == .recorded)
        #expect(badgeRead.displayedFragments[0] == "30101")
        #expect(badgeRead.displayedFragments.joined().contains("導師") == false)
    }

    @Test func saveAndLoadAcrossChapterEightKeepsBadgeAndErosion() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)
        PlaythroughSupport.finishChapter04(session)
        PlaythroughSupport.finishChapter05(session)
        PlaythroughSupport.finishChapter06(session)
        PlaythroughSupport.finishChapter07(session)
        session.inspect(hotspotId: "hotspot.ch008.badge")

        let dir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        let store = FileSaveStore(directory: dir)
        try store.save(session.save)

        let loaded = try store.load()
        let restored = GameSession(content: content)
        restored.restore(loaded)
        #expect(restored.save.chapterId == "v1.ch008")
        #expect(restored.save.inventory.contains("item.badge30101"))
        #expect(restored.save.inventory.contains("item.moonStone"))
        #expect(restored.save.erosionState.detectedRateText == "1.1%")
        #expect(restored.save.party.contains("char.lulunarde"))
        #expect(restored.snapshot().viewpointLabel == "視角：希拉達")
    }

    @Test func reservedCombatStillDoesNotPretendBattleExists() {
        let outcome = ReservedCombatModule().resolve(
            EncounterRequest(
                encounterId: "enc.ch009.inspector",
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
