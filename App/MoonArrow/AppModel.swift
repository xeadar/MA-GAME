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

    func perform(_ id: String) {
        session?.perform(actionId: id)
        persistIfPossible()
        refresh()
    }

    func attemptSampleRead(placeOverride: String?, inventoryOverride: [String]?) {
        guard let session else { return }
        if let placeOverride {
            session.restore(modifiedPlace(session.save, place: placeOverride, inventory: inventoryOverride))
        }
        lastReadResult = session.attemptRecordRead(recordId: "record.ch002.moonStone.sample")
        persistIfPossible()
        refresh()
    }

    func openChapter(_ chapter: ChapterRecord) {
        if chapter.isPlayable {
            if session?.save.chapterId != chapter.id {
                // 僅允許進入已可玩且進度允許的開場章。
                if chapter.id == "v1.ch000" || session?.save.completedChapterIds.contains("v1.ch000") == true || chapter.id == session?.save.chapterId {
                    var save = session?.save ?? .newGame()
                    save.chapterId = chapter.id
                    if chapter.id == "v1.ch000" {
                        save.sceneId = "scene.ch000.wedge"
                        save.currentPlaceId = "place.ch000.wedge"
                    } else if chapter.id == "v1.ch001" {
                        save.sceneId = "scene.ch001.cocoon"
                        save.currentPlaceId = "place.ch001.void"
                    }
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

    private func modifiedPlace(_ save: SaveGame, place: String, inventory: [String]?) -> SaveGame {
        var next = save
        next.currentPlaceId = place
        if let inventory {
            next.inventory = inventory
        }
        return next
    }
}
