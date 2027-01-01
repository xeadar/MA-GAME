using System.IO;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Narrative;
using UnityEngine;

namespace MoonArrow.Engine.Tests
{
    internal static class PlaythroughSupport
    {
        public static FileContentLoader CreateLoader()
        {
            var streamingGameData = Path.Combine(Application.streamingAssetsPath, "GameData");
            return new FileContentLoader(streamingGameData);
        }

        public static LoadedContent LoadCatalog() => CreateLoader().LoadCatalog();

        public static void FinishOpening(GameSession session)
        {
            session.StartNewGame();
            session.Perform("action.ch000.toFront");
            session.Inspect("hotspot.ch000.stele");
            session.Perform("action.ch000.finish");
            session.Inspect("hotspot.ch001.lightBands");
            session.Perform("action.ch001.wake");
            session.Inspect("hotspot.ch001.bones");
            session.Inspect("hotspot.ch001.hands");
            session.Perform("action.ch001.hide");
            session.Inspect("hotspot.ch001.beast");
            session.Perform("action.ch001.walk");
            session.Inspect("hotspot.ch001.cry");
            session.Perform("action.ch001.approachMirror");
            session.Inspect("hotspot.ch001.mirrors");
            session.Perform("action.ch001.touchMirror");
            session.Inspect("hotspot.ch001.finger");
            session.Perform("action.ch001.finish");
        }

        public static void FinishChapter02(GameSession session)
        {
            session.Inspect("hotspot.ch002.finger");
            session.Inspect("hotspot.ch002.cry");
            session.Perform("action.ch002.enterCave");
            session.Inspect("hotspot.ch002.girl");
            session.Inspect("hotspot.ch002.pillar");
            session.Perform("action.ch002.askHow");
            session.Perform("action.ch002.smash");
            session.Perform("action.ch002.pry");
            session.Perform("action.ch002.dig");
            session.Inspect("hotspot.ch002.pendantHint");
            session.Inspect("hotspot.ch002.pendant");
            session.Perform("action.ch002.showPendant");
            session.Perform("action.ch002.openPillar");
            session.Inspect("hotspot.ch002.luluSelf");
            session.Inspect("hotspot.ch002.azureEyes");
            session.Perform("action.ch002.givePendant");
            session.Inspect("hotspot.ch002.translucent");
            session.Perform("action.ch002.toMouth");
            session.Inspect("hotspot.ch002.moon");
            session.Perform("action.ch002.finish");
        }

        public static void FinishChapter03(GameSession session)
        {
            session.Inspect("hotspot.ch003.finger");
            session.Perform("action.ch003.explainChange");
            session.Inspect("hotspot.ch003.shards");
            session.Perform("action.ch003.lookMoon");
            session.Inspect("hotspot.ch003.leftHand");
            session.Perform("action.ch003.testHands");
            session.Perform("action.ch003.tryPull");
            session.Perform("action.ch003.shakeHand");
            session.Perform("action.ch003.rememberName");
            session.Inspect("hotspot.ch003.hungerAsk");
            session.Perform("action.ch003.finish");
        }

        public static void FinishChapter04(GameSession session)
        {
            session.Inspect("hotspot.ch004.noHunger");
            session.Perform("action.ch004.seekFood");
            session.Inspect("hotspot.ch004.silence");
            session.Inspect("hotspot.ch004.ring");
            session.Inspect("hotspot.ch004.vines");
            session.Perform("action.ch004.recallJessica");
            session.Inspect("hotspot.ch004.emptySlots");
            session.Perform("action.ch004.keepWalking");
            session.Inspect("hotspot.ch004.fruit");
            session.Inspect("hotspot.ch004.noRoot");
            session.Perform("action.ch004.touchFruit");
        }

        public static void FinishChapter05(GameSession session)
        {
            session.Inspect("hotspot.ch005.withered");
            session.Inspect("hotspot.ch005.redRing");
            session.Perform("action.ch005.goNorth");
            session.Inspect("hotspot.ch005.moon");
            session.Perform("action.ch005.shadowTest");
            session.Perform("action.ch005.climb");
            session.Inspect("hotspot.ch005.marks");
            session.Inspect("hotspot.ch005.emblem");
            session.Perform("action.ch005.approachCockpit");
            session.Inspect("hotspot.ch005.greenLight");
            session.Perform("action.ch005.leaveWreck");
            session.Inspect("hotspot.ch005.emptyVillage");
            session.Inspect("hotspot.ch005.movingLight");
            session.Perform("action.ch005.finish");
        }

        public static void FinishChapter06(GameSession session)
        {
            session.Inspect("hotspot.ch006.shadow");
            session.Inspect("hotspot.ch006.movingLight");
            session.Inspect("hotspot.ch006.noPrints");
            session.Perform("action.ch006.followLight");
            session.Inspect("hotspot.ch006.room");
            session.Inspect("hotspot.ch006.cabinet");
            session.Inspect("hotspot.ch006.jars");
            session.Inspect("hotspot.ch006.hiddenSlot");
            session.Perform("action.ch006.fleeSmoke");
            session.Inspect("hotspot.ch006.upperLight");
            session.Inspect("hotspot.ch006.street");
            session.Inspect("hotspot.ch006.stele");
            session.Inspect("hotspot.ch006.terminal");
            session.Perform("action.ch006.finish");
        }

        public static void FinishChapter07(GameSession session)
        {
            session.Inspect("hotspot.ch007.fingerHeat");
            session.Inspect("hotspot.ch007.clearSand");
            session.Inspect("hotspot.ch007.firstRead");
            session.Inspect("hotspot.ch007.copyFail");
            session.Perform("action.ch007.readDates");
            session.Inspect("hotspot.ch007.year1872");
            session.Inspect("hotspot.ch007.slab");
            session.Inspect("hotspot.ch007.missingShard");
            session.Inspect("hotspot.ch007.laterYears");
            session.Inspect("hotspot.ch007.lastLines");
            session.Perform("action.ch007.seeTower");
        }

        public static void FinishChapter08(GameSession session)
        {
            session.Inspect("hotspot.ch008.tower");
            session.Inspect("hotspot.ch008.badge");
            session.Inspect("hotspot.ch008.badgeTouch");
            session.Perform("action.ch008.enterTower");
            session.Inspect("hotspot.ch008.rooms");
            session.Inspect("hotspot.ch008.storage");
            session.Inspect("hotspot.ch008.ration");
            session.Inspect("hotspot.ch008.stairs");
            session.Perform("action.ch008.toObservatory");
            session.Inspect("hotspot.ch008.handle");
            session.Inspect("hotspot.ch008.moonNow");
            session.Perform("action.ch008.finish");
        }

        public static void FinishChapter09(GameSession session)
        {
            session.Inspect("hotspot.ch009.beam");
            session.Perform("action.ch009.enterControl");
            session.Inspect("hotspot.ch009.tools");
            session.Inspect("hotspot.ch009.lockedDoor");
            session.Inspect("hotspot.ch009.footsteps");
            session.Inspect("hotspot.ch009.inspector");
            session.Inspect("hotspot.ch009.duty");
            session.Inspect("hotspot.ch009.button");
            session.Inspect("hotspot.ch009.core");
            session.Inspect("hotspot.ch009.passBy");
            session.Inspect("hotspot.ch009.voice");
            session.Inspect("hotspot.ch009.label");
            session.Perform("action.ch009.finish");
        }

        public static void FinishChapter10(GameSession session)
        {
            session.Inspect("hotspot.ch010.button");
            session.Perform("action.ch010.pushDoor");
            session.Inspect("hotspot.ch010.terminalAgain");
            session.Inspect("hotspot.ch010.runes");
            session.Inspect("hotspot.ch010.doors");
            session.Inspect("hotspot.ch010.relief");
            session.Perform("action.ch010.enterStandby");
            session.Inspect("hotspot.ch010.husks");
            session.Inspect("hotspot.ch010.labels");
            session.Inspect("hotspot.ch010.sync");
            session.Inspect("hotspot.ch010.dutyLoop");
            session.Inspect("hotspot.ch010.wake");
            session.Perform("action.ch010.finish");
        }

        public static void FinishChapter11(GameSession session)
        {
            session.Inspect("hotspot.ch011.pulledBack");
            session.Inspect("hotspot.ch011.briefWake");
            session.Inspect("hotspot.ch011.terminal");
            session.Inspect("hotspot.ch011.inspectorRise");
            session.Perform("action.ch011.leaveStandby");
            session.Inspect("hotspot.ch011.closedDoors");
            session.Inspect("hotspot.ch011.notWholeTower");
            session.Inspect("hotspot.ch011.crystalLamps");
            session.Perform("action.ch011.exitTower");
            session.Inspect("hotspot.ch011.towerLights");
            session.Inspect("hotspot.ch011.inspectorOut");
            session.Inspect("hotspot.ch011.toVillage");
            session.Inspect("hotspot.ch011.clearPath");
            session.Inspect("hotspot.ch011.halfHouse");
            session.Inspect("hotspot.ch011.villageRed");
            session.Perform("action.ch011.toCliff");
            session.Inspect("hotspot.ch011.deadEnd");
            session.Inspect("hotspot.ch011.narrowGap");
            session.Inspect("hotspot.ch011.mirrorLight");
            session.Perform("action.ch011.finish");
        }

        public static void FinishChapter12(GameSession session)
        {
            session.Inspect("hotspot.ch012.throughBreak");
            session.Inspect("hotspot.ch012.inspectorBlocked");
            session.Inspect("hotspot.ch012.stillWall");
            session.Inspect("hotspot.ch012.middleFinger");
            session.Inspect("hotspot.ch012.cannotReturn");
            session.Perform("action.ch012.toLedge");
            session.Inspect("hotspot.ch012.dropStone");
            session.Inspect("hotspot.ch012.rainStarts");
            session.Inspect("hotspot.ch012.seekShelter");
            session.Inspect("hotspot.ch012.crossWater");
            session.Inspect("hotspot.ch012.moonStoneRain");
            session.Inspect("hotspot.ch012.slipRescue");
            session.Perform("action.ch012.toRecess");
            session.Inspect("hotspot.ch012.cutMarks");
            session.Inspect("hotspot.ch012.metalStake");
            session.Inspect("hotspot.ch012.ration");
            session.Inspect("hotspot.ch012.lightStop");
            session.Perform("action.ch012.finish");
        }

        public static void FinishChapter13(GameSession session)
        {
            session.Inspect("hotspot.ch013.risingWater");
            session.Inspect("hotspot.ch013.oldPath");
            session.Inspect("hotspot.ch013.findEgg");
            session.Inspect("hotspot.ch013.pullEgg");
            session.Perform("action.ch013.startClimb");
            session.Inspect("hotspot.ch013.brokenSteps");
            session.Inspect("hotspot.ch013.unreadMarks");
            session.Inspect("hotspot.ch013.handEgg");
            session.Inspect("hotspot.ch013.fallingRock");
            session.Inspect("hotspot.ch013.narrowRidge");
            session.Perform("action.ch013.toPlatform");
            session.Inspect("hotspot.ch013.blackFog");
            session.Inspect("hotspot.ch013.lookBack");
            session.Inspect("hotspot.ch013.eastView");
            session.Inspect("hotspot.ch013.darkGate");
            session.Inspect("hotspot.ch013.silentName");
            session.Perform("action.ch013.finish");
        }

        public static void FinishChapter14(GameSession session)
        {
            session.Inspect("hotspot.ch014.cannotCross");
            session.Inspect("hotspot.ch014.findPavilion");
            session.Perform("action.ch014.enterPavilion");
            session.Inspect("hotspot.ch014.wallMarks");
            session.Inspect("hotspot.ch014.drawMap");
            session.Inspect("hotspot.ch014.jessicaName");
            session.Inspect("hotspot.ch014.moonStoneRecord");
            session.Inspect("hotspot.ch014.recordRules");
            session.Perform("action.ch014.continueTalk");
            session.Inspect("hotspot.ch014.recorderWord");
            session.Inspect("hotspot.ch014.memoryBreak");
            session.Inspect("hotspot.ch014.eggOnMap");
            session.Inspect("hotspot.ch014.redraw");
            session.Perform("action.ch014.finish");
        }

        public static void FinishChapter15(GameSession session)
        {
            session.Inspect("hotspot.ch015.lookBack");
            session.Inspect("hotspot.ch015.twistedStake");
            session.Inspect("hotspot.ch015.fogFriction");
            session.Perform("action.ch015.toApproach");
            session.Inspect("hotspot.ch015.repairLayers");
            session.Inspect("hotspot.ch015.nameGate");
            session.Inspect("hotspot.ch015.placeAndThing");
            session.Inspect("hotspot.ch015.scorchMarks");
            session.Perform("action.ch015.toGate");
            session.Inspect("hotspot.ch015.gateLook");
            session.Inspect("hotspot.ch015.innerWall");
            session.Inspect("hotspot.ch015.eggQuiet");
            session.Perform("action.ch015.finish");
        }

        public static void FinishChapter16(GameSession session)
        {
            session.Inspect("hotspot.ch016.enterGap");
            session.Inspect("hotspot.ch016.stoneSlots");
            session.Inspect("hotspot.ch016.eggStuck");
            session.Inspect("hotspot.ch016.clearedPath");
            session.Perform("action.ch016.toDefense");
            session.Inspect("hotspot.ch016.wallHoles");
            session.Inspect("hotspot.ch016.drainGroove");
            session.Inspect("hotspot.ch016.woodWedges");
            session.Inspect("hotspot.ch016.someoneCame");
            session.Inspect("hotspot.ch016.templeLight");
            session.Inspect("hotspot.ch016.memoryRecall");
            session.Inspect("hotspot.ch016.moonHidden");
            session.Inspect("hotspot.ch016.innerWallDamage");
            session.Inspect("hotspot.ch016.fallenStele");
            session.Perform("action.ch016.toBarracks");
            session.Inspect("hotspot.ch016.stoneBeds");
            session.Inspect("hotspot.ch016.wallSlots");
            session.Inspect("hotspot.ch016.maybeBarracks");
            session.Inspect("hotspot.ch016.distantFigure");
            session.Perform("action.ch016.finish");
        }

        public static void FinishChapter17(GameSession session)
        {
            session.Inspect("hotspot.ch017.figureLeaves");
            session.Inspect("hotspot.ch017.noStairs");
            session.Inspect("hotspot.ch017.blackWall");
            session.Perform("action.ch017.enterRoom");
            session.Inspect("hotspot.ch017.slitWatch");
            session.Inspect("hotspot.ch017.emptyRoom");
            session.Inspect("hotspot.ch017.bootPrints");
            session.Inspect("hotspot.ch017.unreadablePlaque");
            session.Inspect("hotspot.ch017.closedDoor");
            session.Inspect("hotspot.ch017.hiddenNiche");
            session.Inspect("hotspot.ch017.readPottery");
            session.Inspect("hotspot.ch017.twoCalendars");
            session.Inspect("hotspot.ch017.recordPottery");
            session.Inspect("hotspot.ch017.strangersCome");
            session.Perform("action.ch017.finish");
        }

        public static void FinishChapter18(GameSession session)
        {
            session.Inspect("hotspot.ch018.lockSpeaks");
            session.Inspect("hotspot.ch018.askPurpose");
            session.Inspect("hotspot.ch018.noMemory");
            session.Perform("action.ch018.toPlaque");
            session.Inspect("hotspot.ch018.plaqueTalk");
            session.Inspect("hotspot.ch018.oldCalendar");
            session.Inspect("hotspot.ch018.recordPlaque");
            session.Perform("action.ch018.toMeal");
            session.Inspect("hotspot.ch018.sitByFire");
            session.Inspect("hotspot.ch018.eggTalk");
            session.Inspect("hotspot.ch018.names");
            session.Inspect("hotspot.ch018.needRoad");
            session.Inspect("hotspot.ch018.whyCome");
            session.Inspect("hotspot.ch018.fingerSeen");
            session.Perform("action.ch018.finish");
        }

        public static void FinishChapter19(GameSession session)
        {
            session.Inspect("hotspot.ch019.jennySees");
            session.Inspect("hotspot.ch019.canControl");
            session.Inspect("hotspot.ch019.luluStepsIn");
            session.Perform("action.ch019.leaveRoom");
            session.Inspect("hotspot.ch019.paleStones");
            session.Inspect("hotspot.ch019.crossDitch");
            session.Inspect("hotspot.ch019.gear");
            session.Inspect("hotspot.ch019.hollowWall");
            session.Inspect("hotspot.ch019.outside");
            session.Inspect("hotspot.ch019.templeFar");
            session.Perform("action.ch019.toFork");
            session.Inspect("hotspot.ch019.mainRoad");
            session.Inspect("hotspot.ch019.hideHand");
            session.Inspect("hotspot.ch019.halfRation");
            session.Inspect("hotspot.ch019.farewell");
            session.Perform("action.ch019.finish");
        }

        public static void FinishChapter20(GameSession session)
        {
            session.Inspect("hotspot.ch020.seeWall");
            session.Inspect("hotspot.ch020.wagon");
            session.Inspect("hotspot.ch020.crowd");
            session.Inspect("hotspot.ch020.windCloak");
            session.Perform("action.ch020.toStall");
            session.Inspect("hotspot.ch020.askPack");
            session.Inspect("hotspot.ch020.repairOffer");
            session.Inspect("hotspot.ch020.holdEgg");
            session.Inspect("hotspot.ch020.repaired");
            session.Perform("action.ch020.wrapHand");
            session.Inspect("hotspot.ch020.wrapFingers");
            session.Perform("action.ch020.toGate");
            session.Inspect("hotspot.ch020.races");
            session.Inspect("hotspot.ch020.gateSign");
            session.Perform("action.ch020.toBoard");
            session.Inspect("hotspot.ch020.eightHundred");
            session.Inspect("hotspot.ch020.ironBeast");
            session.Inspect("hotspot.ch020.erosionNotice");
            session.Inspect("hotspot.ch020.noGuild");
            session.Inspect("hotspot.ch020.freeGuild");
            session.Inspect("hotspot.ch020.recordBoard");
            session.Perform("action.ch020.finish");
        }

        public static void FinishChapter21(GameSession session)
        {
            session.Inspect("hotspot.ch021.rememberUnread");
            session.Inspect("hotspot.ch021.gateGuard");
            session.Inspect("hotspot.ch021.lookBackBoard");
            session.Perform("action.ch021.toStreet");
            session.Inspect("hotspot.ch021.unreadSigns");
            session.Inspect("hotspot.ch021.crackedSign");
            session.Perform("action.ch021.toTavern");
            session.Inspect("hotspot.ch021.sitWall");
            session.Inspect("hotspot.ch021.grayEar");
            session.Inspect("hotspot.ch021.askPrice");
            session.Inspect("hotspot.ch021.sewForMeal");
            session.Inspect("hotspot.ch021.overheard");
            session.Inspect("hotspot.ch021.oldMan");
            session.Inspect("hotspot.ch021.moonGleam");
            session.Perform("action.ch021.finish");
        }

        public static void FinishChapter22(GameSession session)
        {
            session.Inspect("hotspot.ch022.hideNecklace");
            session.Inspect("hotspot.ch022.lodgingOffer");
            session.Inspect("hotspot.ch022.decideFollow");
            session.Perform("action.ch022.toStreet");
            session.Inspect("hotspot.ch022.elfEars");
            session.Inspect("hotspot.ch022.arriveHouse");
            session.Perform("action.ch022.toGuest");
            session.Inspect("hotspot.ch022.checkEgg");
            session.Perform("action.ch022.toWorkshop");
            session.Inspect("hotspot.ch022.nameStone");
            session.Inspect("hotspot.ch022.unreadRubbing");
            session.Inspect("hotspot.ch022.assembleArray");
            session.Inspect("hotspot.ch022.noReaction");
            session.Inspect("hotspot.ch022.turnNode");
            session.Inspect("hotspot.ch022.scrollRecord");
            session.Inspect("hotspot.ch022.eighteenHundred");
            session.Inspect("hotspot.ch022.jessicaName");
            session.Perform("action.ch022.finish");
        }

        public static void FinishChapter23(GameSession session)
        {
            session.Inspect("hotspot.ch023.eggQuiet");
            session.Inspect("hotspot.ch023.namesGiven");
            session.Perform("action.ch023.toStreet");
            session.Inspect("hotspot.ch023.dwarfSword");
            session.Inspect("hotspot.ch023.hideArm");
            session.Perform("action.ch023.toGuild");
            session.Inspect("hotspot.ch023.wrongWindow");
            session.Inspect("hotspot.ch023.needLetter");
            session.Inspect("hotspot.ch023.escortTalk");
            session.Inspect("hotspot.ch023.jobSplit");
            session.Perform("action.ch023.toBoard");
            session.Inspect("hotspot.ch023.recordNotice");
            session.Inspect("hotspot.ch023.eckhartName");
            session.Inspect("hotspot.ch023.ironBeastTalk");
            session.Inspect("hotspot.ch023.noticeUpdate");
            session.Perform("action.ch023.finish");
        }

        public static void FinishChapter24(GameSession session)
        {
            session.Inspect("hotspot.ch024.walkCity");
            session.Inspect("hotspot.ch024.templeFar");
            session.Perform("action.ch024.toDinner");
            session.Inspect("hotspot.ch024.dinnerTalk");
            session.Inspect("hotspot.ch024.nodeTurn");
            session.Inspect("hotspot.ch024.recordChart");
            session.Inspect("hotspot.ch024.askJessica");
            session.Inspect("hotspot.ch024.thunderWolf");
            session.Perform("action.ch024.toMorning");
            session.Inspect("hotspot.ch024.rewrap");
            session.Inspect("hotspot.ch024.directions");
            session.Inspect("hotspot.ch024.escortPrice");
            session.Inspect("hotspot.ch024.wolfBadge");
            session.Perform("action.ch024.toYard");
            session.Inspect("hotspot.ch024.thirdMeet");
            session.Inspect("hotspot.ch024.saveWorker");
            session.Inspect("hotspot.ch024.afterSave");
            session.Perform("action.ch024.finish");
        }

        public static void FinishChapter25(GameSession session)
        {
            session.Inspect("hotspot.ch025.showHand");
            session.Inspect("hotspot.ch025.afternoonPlan");
            session.Perform("action.ch025.toMarket");
            session.Inspect("hotspot.ch025.ironClasp");
            session.Inspect("hotspot.ch025.auctionWatch");
            session.Perform("action.ch025.toYard");
            session.Inspect("hotspot.ch025.grayEarAgain");
            session.Inspect("hotspot.ch025.register");
            session.Inspect("hotspot.ch025.ginardoAsk");
            session.Inspect("hotspot.ch025.dutyBoard");
            session.Inspect("hotspot.ch025.missingNews");
            session.Perform("action.ch025.finish");
        }

        public static void PlayThroughChapter(GameSession session, int targetInclusive)
        {
            if (targetInclusive >= 1) FinishOpening(session);
            if (targetInclusive >= 2) FinishChapter02(session);
            if (targetInclusive >= 3) FinishChapter03(session);
            if (targetInclusive >= 4) FinishChapter04(session);
            if (targetInclusive >= 5) FinishChapter05(session);
            if (targetInclusive >= 6) FinishChapter06(session);
            if (targetInclusive >= 7) FinishChapter07(session);
            if (targetInclusive >= 8) FinishChapter08(session);
            if (targetInclusive >= 9) FinishChapter09(session);
            if (targetInclusive >= 10) FinishChapter10(session);
            if (targetInclusive >= 11) FinishChapter11(session);
            if (targetInclusive >= 12) FinishChapter12(session);
            if (targetInclusive >= 13) FinishChapter13(session);
            if (targetInclusive >= 14) FinishChapter14(session);
            if (targetInclusive >= 15) FinishChapter15(session);
            if (targetInclusive >= 16) FinishChapter16(session);
            if (targetInclusive >= 17) FinishChapter17(session);
            if (targetInclusive >= 18) FinishChapter18(session);
            if (targetInclusive >= 19) FinishChapter19(session);
            if (targetInclusive >= 20) FinishChapter20(session);
            if (targetInclusive >= 21) FinishChapter21(session);
            if (targetInclusive >= 22) FinishChapter22(session);
            if (targetInclusive >= 23) FinishChapter23(session);
            if (targetInclusive >= 24) FinishChapter24(session);
            if (targetInclusive >= 25) FinishChapter25(session);
        }
    }
}
