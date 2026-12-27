import Foundation

public struct SessionSnapshot: Sendable, Equatable {
    public var save: SaveGame
    public var chapter: ChapterRecord
    public var scene: SceneDefinition?
    public var narration: [String]
    public var visibleHotspots: [HotspotDefinition]
    public var visibleActions: [SceneAction]
    public var lastMessage: String
    public var journal: [JournalEntry]
    public var erosionSummary: String
    public var viewpointLabel: String
    public var partySummary: String
    public var visibleRecordIds: [String]
    public var firstSectionComplete: Bool
    public var firstSectionClosingText: String
}

public final class GameSession: @unchecked Sendable {
    public private(set) var content: LoadedContent
    public private(set) var save: SaveGame
    public private(set) var lastMessage: String

    private let knowledge = KnowledgeBoundary()
    private let reader = PlaceAnchorReader()
    private let erosion = ErosionTracker()
    public let combat: any CombatModuleProtocol
    public let audio: any AudioPresentationProtocol
    public let scenePresenter: any ScenePresentationProtocol

    public init(
        content: LoadedContent,
        save: SaveGame = .newGame(),
        combat: any CombatModuleProtocol = ReservedCombatModule(),
        audio: any AudioPresentationProtocol = SilentAudioPresentation(),
        scenePresenter: any ScenePresentationProtocol = TextScenePresenter()
    ) {
        self.content = content
        self.save = save
        self.lastMessage = ""
        self.combat = combat
        self.audio = audio
        self.scenePresenter = scenePresenter
    }

    public func startNewGame() {
        save = .newGame()
        lastMessage = "新的旅程開始。"
        enterCurrentChapterIfPlayable()
    }

    public func restore(_ loaded: SaveGame) {
        save = loaded
        ChapterProgress.normalize(&save, content: content)
        lastMessage = "已讀取存檔。"
    }

    public func snapshot() -> SessionSnapshot {
        let chapter = content.chapter(id: save.chapterId) ?? content.catalog.chapters[0]
        let scene = currentScene()
        return SessionSnapshot(
            save: save,
            chapter: chapter,
            scene: scene,
            narration: scene?.narration ?? [statusNarration(for: chapter)],
            visibleHotspots: visibleHotspots(in: scene),
            visibleActions: visibleActions(in: scene),
            lastMessage: lastMessage,
            journal: knowledge.visibleJournal(save.records),
            erosionSummary: erosion.visibleSummary(save.erosionState),
            viewpointLabel: viewpointLabel(),
            partySummary: partySummary(),
            visibleRecordIds: scene?.recordIds ?? [],
            firstSectionComplete: save.completedChapterIds.contains("v1.ch025")
                || save.flags["section.exploration.complete"] == true,
            firstSectionClosingText: firstSectionClosingText()
        )
    }

    public func inspect(hotspotId: String) {
        guard let scene = currentScene(),
              let hotspot = visibleHotspots(in: scene).first(where: { $0.id == hotspotId }) else {
            lastMessage = "此處目前無法調查。"
            return
        }
        if let required = hotspot.requiresItem, !save.inventory.contains(required) {
            lastMessage = "缺少對應之物，無法繼續。"
            return
        }
        lastMessage = hotspot.inspectText
        markExperienced(hotspot.id)
        revealFacts(hotspot.revealsFactIds)
        applyFlags(hotspot.setsFlags)
        grantItems(hotspot.grantsItems)
        ChapterProgress.syncParty(into: &save)
        if let event = hotspot.erosionEvent {
            save.erosionState = erosion.apply(event: event, to: save.erosionState)
        }
        if let title = hotspot.journalTitle, let body = hotspot.journalBody {
            appendJournal(id: "journal.\(hotspot.id)", title: title, body: body)
        }
        if let next = hotspot.nextSceneId {
            move(to: next)
        }
        audio.playCue("inspect")
    }

    public func perform(actionId: String) {
        guard let scene = currentScene(),
              let action = visibleActions(in: scene).first(where: { $0.id == actionId }) else {
            lastMessage = "此行動目前無法執行。"
            return
        }
        lastMessage = action.resultText
        revealFacts(action.revealsFactIds)
        applyFlags(action.setsFlags)
        grantItems(action.grantsItems)
        ChapterProgress.syncParty(into: &save)
        if let event = action.erosionEvent {
            save.erosionState = erosion.apply(event: event, to: save.erosionState)
        }
        appendJournal(
            id: "journal.action.\(action.id)",
            title: action.title,
            body: action.resultText
        )
        if let next = action.nextSceneId {
            move(to: next)
        }
        if action.completesChapter {
            completeCurrentChapter()
        }
    }

    public func attemptRecordRead(recordId: String) -> RecordReadResult {
        let definition = allRecords().first { $0.id == recordId }
        guard let definition else {
            lastMessage = "沒有對應的記錄。"
            return RecordReadResult(
                status: .interrupted,
                recordId: recordId,
                displayedFragments: ["……"],
                interruptionReason: "沒有對應的記錄。"
            )
        }
        let result = reader.read(
            definition: definition,
            currentPlaceId: save.currentPlaceId,
            inventory: save.inventory,
            moonStonePresent: save.inventory.contains("item.moonStone")
        )
        if result.status == .interrupted {
            lastMessage = result.interruptionReason
            appendJournal(
                id: "journal.read.\(recordId).interrupted",
                title: "讀取中斷",
                body: result.displayedFragments.joined(separator: "\n")
            )
        } else {
            lastMessage = "月之石留下可回看的殘缺記錄。"
            appendJournal(
                id: "journal.read.\(recordId)",
                title: "記錄殘句",
                body: result.displayedFragments.joined(separator: "\n")
            )
        }
        return result
    }

    public func visibleCodexFacts() -> [Fact] {
        return knowledge.visibleFacts(
            from: content.bible.facts,
            flags: save.flags,
            experiencedFactIds: experiencedFactIdsForCodex()
        )
    }

    public func chapterOverview() -> [ChapterRecord] {
        content.catalog.chapters
    }

    private func enterCurrentChapterIfPlayable() {
        guard let chapter = content.chapter(id: save.chapterId),
              let script = content.script(for: chapter) else {
            return
        }
        save.sceneId = script.startSceneId
        if let scene = script.scenes.first(where: { $0.id == script.startSceneId }) {
            save.currentPlaceId = scene.locationId
        }
    }

    private func currentScene() -> SceneDefinition? {
        guard let chapter = content.chapter(id: save.chapterId),
              let script = content.script(for: chapter) else {
            return nil
        }
        return script.scenes.first { $0.id == save.sceneId }
    }

    private func visibleHotspots(in scene: SceneDefinition?) -> [HotspotDefinition] {
        guard let scene else { return [] }
        return scene.hotspots.filter { hotspot in
            hotspot.requiresFlags.allSatisfy { save.flags[$0] == true }
                && hotspot.hiddenIfFlags.allSatisfy { save.flags[$0] != true }
        }
    }

    private func visibleActions(in scene: SceneDefinition?) -> [SceneAction] {
        guard let scene else { return [] }
        return scene.actions.filter { action in
            action.requiresFlags.allSatisfy { save.flags[$0] == true }
                && action.hiddenIfFlags.allSatisfy { save.flags[$0] != true }
        }
    }

    private func applyFlags(_ flags: [String]) {
        for flag in flags {
            save.flags[flag] = true
        }
    }

    private func markExperienced(_ id: String) {
        if !save.experiencedHotspotIds.contains(id) {
            save.experiencedHotspotIds.append(id)
        }
    }

    private func revealFacts(_ ids: [String]) {
        let authorIds = Set(content.bible.facts.filter { $0.layer == .author }.map(\.id))
        for id in ids where !authorIds.contains(id) {
            if !save.experiencedFactIds.contains(id) {
                save.experiencedFactIds.append(id)
            }
        }
    }

    /// 圖鑑只認 fact.*。已親歷熱點／行動所揭示的事實一併納入，作者層仍排除。
    private func experiencedFactIdsForCodex() -> Set<String> {
        var ids = Set(save.experiencedFactIds)
        let experiencedHotspots = Set(save.experiencedHotspotIds)
        let journalIds = Set(save.records.map(\.id))
        for script in content.scripts.values {
            for scene in script.scenes {
                for hotspot in scene.hotspots {
                    if experiencedHotspots.contains(hotspot.id) || journalIds.contains("journal.\(hotspot.id)") {
                        ids.formUnion(hotspot.revealsFactIds)
                    }
                }
                for action in scene.actions where journalIds.contains("journal.action.\(action.id)") {
                    ids.formUnion(action.revealsFactIds)
                }
            }
        }
        let authorIds = Set(content.bible.facts.filter { $0.layer == .author }.map(\.id))
        return ids.subtracting(authorIds)
    }

    private func appendJournal(id: String, title: String, body: String) {
        if save.records.contains(where: { $0.id == id }) {
            return
        }
        save.records.append(
            JournalEntry(
                id: id,
                chapterId: save.chapterId,
                title: title,
                body: body,
                experienced: true
            )
        )
    }

    private func move(to sceneId: String) {
        save.sceneId = sceneId
        if let scene = currentScene() {
            save.currentPlaceId = scene.locationId
        }
    }

    private func completeCurrentChapter() {
        let finishedId = save.chapterId
        if !save.completedChapterIds.contains(finishedId) {
            save.completedChapterIds.append(finishedId)
        }
        if let chapter = content.chapter(id: finishedId) {
            save.flags[String(format: "ch%03d.completed", chapter.index)] = true
        }
        if let nextId = ChapterProgress.nextPlayableChapterId(after: finishedId, content: content) {
            let finishedTitle = content.chapter(id: finishedId)?.titleFromOutline ?? finishedId
            let nextTitle = content.chapter(id: nextId)?.titleFromOutline ?? nextId
            save.chapterId = nextId
            enterCurrentChapterIfPlayable()
            lastMessage = "〈\(finishedTitle)〉已讀。進入〈\(nextTitle)〉。"
        } else if finishedId == "v1.ch025" {
            lastMessage = firstSectionClosingText()
        }
    }

    private func grantItems(_ items: [String]) {
        for item in items where !save.inventory.contains(item) {
            save.inventory.append(item)
        }
    }

    private func statusNarration(for chapter: ChapterRecord) -> String {
        switch chapter.playableState {
        case .playable:
            return chapter.titleFromOutline
        case .indexedNotInteractive:
            return "本章資料包已掛載，互動尚未接入。不提供替代對白。"
        case .bodyUnavailable:
            return "正文未接入。"
        case .outlineSlot:
            return "本章僅有綱要槽，不是可玩劇本。"
        case .reservedSlot:
            return "卷末保留，內容尚未定稿。"
        }
    }

    private func firstSectionClosingText() -> String {
        "第一大章探索暫告段落。後續章回（Ch.26 起）待原著匯入。存檔已保留。"
    }

    private func viewpointLabel() -> String {
        if save.flags["ch03.rememberedName"] == true {
            return "視角：希拉達"
        }
        return "視角：無名旅者"
    }

    private func partySummary() -> String {
        if save.flags["lulu.present"] == true {
            if save.flags["ch03.rememberedName"] == true {
                return "同行：希拉達、露露"
            }
            return "同行：無名旅者、露露"
        }
        return "同行：無名旅者"
    }

    private func allRecords() -> [RecordDefinition] {
        var records: [RecordDefinition] = []
        for script in content.scripts.values {
            records.append(contentsOf: script.records)
        }
        for pack in content.dataPacks.values {
            records.append(contentsOf: pack.records)
        }
        return records
    }
}
