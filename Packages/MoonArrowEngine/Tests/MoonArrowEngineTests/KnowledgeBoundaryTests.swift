import Foundation
import Testing
@testable import MoonArrowEngine

struct KnowledgeBoundaryTests {
    @Test func authorFactsNeverEnterCodexOrJournal() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.startNewGame()
        let visible = session.visibleCodexFacts()
        #expect(visible.contains(where: { $0.layer == .author }) == false)
        #expect(visible.contains(where: { $0.text.contains("輪迴裂隙本身") }) == false)
        #expect(visible.contains(where: { $0.text.contains("露露納德已死") }) == false)
        #expect(visible.contains(where: { $0.text.contains("天音") }) == false)

        let journalText = session.snapshot().journal.map(\.body).joined()
        #expect(journalText.contains("輪迴裂隙本身") == false)
        #expect(journalText.contains("已死") == false)
    }

    @Test func journalOnlyShowsExperiencedEntries() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.startNewGame()
        #expect(session.snapshot().journal.isEmpty)

        session.inspect(hotspotId: "hotspot.ch000.eighthPillar")
        let journal = session.snapshot().journal
        #expect(journal.count == 1)
        #expect(journal[0].experienced == true)
        #expect(journal[0].title == "第八根石柱")
    }

    @Test func unnamedTravelerDoesNotSeeAuthorNameEarly() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.startNewGame()
        #expect(session.snapshot().viewpointLabel == "視角：無名旅者")
        session.inspect(hotspotId: "hotspot.ch000.eighthPillar")
        let blob = session.snapshot().journal.map { $0.title + $0.body }.joined()
        #expect(blob.contains("希拉達") == false)
        #expect(blob.contains("龍蛋") == false)
    }

    @Test func characterFactRequiresExperienceAndRevealFlag() {
        let boundary = KnowledgeBoundary()
        let fact = Fact(
            id: "fact.character.azureEyes",
            layer: .character,
            knownBy: ["char.lulunarde"],
            revealFlag: "ch02.luluSawEyes",
            text: "那雙眼睛是蒼藍色。"
        )
        let hidden = boundary.visibleFacts(from: [fact], flags: [:], experiencedFactIds: [])
        #expect(hidden.isEmpty)
        let stillHidden = boundary.visibleFacts(
            from: [fact],
            flags: ["ch02.luluSawEyes": true],
            experiencedFactIds: []
        )
        #expect(stillHidden.isEmpty)
        let shown = boundary.visibleFacts(
            from: [fact],
            flags: ["ch02.luluSawEyes": true],
            experiencedFactIds: ["fact.character.azureEyes"]
        )
        #expect(shown.count == 1)
    }

    @Test func inspectingHandsRevealsCharacterMemoryFact() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        session.startNewGame()
        session.perform(actionId: "action.ch000.toFront")
        session.perform(actionId: "action.ch000.finish")
        session.perform(actionId: "action.ch001.wake")

        let before = session.visibleCodexFacts()
        #expect(before.contains(where: { $0.id == "fact.character.noMemory" }) == false)
        #expect(before.contains(where: { $0.layer == .author }) == false)

        session.inspect(hotspotId: "hotspot.ch001.hands")
        let after = session.visibleCodexFacts()
        #expect(after.contains(where: { $0.id == "fact.character.noMemory" }))
        #expect(after.contains(where: { $0.text.contains("名字、來處、醒來以前的事，全是空白。") }))
        #expect(after.contains(where: { $0.layer == .author }) == false)
        #expect(after.contains(where: { $0.id == "fact.character.azureEyes" }) == false)
        #expect(after.contains(where: { $0.text.contains("天音") }) == false)
        #expect(session.save.experiencedFactIds.contains("fact.character.noMemory"))
    }
}
