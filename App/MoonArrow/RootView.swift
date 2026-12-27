import SwiftUI
import MoonArrowEngine

struct RootView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        NavigationStack {
            Group {
                if let error = model.loadError {
                    Text(error)
                        .padding()
                } else {
                    switch model.route {
                    case .title:
                        TitleView()
                    case .overview:
                        ChapterOverviewView()
                    case .play:
                        PlayView()
                    case .journal:
                        JournalView()
                    case .chapterDetail(let id):
                        ChapterDetailView(chapterId: id)
                    case .recordLab:
                        RecordLabView()
                    }
                }
            }
            .navigationBarTitleDisplayMode(.inline)
        }
        .tint(Color(red: 0.45, green: 0.62, blue: 0.82))
    }
}

struct TitleView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        VStack(spacing: 24) {
            Spacer()
            Text("月矢")
                .font(.largeTitle.weight(.semibold))
            Text("第一大章　第一節（探索篇）")
                .font(.subheadline)
                .foregroundStyle(.secondary)
            Text("以當下視角觀察。記錄只保存已親歷之事。")
                .font(.footnote)
                .foregroundStyle(.secondary)
                .multilineTextAlignment(.center)
                .padding(.horizontal)
            Spacer()
            VStack(spacing: 12) {
                Button("新遊戲") { model.startNewGame() }
                    .buttonStyle(.borderedProminent)
                    .accessibilityIdentifier("newGame")
                Button("繼續") { model.continueGame() }
                    .buttonStyle(.bordered)
                    .disabled(!model.hasSave)
                    .accessibilityIdentifier("continueGame")
                Button("章節總覽") { model.route = .overview }
                    .accessibilityIdentifier("chapterOverview")
            }
            Spacer()
        }
        .padding()
        .navigationTitle("月矢")
    }
}

struct ChapterOverviewView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        List {
            if let catalog = model.session?.content.catalog {
                Section("遊戲分節") {
                    ForEach(catalog.gameSections) { section in
                        VStack(alignment: .leading, spacing: 4) {
                            Text("\(section.title)　\(section.subtitle)")
                            Text("Ch.\(String(format: "%02d", section.chapterStart))～Ch.\(String(format: "%02d", section.chapterEnd))")
                                .font(.caption)
                                .foregroundStyle(.secondary)
                        }
                    }
                }
                ForEach(catalog.arcs) { arc in
                    Section("\(arc.title)") {
                        ForEach(catalog.chapters.filter { $0.arcId == arc.id }) { chapter in
                            Button {
                                model.openChapter(chapter)
                            } label: {
                                HStack {
                                    VStack(alignment: .leading, spacing: 4) {
                                        Text("Ch.\(String(format: "%02d", chapter.index))　\(chapter.titleFromOutline)")
                                            .foregroundStyle(.primary)
                                        Text(statusText(chapter))
                                            .font(.caption)
                                            .foregroundStyle(.secondary)
                                    }
                                    Spacer()
                                    if chapter.isPlayable {
                                        Text("可玩")
                                            .font(.caption)
                                            .foregroundStyle(.blue)
                                    }
                                }
                            }
                            .accessibilityIdentifier("chapter-\(chapter.id)")
                        }
                    }
                }
            }
        }
        .navigationTitle("章節總覽")
        .toolbar {
            ToolbarItem(placement: .topBarLeading) {
                Button("主畫面") { model.route = .title }
            }
            ToolbarItem(placement: .topBarTrailing) {
                Button("記錄讀取") { model.route = .recordLab }
            }
        }
    }

    private func statusText(_ chapter: ChapterRecord) -> String {
        switch chapter.playableState {
        case .playable:
            return "可玩　\(chapter.contentStatus.rawValue)"
        case .indexedNotInteractive:
            return "資料包已掛載，互動尚未接入"
        case .bodyUnavailable:
            return "正文未接入"
        case .outlineSlot:
            return "綱要槽，不可玩"
        case .reservedSlot:
            return "卷末保留，內容尚未定稿"
        }
    }
}

struct ChapterDetailView: View {
    @Environment(AppModel.self) private var model
    let chapterId: String

    var body: some View {
        let chapter = model.session?.content.chapter(id: chapterId)
        ScrollView {
            VStack(alignment: .leading, spacing: 12) {
                Text(chapter?.titleFromOutline ?? "")
                    .font(.title2)
                Text(chapter?.notes ?? "")
                    .foregroundStyle(.secondary)
                if let core = chapter?.outlineCore, !core.isEmpty {
                    Text("總綱核心（索引，非可玩對白）")
                        .font(.headline)
                    ForEach(core, id: \.self) { line in
                        Text("・\(line)")
                    }
                }
                if chapter?.playableState == .indexedNotInteractive {
                    Text("本章尚未做成完整互動。此處不提供替代對白。")
                        .foregroundStyle(.secondary)
                }
            }
            .padding()
        }
        .navigationTitle(chapterId)
        .toolbar {
            ToolbarItem(placement: .topBarLeading) {
                Button("返回總覽") { model.route = .overview }
            }
        }
    }
}

struct PlayView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        let snap = model.snapshot
        ScrollView {
            VStack(alignment: .leading, spacing: 16) {
                Text(snap?.viewpointLabel ?? "")
                    .font(.caption)
                    .foregroundStyle(.secondary)
                Text(snap?.partySummary ?? "")
                    .font(.caption)
                    .foregroundStyle(.secondary)
                Text(snap?.scene?.title ?? snap?.chapter.titleFromOutline ?? "")
                    .font(.title2)
                ForEach(snap?.narration ?? [], id: \.self) { line in
                    Text(line)
                }
                if let message = snap?.lastMessage, !message.isEmpty {
                    Text(message)
                        .padding(8)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .background(Color.secondary.opacity(0.12))
                }
                Text("侵蝕：\(snap?.erosionSummary ?? "")")
                    .font(.footnote)
                    .foregroundStyle(.secondary)

                if snap?.firstSectionComplete == true {
                    VStack(alignment: .leading, spacing: 8) {
                        Text("第一大章探索暫告段落")
                            .font(.headline)
                        Text(snap?.firstSectionClosingText ?? "後續章回（Ch.26 起）待原著匯入。存檔已保留。")
                        Text("Ch.00～Ch.25 皆可於總覽回看。")
                            .font(.footnote)
                            .foregroundStyle(.secondary)
                    }
                    .padding(12)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .background(Color.secondary.opacity(0.12))
                    .accessibilityIdentifier("sectionComplete")
                }

                if let hotspots = snap?.visibleHotspots, !hotspots.isEmpty {
                    Text("調查")
                        .font(.headline)
                    ForEach(hotspots) { hotspot in
                        Button(hotspot.name) {
                            model.inspect(hotspot.id)
                        }
                        .buttonStyle(.bordered)
                        .accessibilityIdentifier("hotspot-\(hotspot.id)")
                    }
                }

                if let actions = snap?.visibleActions, !actions.isEmpty {
                    Text("行動")
                        .font(.headline)
                    ForEach(actions) { action in
                        Button(action.title) {
                            model.perform(action.id)
                        }
                        .buttonStyle(.borderedProminent)
                        .accessibilityIdentifier("action-\(action.id)")
                    }
                }

                if let recordIds = snap?.visibleRecordIds, !recordIds.isEmpty {
                    Text("地方＋東西")
                        .font(.headline)
                    Text("讀取需要同時滿足場域與錨點。條件不足則中斷，不補完。")
                        .font(.footnote)
                        .foregroundStyle(.secondary)
                    ForEach(recordIds, id: \.self) { recordId in
                        Button("以月之石讀取") {
                            model.attemptRecordRead(recordId)
                        }
                        .buttonStyle(.bordered)
                        .accessibilityIdentifier("record-\(recordId)")
                    }
                    if let result = model.lastReadResult {
                        Text(result.status == .recorded ? "讀取留下殘句" : "讀取中斷")
                            .font(.subheadline)
                        if !result.interruptionReason.isEmpty {
                            Text(result.interruptionReason)
                        }
                        ForEach(result.displayedFragments, id: \.self) { line in
                            Text(line)
                        }
                    }
                }
            }
            .padding()
        }
        .navigationTitle("探索")
        .toolbar {
            ToolbarItem(placement: .topBarLeading) {
                Button("總覽") { model.route = .overview }
            }
            ToolbarItemGroup(placement: .topBarTrailing) {
                Button("記錄本") { model.route = .journal }
                    .accessibilityIdentifier("journal")
                Button("存檔") { model.saveNow() }
                    .accessibilityIdentifier("save")
                Button("讀檔") { model.loadNow() }
                    .accessibilityIdentifier("load")
            }
        }
    }
}

struct JournalView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        List {
            Section("已親歷記錄") {
                let entries = model.snapshot?.journal ?? []
                if entries.isEmpty {
                    Text("尚無記錄。")
                        .foregroundStyle(.secondary)
                }
                ForEach(entries) { entry in
                    VStack(alignment: .leading, spacing: 6) {
                        Text(entry.title).font(.headline)
                        Text(entry.body)
                    }
                    .padding(.vertical, 4)
                }
            }
            Section("當下可知") {
                let facts = model.session?.visibleCodexFacts() ?? []
                if facts.isEmpty {
                    Text("沒有可顯示的圖鑑條目。")
                        .foregroundStyle(.secondary)
                }
                ForEach(facts) { fact in
                    Text(fact.text)
                }
            }
        }
        .navigationTitle("記錄本")
        .toolbar {
            ToolbarItem(placement: .topBarLeading) {
                Button("返回") { model.route = .play }
            }
        }
    }
}

struct RecordLabView: View {
    @Environment(AppModel.self) private var model

    var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            Text("地方＋東西")
                .font(.title2)
            Text("此處驗證記錄規則。讀取樣本只使用資料包中的殘句，不補完。")
                .foregroundStyle(.secondary)
            Button("條件不足：僅有月之石、不在對應場域") {
                model.attemptSampleRead(
                    placeOverride: "place.ch001.bonePlain",
                    inventoryOverride: ["item.moonStone"]
                )
            }
            .buttonStyle(.bordered)
            Button("條件不足：在晶窟、沒有月之石") {
                model.attemptSampleRead(
                    placeOverride: "place.ch002.crystalCave",
                    inventoryOverride: []
                )
            }
            .buttonStyle(.bordered)
            Button("條件滿足：晶窟＋月之石") {
                model.attemptSampleRead(
                    placeOverride: "place.ch002.crystalCave",
                    inventoryOverride: ["item.moonStone"]
                )
            }
            .buttonStyle(.borderedProminent)
            if let result = model.lastReadResult {
                Text(result.status == .recorded ? "讀取留下殘句" : "讀取中斷")
                    .font(.headline)
                if !result.interruptionReason.isEmpty {
                    Text(result.interruptionReason)
                }
                ForEach(result.displayedFragments, id: \.self) { line in
                    Text(line)
                }
            }
            Spacer()
        }
        .padding()
        .navigationTitle("記錄讀取")
        .toolbar {
            ToolbarItem(placement: .topBarLeading) {
                Button("返回總覽") { model.route = .overview }
            }
        }
    }
}
