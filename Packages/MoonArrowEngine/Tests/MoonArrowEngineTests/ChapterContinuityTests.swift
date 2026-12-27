import Foundation
import Testing
@testable import MoonArrowEngine

enum PlaythroughSupport {
    static func finishOpening(_ session: GameSession) {
        session.startNewGame()
        session.perform(actionId: "action.ch000.toFront")
        session.inspect(hotspotId: "hotspot.ch000.stele")
        session.perform(actionId: "action.ch000.finish")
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
        session.inspect(hotspotId: "hotspot.ch001.finger")
        session.perform(actionId: "action.ch001.finish")
    }

    static func finishChapter02(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch002.finger")
        session.inspect(hotspotId: "hotspot.ch002.cry")
        session.perform(actionId: "action.ch002.enterCave")
        session.inspect(hotspotId: "hotspot.ch002.girl")
        session.inspect(hotspotId: "hotspot.ch002.pillar")
        session.perform(actionId: "action.ch002.askHow")
        session.perform(actionId: "action.ch002.smash")
        session.perform(actionId: "action.ch002.pry")
        session.perform(actionId: "action.ch002.dig")
        session.inspect(hotspotId: "hotspot.ch002.pendantHint")
        session.inspect(hotspotId: "hotspot.ch002.pendant")
        session.perform(actionId: "action.ch002.showPendant")
        session.perform(actionId: "action.ch002.openPillar")
        session.inspect(hotspotId: "hotspot.ch002.luluSelf")
        session.inspect(hotspotId: "hotspot.ch002.azureEyes")
        session.perform(actionId: "action.ch002.givePendant")
        session.inspect(hotspotId: "hotspot.ch002.translucent")
        session.perform(actionId: "action.ch002.toMouth")
        session.inspect(hotspotId: "hotspot.ch002.moon")
        session.perform(actionId: "action.ch002.finish")
    }

    static func finishChapter03(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch003.finger")
        session.perform(actionId: "action.ch003.explainChange")
        session.inspect(hotspotId: "hotspot.ch003.shards")
        session.perform(actionId: "action.ch003.lookMoon")
        session.inspect(hotspotId: "hotspot.ch003.leftHand")
        session.perform(actionId: "action.ch003.testHands")
        session.perform(actionId: "action.ch003.tryPull")
        session.perform(actionId: "action.ch003.shakeHand")
        session.perform(actionId: "action.ch003.rememberName")
        session.inspect(hotspotId: "hotspot.ch003.hungerAsk")
        session.perform(actionId: "action.ch003.finish")
    }

    static func finishChapter04(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch004.noHunger")
        session.perform(actionId: "action.ch004.seekFood")
        session.inspect(hotspotId: "hotspot.ch004.silence")
        session.inspect(hotspotId: "hotspot.ch004.ring")
        session.inspect(hotspotId: "hotspot.ch004.vines")
        session.perform(actionId: "action.ch004.recallJessica")
        session.inspect(hotspotId: "hotspot.ch004.emptySlots")
        session.perform(actionId: "action.ch004.keepWalking")
        session.inspect(hotspotId: "hotspot.ch004.fruit")
        session.inspect(hotspotId: "hotspot.ch004.noRoot")
        session.perform(actionId: "action.ch004.touchFruit")
    }

    static func finishChapter05(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch005.withered")
        session.inspect(hotspotId: "hotspot.ch005.redRing")
        session.perform(actionId: "action.ch005.goNorth")
        session.inspect(hotspotId: "hotspot.ch005.moon")
        session.perform(actionId: "action.ch005.shadowTest")
        session.perform(actionId: "action.ch005.climb")
        session.inspect(hotspotId: "hotspot.ch005.marks")
        session.inspect(hotspotId: "hotspot.ch005.emblem")
        session.perform(actionId: "action.ch005.approachCockpit")
        session.inspect(hotspotId: "hotspot.ch005.greenLight")
        session.perform(actionId: "action.ch005.leaveWreck")
        session.inspect(hotspotId: "hotspot.ch005.emptyVillage")
        session.inspect(hotspotId: "hotspot.ch005.movingLight")
        session.perform(actionId: "action.ch005.finish")
    }

    static func finishChapter06(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch006.shadow")
        session.inspect(hotspotId: "hotspot.ch006.movingLight")
        session.inspect(hotspotId: "hotspot.ch006.noPrints")
        session.perform(actionId: "action.ch006.followLight")
        session.inspect(hotspotId: "hotspot.ch006.room")
        session.inspect(hotspotId: "hotspot.ch006.cabinet")
        session.inspect(hotspotId: "hotspot.ch006.jars")
        session.inspect(hotspotId: "hotspot.ch006.hiddenSlot")
        session.perform(actionId: "action.ch006.fleeSmoke")
        session.inspect(hotspotId: "hotspot.ch006.upperLight")
        session.inspect(hotspotId: "hotspot.ch006.street")
        session.inspect(hotspotId: "hotspot.ch006.stele")
        session.inspect(hotspotId: "hotspot.ch006.terminal")
        session.perform(actionId: "action.ch006.finish")
    }

    static func finishChapter07(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch007.fingerHeat")
        session.inspect(hotspotId: "hotspot.ch007.clearSand")
        session.inspect(hotspotId: "hotspot.ch007.firstRead")
        session.inspect(hotspotId: "hotspot.ch007.copyFail")
        session.perform(actionId: "action.ch007.readDates")
        session.inspect(hotspotId: "hotspot.ch007.year1872")
        session.inspect(hotspotId: "hotspot.ch007.slab")
        session.inspect(hotspotId: "hotspot.ch007.missingShard")
        session.inspect(hotspotId: "hotspot.ch007.laterYears")
        session.inspect(hotspotId: "hotspot.ch007.lastLines")
        session.perform(actionId: "action.ch007.seeTower")
    }

    static func finishChapter08(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch008.tower")
        session.inspect(hotspotId: "hotspot.ch008.badge")
        session.inspect(hotspotId: "hotspot.ch008.badgeTouch")
        session.perform(actionId: "action.ch008.enterTower")
        session.inspect(hotspotId: "hotspot.ch008.rooms")
        session.inspect(hotspotId: "hotspot.ch008.storage")
        session.inspect(hotspotId: "hotspot.ch008.ration")
        session.inspect(hotspotId: "hotspot.ch008.stairs")
        session.perform(actionId: "action.ch008.toObservatory")
        session.inspect(hotspotId: "hotspot.ch008.handle")
        session.inspect(hotspotId: "hotspot.ch008.moonNow")
        session.perform(actionId: "action.ch008.finish")
    }

    static func finishChapter09(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch009.beam")
        session.perform(actionId: "action.ch009.enterControl")
        session.inspect(hotspotId: "hotspot.ch009.tools")
        session.inspect(hotspotId: "hotspot.ch009.lockedDoor")
        session.inspect(hotspotId: "hotspot.ch009.footsteps")
        session.inspect(hotspotId: "hotspot.ch009.inspector")
        session.inspect(hotspotId: "hotspot.ch009.duty")
        session.inspect(hotspotId: "hotspot.ch009.button")
        session.inspect(hotspotId: "hotspot.ch009.core")
        session.inspect(hotspotId: "hotspot.ch009.passBy")
        session.inspect(hotspotId: "hotspot.ch009.voice")
        session.inspect(hotspotId: "hotspot.ch009.label")
        session.perform(actionId: "action.ch009.finish")
    }

    static func finishChapter10(_ session: GameSession) {
        session.inspect(hotspotId: "hotspot.ch010.button")
        session.perform(actionId: "action.ch010.pushDoor")
        session.inspect(hotspotId: "hotspot.ch010.terminalAgain")
        session.inspect(hotspotId: "hotspot.ch010.runes")
        session.inspect(hotspotId: "hotspot.ch010.doors")
        session.inspect(hotspotId: "hotspot.ch010.relief")
        session.perform(actionId: "action.ch010.enterStandby")
        session.inspect(hotspotId: "hotspot.ch010.husks")
        session.inspect(hotspotId: "hotspot.ch010.labels")
        session.inspect(hotspotId: "hotspot.ch010.sync")
        session.inspect(hotspotId: "hotspot.ch010.dutyLoop")
        session.inspect(hotspotId: "hotspot.ch010.wake")
        session.perform(actionId: "action.ch010.finish")
    }
}

struct ChapterContinuityTests {
    @Test func chapter00Through05StayContinuous() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        #expect(session.save.chapterId == "v1.ch002")
        #expect(session.snapshot().viewpointLabel == "視角：無名旅者")

        PlaythroughSupport.finishChapter02(session)
        #expect(session.save.chapterId == "v1.ch003")
        #expect(session.save.party.contains("char.lulunarde"))
        #expect(session.save.inventory.contains("item.moonStone"))
        #expect(session.save.flags["lulu.present"] == true)
        #expect(session.snapshot().viewpointLabel == "視角：無名旅者")

        PlaythroughSupport.finishChapter03(session)
        #expect(session.save.chapterId == "v1.ch004")
        #expect(session.save.flags["ch03.rememberedName"] == true)
        #expect(session.snapshot().viewpointLabel == "視角：希拉達")
        #expect(session.save.party.contains("char.shirada"))

        PlaythroughSupport.finishChapter04(session)
        #expect(session.save.chapterId == "v1.ch005")
        #expect(session.save.erosionState.notes.contains(where: { $0.contains("劇烈發熱") }))

        PlaythroughSupport.finishChapter05(session)
        #expect(session.save.completedChapterIds.contains("v1.ch005"))
        #expect(session.save.chapterId == "v1.ch006")
        #expect(session.save.sceneId == "scene.ch006.villageStart")
        #expect(content.chapter(id: "v1.ch006")?.isPlayable == true)
    }

    @Test func chapter00Through10StayContinuous() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        PlaythroughSupport.finishChapter02(session)
        PlaythroughSupport.finishChapter03(session)
        PlaythroughSupport.finishChapter04(session)
        PlaythroughSupport.finishChapter05(session)
        #expect(session.save.chapterId == "v1.ch006")

        PlaythroughSupport.finishChapter06(session)
        #expect(session.save.chapterId == "v1.ch007")
        #expect(session.save.erosionState.detectedRateText == "1.1%")
        #expect(session.snapshot().viewpointLabel == "視角：希拉達")

        PlaythroughSupport.finishChapter07(session)
        #expect(session.save.chapterId == "v1.ch008")

        PlaythroughSupport.finishChapter08(session)
        #expect(session.save.chapterId == "v1.ch009")
        #expect(session.save.inventory.contains("item.badge30101"))

        PlaythroughSupport.finishChapter09(session)
        #expect(session.save.chapterId == "v1.ch010")

        PlaythroughSupport.finishChapter10(session)
        #expect(session.save.completedChapterIds.contains("v1.ch010"))
        #expect(session.save.chapterId == "v1.ch010")
        #expect(session.lastMessage.contains("互動尚未接入"))
        #expect(content.chapter(id: "v1.ch011")?.isPlayable == false)
        #expect(session.save.party.contains("char.lulunarde"))
        #expect(session.save.inventory.contains("item.moonStone"))
    }

    @Test func luluJoinsOnlyAfterRescue() throws {
        let content = try BundleContentLoader().loadCatalog()
        let session = GameSession(content: content)
        PlaythroughSupport.finishOpening(session)
        #expect(session.save.party.contains("char.lulunarde") == false)
        session.inspect(hotspotId: "hotspot.ch002.cry")
        session.perform(actionId: "action.ch002.enterCave")
        session.inspect(hotspotId: "hotspot.ch002.girl")
        #expect(session.save.flags["lulu.present"] != true)
        session.inspect(hotspotId: "hotspot.ch002.pillar")
        session.perform(actionId: "action.ch002.askHow")
        session.perform(actionId: "action.ch002.smash")
        session.perform(actionId: "action.ch002.pry")
        session.perform(actionId: "action.ch002.dig")
        session.inspect(hotspotId: "hotspot.ch002.pendantHint")
        session.inspect(hotspotId: "hotspot.ch002.pendant")
        session.perform(actionId: "action.ch002.showPendant")
        session.perform(actionId: "action.ch002.openPillar")
        #expect(session.save.party.contains("char.lulunarde"))
        #expect(session.snapshot().partySummary.contains("露露"))
    }
}
