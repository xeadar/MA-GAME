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
        #expect(playable == [
            "v1.ch000", "v1.ch001", "v1.ch002", "v1.ch003", "v1.ch004",
            "v1.ch005", "v1.ch006", "v1.ch007", "v1.ch008", "v1.ch009", "v1.ch010",
            "v1.ch011", "v1.ch012", "v1.ch013", "v1.ch014", "v1.ch015",
            "v1.ch016", "v1.ch017", "v1.ch018", "v1.ch019", "v1.ch020",
            "v1.ch021", "v1.ch022", "v1.ch023", "v1.ch024", "v1.ch025"
        ])
    }

    @Test func laterChaptersStayHonestlyUnplayable() throws {
        let content = try BundleContentLoader().loadCatalog()
        #expect(content.chapter(id: "v1.ch021")?.playableState == .playable)
        #expect(content.chapter(id: "v1.ch025")?.playableState == .playable)
        #expect(content.chapter(id: "v1.ch026")?.playableState == .bodyUnavailable)
        #expect(content.chapter(id: "v1.ch027")?.playableState == .bodyUnavailable)
        #expect(content.chapter(id: "v1.ch028")?.contentStatus == .outline)
        #expect(content.scripts["v1.script.ch021"] != nil)
        #expect(content.dataPacks["v1.pack.ch021"]?.interactive == true)
        #expect(content.dataPacks["v1.pack.ch025"]?.interactive == true)
        #expect(content.dataPacks["v1.pack.ch016"]?.interactive == true)
        #expect(content.dataPacks["v1.pack.ch006"]?.interactive == true)
        #expect(content.dataPacks["v1.pack.ch011"]?.interactive == true)
        #expect(content.dataPacks["v1.pack.ch013"]?.items.contains(where: { $0.playerVisibleName == "蛋形物" }) == true)
        #expect(content.chapter(id: "v1.ch002")?.titleFromOutline == "鏡中的求救聲")
        #expect(content.chapter(id: "v1.ch003")?.titleFromOutline == "不知道先生")
        #expect(content.chapter(id: "v1.ch004")?.titleFromOutline == "藍色果實")
        #expect(content.chapter(id: "v1.ch005")?.titleFromOutline == "遠方的燈火")
        #expect(content.chapter(id: "v1.ch006")?.titleFromOutline == "侵蝕")
        #expect(content.chapter(id: "v1.ch010")?.titleFromOutline == "機械共鳴")
        #expect(content.chapter(id: "v1.ch011")?.titleFromOutline == "逃亡")
        #expect(content.chapter(id: "v1.ch015")?.titleFromOutline == "裂痕關")
        #expect(content.chapter(id: "v1.ch016")?.titleFromOutline == "邊境之門")
        #expect(content.chapter(id: "v1.ch017")?.titleFromOutline == "無人接替")
        #expect(content.chapter(id: "v1.ch018")?.titleFromOutline == "火光")
        #expect(content.chapter(id: "v1.ch019")?.titleFromOutline == "一半")
        #expect(content.chapter(id: "v1.ch020")?.titleFromOutline == "懸賞榜")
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
        let ch006 = try #require(content.chapter(id: "v1.ch006"))
        let ch008 = try #require(content.chapter(id: "v1.ch008"))
        let ch010 = try #require(content.chapter(id: "v1.ch010"))
        #expect(content.script(for: ch006)?.startSceneId == "scene.ch006.villageStart")
        #expect(content.script(for: ch010)?.startSceneId == "scene.ch010.controlAfter")
        #expect(content.script(for: ch008)?.records.first?.anchorItemId == "item.badge30101")
        let ch011 = try #require(content.chapter(id: "v1.ch011"))
        let ch013 = try #require(content.chapter(id: "v1.ch013"))
        let ch015 = try #require(content.chapter(id: "v1.ch015"))
        #expect(content.script(for: ch011)?.startSceneId == "scene.ch011.standbyBreak")
        #expect(content.script(for: ch013)?.startSceneId == "scene.ch013.recessMorning")
        #expect(content.script(for: ch015)?.startSceneId == "scene.ch015.leavePavilion")
        #expect(content.script(for: ch015)?.records.first?.placeId == "place.ch014.pavilion")
        let ch016 = try #require(content.chapter(id: "v1.ch016"))
        let ch018 = try #require(content.chapter(id: "v1.ch018"))
        let ch020 = try #require(content.chapter(id: "v1.ch020"))
        #expect(content.script(for: ch016)?.startSceneId == "scene.ch016.collapsedGate")
        #expect(content.script(for: ch018)?.records.first?.placeId == "place.ch018.plaque")
        #expect(content.script(for: ch020)?.startSceneId == "scene.ch020.cityRoad")
        #expect(content.script(for: ch020)?.records.first?.id == "record.ch020.bounty")
        let ch021 = try #require(content.chapter(id: "v1.ch021"))
        let ch023 = try #require(content.chapter(id: "v1.ch023"))
        let ch025 = try #require(content.chapter(id: "v1.ch025"))
        #expect(content.script(for: ch021)?.startSceneId == "scene.ch021.southGate")
        #expect(content.script(for: ch023)?.startSceneId == "scene.ch023.morningHouse")
        #expect(content.script(for: ch025)?.startSceneId == "scene.ch025.canalAlley")
        #expect(content.script(for: ch025)?.records.first?.id == "record.ch025.dutyBoard")
    }
}
