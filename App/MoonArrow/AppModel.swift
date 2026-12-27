import Foundation
import MoonArrowEngine
import Observation

@Observable
final class AppModel {
    var loadError: String?
    var session: GameSession?
    var route: Route = .title
    var snapshot: SessionSnapshot?
    var hasSave = false
    var lastReadResult: RecordReadResult?

    private var store: FileSaveStore?

    enum Route: Equatable {
        case title
        case overview
        case play
        case journal
        case chapterDetail(String)
        case recordLab
    }

    init() {
        bootstrap()
    }

    func bootstrap() {
        do {
            let content = try MoonArrowEngine.loadDefaultContent()
            session = GameSession(content: content)
            let dir = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask)[0]
                .appendingPathComponent("MoonArrowSaves", isDirectory: true)
            store = FileSaveStore(directory: dir)
            hasSave = store?.hasSave() ?? false
            refresh()
        } catch {
            loadError = error.localizedDescription
        }
    }

    func startNewGame() {
        session?.startNewGame()
        persistIfPossible()
        route = .play
        refresh()
    }

    func continueGame() {
        guard let store, store.hasSave() else { return }
        do {
            let save = try store.load()
            session?.restore(save)
            route = .play
            refresh()
        } catch {
            loadError = error.localizedDescription
        }
    }

    func saveNow() {
        persistIfPossible()
        refresh()
    }

    func loadNow() {
        continueGame()
    }

    func inspect(_ id: String) {
        session?.inspect(hotspotId: id)
        persistIfPossible()
        refresh()
    }

    func attemptRecordRead(_ recordId: String) {
        lastReadResult = session?.attemptRecordRead(recordId: recordId)
        persistIfPossible()
        refresh()
    }

    func perform(_ id: String) {
        session?.perform(actionId: id)
        persistIfPossible()
        refresh()
    }

    func attemptSampleRead(placeOverride: String?, inventoryOverride: [String]?) {
        guard let session else { return }
        lastReadResult = RecordReadSample.evaluate(
            content: session.content,
            placeId: placeOverride ?? "",
            inventory: inventoryOverride ?? []
        )
        refresh()
    }

    func openChapter(_ chapter: ChapterRecord) {
        if chapter.isPlayable {
            if session?.save.chapterId != chapter.id {
                let completed = session?.save.completedChapterIds ?? []
                let previousId = chapter.index == 0 ? nil : String(format: "v1.ch%03d", chapter.index - 1)
                let allowed = chapter.id == "v1.ch000"
                    || chapter.id == session?.save.chapterId
                    || completed.contains(chapter.id)
                    || (previousId != nil && completed.contains(previousId!))
                if allowed {
                    var save = session?.save ?? .newGame()
                    save.chapterId = chapter.id
                    ChapterProgress.applyDefaultEntry(to: &save)
                    session?.restore(save)
                }
            }
            route = .play
            refresh()
        } else {
            route = .chapterDetail(chapter.id)
        }
    }

    func refresh() {
        snapshot = session?.snapshot()
        hasSave = store?.hasSave() ?? false
    }

    private func persistIfPossible() {
        guard let session, let store else { return }
        try? store.save(session.save)
        hasSave = true
    }
}
