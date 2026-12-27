import Foundation
import Testing
@testable import MoonArrowEngine

struct ChapterLoadingTests {
    @Test func loadsFullVolumeCatalogWithStableIds() throws {
        let content = try BundleContentLoader().loadCatalog()
        #expect(content.catalog.chapters.count == 121)
        #expect(content.catalog.arcs.count == 7)
        #expect(content.chapter(id: "v1.ch000")?.titleFromOutline == "楔子")
        #expect(content.chapter(id: "v1.ch001")?.titleFromOutline == "甦醒")
        #expect(content.chapter(id: "v1.ch025")?.titleFromOutline == "雷狼")
        #expect(content.chapter(id: "v1.ch054")?.id == "v1.ch054")
        #expect(content.chapter(id: "v1.ch104")?.id == "v1.ch104")
        #expect(content.chapter(id: "v1.ch116")?.contentStatus == .reserved)
        #expect(content.chapter(id: "v1.ch120")?.playableState == .reservedSlot)
    }

    @Test func firstSectionCoversChapter00To25() throws {
        let content = try BundleContentLoader().loadCatalog()
        let section = content.catalog.gameSections.first { $0.id == "v1.section.exploration" }
        #expect(section?.title == "第一大章")
        #expect(section?.subtitle == "第一節（探索篇）")
        #expect(section?.chapterStart == 0)
        #expect(section?.chapterEnd == 25)
        let playable = content.catalog.chapters.filter(\.isPlayable).map(\.id)
        #expect(playable == ["v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004", "v1.ch005"])
    }

    @Test func laterChaptersStayHonestlyUnplayable() throws {
        let content = try BundleContentLoader().loadCatalog()
        #expect(content.chapter(id: "v1.ch006")?.playableState == .indexedNotInteractive)
        #expect(content.chapter(id: "v1.ch025")?.playableState == .indexedNotInteractive)
        #expect(content.chapter(id: "v1.ch026")?.playableState == .bodyUnavailable)
        #expect(content.chapter(id: "v1.ch027")?.playableState == .bodyUnavailable)
        #expect(content.chapter(id: "v1.ch028")?.contentStatus == .outline)
        #expect(content.scripts["v1.script.ch006"] == nil)
        #expect(content.dataPacks["v1.pack.ch006"]?.interactive == false)
        #expect(content.dataPacks["v1.pack.ch013"]?.items.first?.playerVisibleName == "蛋形物")
        #expect(content.chapter(id: "v1.ch002")?.titleFromOutline == "鏡中的求救聲")
        #expect(content.chapter(id: "v1.ch003")?.titleFromOutline == "不知道先生")
        #expect(content.chapter(id: "v1.ch004")?.titleFromOutline == "藍色果實")
        #expect(content.chapter(id: "v1.ch005")?.titleFromOutline == "遠方的燈火")
    }

    @Test func playableScriptsLoadForOpeningChapters() throws {
        let content = try BundleContentLoader().loadCatalog()
        let ch000 = try #require(content.chapter(id: "v1.ch000"))
        let ch001 = try #require(content.chapter(id: "v1.ch001"))
        let ch002 = try #require(content.chapter(id: "v1.ch002"))
        let ch005 = try #require(content.chapter(id: "v1.ch005"))
        #expect(content.script(for: ch000)?.startSceneId == "scene.ch000.wedge")
        #expect(content.script(for: ch001)?.scenes.count == 4)
        #expect(content.script(for: ch002)?.startSceneId == "scene.ch002.dust")
        #expect(content.script(for: ch005)?.startSceneId == "scene.ch005.afterFruit")
        #expect(content.script(for: ch002)?.records.first?.id == "record.ch002.moonStone.sample")
    }
}
