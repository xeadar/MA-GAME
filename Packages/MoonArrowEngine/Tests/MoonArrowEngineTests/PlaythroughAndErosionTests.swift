import Foundation
import Testing
@testable import MoonArrowEngine

struct PlaythroughAndErosionTests {
    @Test func openingPlaythroughRecordsErosionWithoutAuthorLeak() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.startNewGame()

        session.perform(actionId: "action.ch000.toFront")
        session.inspect(hotspotId: "hotspot.ch000.stele")
        session.perform(actionId: "action.ch000.finish")
        #expect(session.save.chapterId == "v1.ch001")

        session.inspect(hotspotId: "hotspot.ch001.lightBands")
        session.perform(actionId: "action.ch001.wake")
        session.inspect(hotspotId: "hotspot.ch001.bones")
        session.inspect(hotspotId: "hotspot.ch001.hands")
        session.perform(actionId: "action.ch001.hide")
        session.inspect(hotspotId: "hotspot.ch001.beast")
        session.perform(actionId: "action.ch001.walk")
        session.inspect(hotspotId: "hotspot.ch001.cry")
        session.perform(actionId: "action.ch001.approachMirror")
        session.inspect(hotspotId: "hotspot.ch001.mirrors")
        session.perform(actionId: "action.ch001.touchMirror")

        #expect(session.save.erosionState.metalizedFingers.contains("右手食指"))
        #expect(session.save.flags["weapon.form.moonEclipse.fragment"] == true)
        session.inspect(hotspotId: "hotspot.ch001.finger")
        session.perform(actionId: "action.ch001.finish")
        #expect(session.save.completedChapterIds.contains("v1.ch001"))
        #expect(session.save.chapterId == "v1.ch002")

        let journal = session.snapshot().journal.map { $0.title + $0.body }.joined()
        #expect(journal.contains("龍蛋") == false)
        #expect(journal.contains("發熱") == false)
        #expect(journal.contains("天引") == false)
    }

    @Test func reservedCombatDoesNotPretendBattleExists() {
        let outcome = ReservedCombatModule().resolve(
            EncounterRequest(
                encounterId: "enc.sample",
                mode: .partyClash,
                participants: ["char.shirada"],
                dutyId: nil,
                combatProfileId: nil
            )
        )
        #expect(outcome.resolved == false)
        #expect(outcome.summary.contains("尚未接入"))
    }
}
