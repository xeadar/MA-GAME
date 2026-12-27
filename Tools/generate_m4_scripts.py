#!/usr/bin/env python3
"""產生 Ch.11～Ch.15 可玩劇本。文案依底稿，不補完缺失，不寫入作者層。"""

from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCRIPTS = ROOT / "Packages/MoonArrowEngine/Sources/MoonArrowEngine/Resources/volumes/v1/scripts"


def hs(
    id,
    name,
    inspect,
    *,
    journal_title=None,
    journal_body=None,
    requires=None,
    hidden=None,
    sets=None,
    grants=None,
    next_scene=None,
    erosion=None,
    requires_item=None,
    reveals=None,
):
    return {
        "id": id,
        "name": name,
        "inspectText": inspect,
        "journalTitle": journal_title,
        "journalBody": journal_body,
        "requiresFlags": requires or [],
        "hiddenIfFlags": hidden or [],
        "setsFlags": sets or [],
        "grantsItems": grants or [],
        "nextSceneId": next_scene,
        "erosionEvent": erosion,
        "requiresItem": requires_item,
        "revealsFactIds": reveals or [],
    }


def act(
    id,
    title,
    result,
    *,
    requires=None,
    hidden=None,
    sets=None,
    next_scene=None,
    completes=False,
    erosion=None,
    grants=None,
    reveals=None,
):
    return {
        "id": id,
        "title": title,
        "resultText": result,
        "requiresFlags": requires or [],
        "hiddenIfFlags": hidden or [],
        "setsFlags": sets or [],
        "nextSceneId": next_scene,
        "completesChapter": completes,
        "erosionEvent": erosion,
        "grantsItems": grants or [],
        "revealsFactIds": reveals or [],
    }


def scene(id, title, location, narration, hotspots, actions, records=None):
    return {
        "id": id,
        "title": title,
        "locationId": location,
        "narration": narration,
        "hotspots": hotspots,
        "actions": actions,
        "recordIds": records or [],
    }


def write(name: str, payload: dict) -> None:
    path = SCRIPTS / name
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


MOON = {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False}
EGG = {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False}

CH011 = {
    "id": "v1.script.ch011",
    "chapterId": "v1.ch011",
    "startSceneId": "scene.ch011.standbyBreak",
    "locations": [
        {"id": "place.ch011.standby", "arcId": "v1.arc.02", "displayName": "巡檢待命室", "modernAffiliation": None},
        {"id": "place.ch011.towerStairs", "arcId": "v1.arc.02", "displayName": "觀測塔螺旋階梯", "modernAffiliation": None},
        {"id": "place.ch011.villageChase", "arcId": "v1.arc.02", "displayName": "廢棄村落", "modernAffiliation": None},
        {"id": "place.ch011.blackCliff", "arcId": "v1.arc.02", "displayName": "村落北方黑岩峭壁", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch011.evacuate",
            "placeId": "place.ch011.standby",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "撤離觀測區。外部關口、身份校正。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["終端後半聽不清，中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch011.standbyBreak",
            "共鳴被扯斷",
            "place.ch011.standby",
            [
                "那聲呼喊撞上弧形牆壁，又從四周折回。她沒有碰右手，而是雙手扣住左臂，用力往後一拽。",
                "掌下仍有溫度。耳邊所有聲音瞬間回來。右手食指表面的赤紅紋路驟然一亮，隨即自指尖向掌骨方向節節熄滅。",
            ],
            [
                hs(
                    "hotspot.ch011.pulledBack",
                    "左臂被拽回",
                    "她扣住左臂把人往後拽。聲音回來了。右手食指上的赤紅紋路亮了一下，又從指尖向掌骨方向熄滅。",
                    journal_title="共鳴被中斷",
                    journal_body="她抓住左臂，把人從待命艙前拽開。右手赤紅紋路隨之熄滅。",
                    sets=["ch011.pulledBack"],
                ),
                hs(
                    "hotspot.ch011.briefWake",
                    "短暫亮起的座艙",
                    "待命室深處傳來一聲低鳴。早已黯淡的座艙接連亮起微弱紅點。一座空艙閃了一下便熄滅。一具停止已久的殘骸手指抽動幾下，又重新垂落。牆內管線亮起又迅速黯淡。",
                    journal_title="並非全部甦醒",
                    journal_body="周圍座艙短暫亮起又熄滅。她以為全都醒了。周圍那些反應都斷了。唯有巡檢員胸口那一道仍在搏動。",
                    requires=["ch011.pulledBack"],
                    sets=["ch011.sawBriefWake"],
                    reveals=["fact.character.partialWake"],
                ),
                hs(
                    "hotspot.ch011.terminal",
                    "待命室終端",
                    "牆面終端忽然亮起。三聲短促蜂鳴後，混亂的古老音節從雜音裡擠出來。她一邊後退一邊辨認：「撤離……觀測區。」又吐出一串斷裂音節：「還有……外部關口、身份校正。後面聽不清了喵。」",
                    journal_title="撤離觀測區",
                    journal_body="終端說出撤離觀測區。其後只辨出外部關口、身份校正。後半聽不清。",
                    requires=["ch011.sawBriefWake"],
                    sets=["ch011.heardEvacuate"],
                    reveals=["fact.character.evacuateCall"],
                ),
                hs(
                    "hotspot.ch011.inspectorRise",
                    "巡檢員撐離待命艙",
                    "巡檢員猛地撐離待命艙。右腳先落地，左腿卡在艙沿，金屬關節空轉一下才拖出。義眼重新轉向右手。步伐間隔已經錯開。",
                    journal_title="維修流程未完成",
                    journal_body="巡檢員離開待命艙。步伐錯亂。它仍握著維修工具。",
                    requires=["ch011.heardEvacuate"],
                    sets=["ch011.inspectorRose"],
                    reveals=["fact.character.inspectorChase"],
                ),
            ],
            [
                act(
                    "action.ch011.leaveStandby",
                    "退出待命室",
                    "「出去。」拉著她退出待命室。暗門尚未完全合攏，巡檢員已拖著錯亂步伐走向門口。",
                    requires=["ch011.inspectorRose"],
                    sets=["ch011.leftStandby"],
                    next_scene="scene.ch011.towerStairs",
                )
            ],
            records=["record.ch011.evacuate"],
        ),
        scene(
            "scene.ch011.towerStairs",
            "向下逃出觀測塔",
            "place.ch011.towerStairs",
            [
                "兩人沿著樓梯向下。原本封閉的石門後方不時有紅光亮起，有些只亮半息便熄滅。",
                "身後錯亂的腳步聲沿著螺旋階梯反覆折回。",
            ],
            [
                hs(
                    "hotspot.ch011.closedDoors",
                    "封閉石門後的紅光",
                    "有一扇石門後傳來細微刮擦聲。她差點踩空，被扶住。「嚇死我了……那裡面是不是也有巡檢員……？！」沒有回答。",
                    journal_title="門後的刮擦聲",
                    journal_body="下樓時，封閉石門後有紅光與刮擦聲。裡面是什麼，沒有確認。",
                    sets=["ch011.heardDoors"],
                ),
                hs(
                    "hotspot.ch011.notWholeTower",
                    "是否弄醒整座塔",
                    "她氣喘吁吁：「我們是不是把整座塔都給弄醒了喵……？」「不是。」「……那也真夠可怕的……！」經過儲藏室時，腳步慢了半拍，隨即繼續向下。",
                    journal_title="不是整座塔",
                    journal_body="她問是不是弄醒整座塔。回答不是。儲藏室沒有進去。",
                    requires=["ch011.heardDoors"],
                    sets=["ch011.deniedWholeTower"],
                ),
                hs(
                    "hotspot.ch011.crystalLamps",
                    "閃動的晶燈",
                    "每穿過一層環形走廊，牆上古老晶燈便接連閃動。幾扇封閉石門縫隙裡浮出短暫紅光，離開後迅速熄滅。唯有身後腳步沒有停下。",
                    journal_title="身後的腳步",
                    journal_body="晶燈閃動。身後腳步間隔時長時短，一層比一層更近。",
                    requires=["ch011.deniedWholeTower"],
                    sets=["ch011.sawLamps"],
                ),
            ],
            [
                act(
                    "action.ch011.exitTower",
                    "推開底層石門",
                    "以左手推開沉重石門。黃沙與冷風迎面湧來，月光重新落下。她踉蹌衝出觀測塔。",
                    requires=["ch011.sawLamps"],
                    sets=["ch011.exitedTower"],
                    next_scene="scene.ch011.villageChase",
                )
            ],
        ),
        scene(
            "scene.ch011.villageChase",
            "村落裡的追擊",
            "place.ch011.villageChase",
            [
                "站在門外回頭望向觀測塔。冷光從敞開石門延伸到階梯深處。",
                "她喘了片刻才抬頭：「它……沒有追出來喵……？」",
            ],
            [
                hs(
                    "hotspot.ch011.towerLights",
                    "塔身中段的赤紅",
                    "塔身中段一點赤紅隔著狹窗亮起。旁邊第二點、第三點很快熄滅。更多零星紅光短暫浮現，隨即沉入黑暗。唯有最初那一點始終沒有暗下去。",
                    journal_title="只有一點沒有暗",
                    journal_body="塔身各處紅光短暫亮起又熄滅。只有最初那一點始終不滅。",
                    sets=["ch011.sawTowerLights"],
                ),
                hs(
                    "hotspot.ch011.inspectorOut",
                    "巡檢員走出塔門",
                    "塔門深處傳來腳步。巡檢員沒有奔跑，胸口赤紅緩慢搏動，維修工具仍握在手裡。義眼掃過她，又掠過臉，最後停在披風下方的右手。「它真的追出來了喵……」",
                    journal_title="它還沒修完",
                    journal_body="巡檢員走出塔門。她問為什麼還會出來。回答：它還沒修完。",
                    requires=["ch011.sawTowerLights"],
                    sets=["ch011.inspectorOut"],
                    reveals=["fact.character.inspectorChase"],
                ),
                hs(
                    "hotspot.ch011.toVillage",
                    "轉向村落",
                    "她想往開闊荒原跑，被拉向村落。「等等喵……！那邊是村落啊喵……！」「有牆。」「牆有什麼用喵……？！」沒有解釋。荒原太空，連一道能藏身的陰影都沒有。",
                    journal_title="不往荒原跑",
                    journal_body="沒有往開闊荒原跑。村落有牆。荒原太空。",
                    requires=["ch011.inspectorOut"],
                    sets=["ch011.enteredVillage"],
                ),
                hs(
                    "hotspot.ch011.clearPath",
                    "維修工具清路",
                    "躲進陰影後，牆後傳來工具沿石縫切入再向下拖動的聲音。不是砸牆。「它在幹嘛喵……？！」「清路。」她的尾巴瞬間炸開。",
                    journal_title="以維修方式清除障礙",
                    journal_body="巡檢員用維修工具清路，不是砸牆。流程停止之前，它不會停下。如何讓它停止，仍不知道。",
                    requires=["ch011.enteredVillage"],
                    sets=["ch011.sawClearPath"],
                    reveals=["fact.character.clearPath"],
                ),
                hs(
                    "hotspot.ch011.halfHouse",
                    "半塌石屋",
                    "穿進半塌石屋。她鞋底踩空，被拉回完整石面。石堆另一側傳來腳步，接著是工具落下、石塊被撬動。從後方破口鑽出。",
                    journal_title="石屋後的撬石聲",
                    journal_body="半塌石屋裡她差點踩空。巡檢員在石堆另一側撬開碎石。",
                    requires=["ch011.sawClearPath"],
                    sets=["ch011.leftHalfHouse"],
                ),
                hs(
                    "hotspot.ch011.villageRed",
                    "村落裡短暫亮起的紅點",
                    "半埋黃沙的金屬殘骸亮起赤紅微光，經過後只維持幾步便熄滅。牆內管線亮起一小段又斷開。她問這裡也有。回頭時那些紅點已經全部熄滅。「停了。」「停一下也很可怕啊喵……！」",
                    journal_title="紅點停了",
                    journal_body="村落裡有殘骸與管線短暫亮起。經過後熄滅。原因仍不清楚。",
                    requires=["ch011.leftHalfHouse"],
                    sets=["ch011.sawVillageRed"],
                ),
            ],
            [
                act(
                    "action.ch011.toCliff",
                    "向村落北側逃去",
                    "穿過最後一排殘牆。沙層變薄，黑石從沙面突出。身後村落被風沙遮去大半，觀測塔頂仍露在低矮黑影之上。",
                    requires=["ch011.sawVillageRed"],
                    sets=["ch011.leftVillage"],
                    next_scene="scene.ch011.blackCliff",
                )
            ],
        ),
        scene(
            "scene.ch011.blackCliff",
            "黑色峭壁前",
            "place.ch011.blackCliff",
            [
                "前方地勢抬高，黑色岩柱一根接一根出現。所有突起石柱都像被同一片陰影吞沒。",
                "身後那一點赤紅仍在靠近。",
            ],
            [
                hs(
                    "hotspot.ch011.deadEnd",
                    "橫斷前路的峭壁",
                    "一面黑色峭壁橫斷前路。表面看不見裂縫、入口，也沒有落腳點。她回頭看見赤紅更近：「完蛋了喵……死路了。」",
                    journal_title="死路",
                    journal_body="黑色峭壁橫斷前路。看不見入口。身後巡檢員仍在靠近。",
                    sets=["ch011.sawDeadEnd"],
                ),
                hs(
                    "hotspot.ch011.narrowGap",
                    "岩壁下方的窄縫",
                    "冷風從岩壁下方極窄縫隙裡滲出。右手食指傳來輕微刺痛。灼熱停在指尖。將右手抬向峭壁時，又稍微加深。銀白指骨關節縫隙間浮出一縷赤紅紋路。",
                    journal_title="右手對峭壁起反應",
                    journal_body="峭壁下方有窄縫。右手食指對岩壁起了反應。與先前機械共鳴不同。",
                    requires=["ch011.sawDeadEnd"],
                    sets=["ch011.feltCliff"],
                    erosion="ch11.cliffReact",
                    reveals=["fact.character.mirrorCliff"],
                ),
                hs(
                    "hotspot.ch011.mirrorLight",
                    "岩面深處的鏡光",
                    "赤紅紋路變亮。原本漆黑的石面深處浮出一層極淡鏡光。她怔住：「這裡……也有鏡面喵……？！」兩側沒有洞口，也沒有門。身後維修工具已拖過地面。",
                    journal_title="峭壁上的鏡光",
                    journal_body="岩面深處浮出淡淡鏡光。兩側沒有門。巡檢員已走出最後一片廢墟。",
                    requires=["ch011.feltCliff"],
                    sets=["ch011.sawMirror"],
                    reveals=["fact.character.mirrorCliff"],
                ),
            ],
            [
                act(
                    "action.ch011.finish",
                    "指尖按向峭壁",
                    "身後腳步再次落下。伸出食指，指尖按向峭壁。",
                    requires=["ch011.sawMirror"],
                    sets=["ch011.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH012 = {
    "id": "v1.script.ch012",
    "chapterId": "v1.ch012",
    "startSceneId": "scene.ch012.breakMirror",
    "locations": [
        {"id": "place.ch012.mirrorCliff", "arcId": "v1.arc.02", "displayName": "鏡界峭壁", "modernAffiliation": None},
        {"id": "place.ch012.outerLedge", "arcId": "v1.arc.02", "displayName": "斷崖外側岩帶", "modernAffiliation": None},
        {"id": "place.ch012.rockRecess", "arcId": "v1.arc.02", "displayName": "黑岩凹陷", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch012.cutMarks",
            "placeId": "place.ch012.rockRecess",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "有人修過。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["修整痕跡的來歷中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch012.breakMirror",
            "破開鏡界",
            "place.ch012.mirrorCliff",
            [
                "指尖沒有撞上冰冷岩石，而是直接陷入峭壁表面。鏡面猛地向內凹陷。",
                "細微裂痕自接觸中心崩裂，勾勒出足以讓兩人穿過的破口。鏡面之後沒有光。",
            ],
            [
                hs(
                    "hotspot.ch012.throughBreak",
                    "穿過裂開的鏡光",
                    "「走。」她被拉進裂開的鏡光。冷風灌過，銀白碎光翻卷。身後荒原、廢墟與那點赤紅在一瞬間被拉長、扭曲、碎裂。",
                    journal_title="穿過破口",
                    journal_body="鏡面裂開。兩人被拉進破口。身後景象扭曲碎裂。",
                    sets=["ch012.enteredBreak"],
                ),
                hs(
                    "hotspot.ch012.inspectorBlocked",
                    "合攏的鏡面",
                    "巡檢員來到破口前，義眼赤紅劇烈閃爍，維修工具對準尚未閉合的裂縫。它向前踏出半步。鏡面從邊緣回攏，最後一點赤紅被切斷。",
                    journal_title="巡檢員沒有穿過",
                    journal_body="破口合攏。巡檢員的工具尚未觸及裂縫，赤紅便被切斷。",
                    requires=["ch012.enteredBreak"],
                    sets=["ch012.inspectorBlocked"],
                ),
                hs(
                    "hotspot.ch012.stillWall",
                    "仍是一面牆",
                    "被甩出去後，眼前仍是黑色峭壁。鏡光、裂紋與破口全都消失。隔著岩壁，再也聽不見腳步。「怎麼還是牆啊喵……？」沒有回答。",
                    journal_title="原路回不去",
                    journal_body="穿出後仍是黑岩。破口消失。巡檢員的腳步聽不見了。",
                    requires=["ch012.inspectorBlocked"],
                    sets=["ch012.sawClosedWall"],
                ),
                hs(
                    "hotspot.ch012.middleFinger",
                    "新增的金屬中指",
                    "低頭看右手。食指上的赤紅紋路一點點暗下去。原本屬於血肉的中指也已變成銀白金屬。她的耳朵豎起又壓低：「又……又多出來一根喵……？」「嗯。」中指第一節關節先停半拍，才緩慢收攏。兩指併攏，輪廓狹長，像一截尚未開鋒的鈍刃。短刃尚未現形。",
                    journal_title="中指金屬化",
                    journal_body="破開鏡界後，右手中指也已金屬化。兩指併攏像尚未開鋒的鈍刃。短刃尚未現形。",
                    requires=["ch012.sawClosedWall"],
                    sets=["ch012.sawMiddleFinger"],
                    erosion="ch12.middleFingerMetalized",
                    reveals=["fact.character.middleFingerMetal"],
                ),
                hs(
                    "hotspot.ch012.cannotReturn",
                    "再觸岩面",
                    "她問怎麼回去，又問再戳一次行不行。銀白食指貼上岩面，只有冰冷粗糙的觸感。「沒用了。」她張了張嘴，什麼都沒說出來。",
                    journal_title="閉合後無法再開",
                    journal_body="再次觸碰岩面沒有反應。原路返回失敗。",
                    requires=["ch012.sawMiddleFinger"],
                    sets=["ch012.cannotReturn"],
                    reveals=["fact.character.closedMirror"],
                ),
            ],
            [
                act(
                    "action.ch012.toLedge",
                    "轉身看腳下",
                    "冷風從身後向上捲來。腳下並不是完整地面。黑色岩層從峭壁外側橫伸出一段狹窄岩帶，一側貼壁，另一側沒入看不見底的黑暗。",
                    requires=["ch012.cannotReturn"],
                    sets=["ch012.onLedge"],
                    next_scene="scene.ch012.rainLedge",
                )
            ],
        ),
        scene(
            "scene.ch012.rainLedge",
            "暴雨中的岩帶",
            "place.ch012.outerLedge",
            [
                "霧氣在深處翻騰，看不清岩層。冷風不斷從下方湧上。",
                "極遠處僅剩的一線灰白天光，正被厚重雲層吞沒。",
            ],
            [
                hs(
                    "hotspot.ch012.dropStone",
                    "投下碎石",
                    "以左手撥開薄沙。拾起碎石伸到岩帶外側鬆開。碎石先撞上下方突出岩壁，片刻後更深處又傳來第二聲輕響，再之後什麼都聽不見。她立刻把身體縮回去。",
                    journal_title="下方沒有底",
                    journal_body="岩帶外側投下碎石。先有一聲，再有第二聲，其後聽不見。",
                    sets=["ch012.droppedStone"],
                ),
                hs(
                    "hotspot.ch012.rainStarts",
                    "暴雨砸落",
                    "下方黑暗傳來低沉悶響。她問是不是要下雨。話音剛落，一滴雨砸在黑岩上，接著整片天幕像被撕開。雨聲吞沒風聲。",
                    journal_title="暴雨",
                    journal_body="暴雨忽然砸落。黑岩被打得發亮。",
                    requires=["ch012.droppedStone"],
                    sets=["ch012.rainStarted"],
                ),
                hs(
                    "hotspot.ch012.seekShelter",
                    "沿岩壁找躲雨處",
                    "岩帶積起薄水，鞋跟向外滑了半寸。「走。」「去哪裡喵……？」「躲雨。」一側岩帶仍向前延伸，暫時還能看見落腳位置。",
                    journal_title="沿岩帶前進",
                    journal_body="腳下濕滑。決定沿仍能看見落腳處的一側前進，尋找躲雨的地方。",
                    requires=["ch012.rainStarted"],
                    sets=["ch012.seekingShelter"],
                ),
                hs(
                    "hotspot.ch012.crossWater",
                    "越過橫穿的水流",
                    "走到轉折時，水流橫穿岩帶墜入外側黑暗。先以鞋尖探過水下石面，側身以左手按住岩壁踩過去，再向她伸出左手。她踩進方才試過的位置，晃了一下又貼回岩壁。",
                    journal_title="踩過水流",
                    journal_body="水流橫穿岩帶。先試過落點，再讓她踩同一處。",
                    requires=["ch012.seekingShelter"],
                    sets=["ch012.crossedWater"],
                ),
                hs(
                    "hotspot.ch012.moonStoneRain",
                    "雨水砸上月之石",
                    "一股水流砸在她胸前。她按住月之石。水流掠過的一瞬，她肩頭一小片淡藍流光忽然暗下去，下一息又重新浮現。變化只維持一瞬，隨即被雨幕遮住。目光在月之石上停了一瞬，隨即收回。「走。」",
                    journal_title="淡藍流光停了一瞬",
                    journal_body="雨水掠過月之石時，她肩頭淡藍流光暗了一瞬又浮現。月之石本身沒有另起反應。",
                    requires=["ch012.crossedWater"],
                    sets=["ch012.sawLightPause"],
                    reveals=["fact.character.luluLightPause"],
                ),
                hs(
                    "hotspot.ch012.slipRescue",
                    "她腳滑",
                    "她腳下一滑，半個身子往外側偏去。左手扣住她的手腕，自己也被拖得向外一晃。右手按向岩壁，食指與中指同時扣進濕滑岩縫。赤紅紋路亮起一瞬，指尖咬入黑岩。兩道細白裂痕從指尖向外延伸。將她拉回岩帶。",
                    journal_title="兩指扣入黑岩",
                    journal_body="她差點掉下去。兩根金屬手指扣進岩縫，黑岩留下兩道細白裂痕。自己也不知道為何能抓住。",
                    requires=["ch012.sawLightPause"],
                    sets=["ch012.rescuedSlip"],
                    erosion="ch12.gripRock",
                    reveals=["fact.character.whiteRockMarks"],
                ),
            ],
            [
                act(
                    "action.ch012.toRecess",
                    "鑽進岩壁凹陷",
                    "前方岩壁向內凹進一段。凹面不深，外沿突出一塊傾斜岩角，勉強遮住正面砸下的雨水。拉著她鑽進去。",
                    requires=["ch012.rescuedSlip"],
                    sets=["ch012.inRecess"],
                    next_scene="scene.ch012.rockRecess",
                )
            ],
            records=["record.ch012.cutMarks"],
        ),
        scene(
            "scene.ch012.rockRecess",
            "黑岩凹陷避雨",
            "place.ch012.rockRecess",
            [
                "雨勢仍然很大，至少不再直接砸在臉上。",
                "話音剛落，雨水從外沿漫進凹陷，將腳下黑泥一點點沖開。",
            ],
            [
                hs(
                    "hotspot.ch012.cutMarks",
                    "過分平直的石面",
                    "泥水過後露出一段平直得過分的石面。邊緣留著數道極淡平行切痕，不像自然崩裂。她問這裡是怎麼形成的。看了很久：「有人修過。」",
                    journal_title="有人修過",
                    journal_body="凹陷裡露出平行切痕與平整石面。判斷有人修過。誰修的，仍不知道。",
                    sets=["ch012.sawCutMarks"],
                    reveals=["fact.character.workedStone"],
                ),
                hs(
                    "hotspot.ch012.metalStake",
                    "漆黑金屬樁",
                    "石面另一側嵌著半截漆黑金屬樁。表面鏽蝕嚴重，樁身仍保持筆直。根部一圈較深凹痕與周圍自然裂紋並不相連。她問這種地方也有人修。沒有回答。",
                    journal_title="金屬樁",
                    journal_body="凹陷內側有鏽蝕金屬樁與等距小孔。痕跡規整，來歷不明。",
                    requires=["ch012.sawCutMarks"],
                    sets=["ch012.sawStake"],
                ),
                hs(
                    "hotspot.ch012.ration",
                    "黑色封裝食品",
                    "從暗袋取出一盒黑色封裝食品。她兩眼放光，看見銀白方塊後光淡了一半。「是那個東西啊喵。」「吃嗎……？」「不吃啊喵……沒有味道……不吃。」將方塊送入口中。",
                    journal_title="沒有味道的方塊",
                    journal_body="她不肯吃沒有味道的銀白方塊。自己吃了。",
                    requires=["ch012.sawStake"],
                    sets=["ch012.ateRation"],
                ),
                hs(
                    "hotspot.ch012.lightStop",
                    "水滴落上月之石",
                    "水珠濺上她臉頰，又落上胸前月之石。她髮梢、肩頭與手臂表面的淡藍流光同時收窄，短暫沉入半透明身體，下一息才再次浮現。水滴落上月之石的那一瞬，停下的是她身上的光。",
                    journal_title="停下的是她身上的光",
                    journal_body="水滴落上月之石時，停下的是她身上的淡藍流光。月之石沒有另作解釋。",
                    requires=["ch012.ateRation"],
                    sets=["ch012.sawLightStop"],
                    reveals=["fact.character.luluLightPause"],
                ),
            ],
            [
                act(
                    "action.ch012.finish",
                    "在凹陷裡等到雨勢稍緩",
                    "新出現的中指仍是銀白金屬，關節縫隙間看不見赤紅。緩緩彎了一下手指，又重新鬆開。外面暴雨仍響。",
                    requires=["ch012.sawLightStop"],
                    sets=["ch012.completed"],
                    completes=True,
                )
            ],
            records=["record.ch012.cutMarks"],
        ),
    ],
}

CH013 = {
    "id": "v1.script.ch013",
    "chapterId": "v1.ch013",
    "startSceneId": "scene.ch013.recessMorning",
    "locations": [
        {"id": "place.ch013.rockRecess", "arcId": "v1.arc.02", "displayName": "黑岩凹陷", "modernAffiliation": None},
        {"id": "place.ch013.oldClimb", "arcId": "v1.arc.02", "displayName": "斷崖上行舊道", "modernAffiliation": None},
        {"id": "place.ch013.highPlatform", "arcId": "v1.arc.02", "displayName": "裂痕關下方高位平台", "modernAffiliation": None},
    ],
    "items": [MOON, EGG],
    "records": [
        {
            "id": "record.ch013.brokenMarks",
            "placeId": "place.ch013.oldClimb",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "", "missing": True},
                {"text": "", "missing": True},
            ],
            "missingMask": ["刻線殘缺，讀法沒有浮上來"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch013.recessMorning",
            "雨勢轉細",
            "place.ch013.rockRecess",
            [
                "雨沒有停，只是從轟然砸落變成細密雨絲。凹陷裡的水已漫過靴底。",
                "她肩側淡藍流光比暴雨之前淡了許多。",
            ],
            [
                hs(
                    "hotspot.ch013.risingWater",
                    "越來越多的積水",
                    "「不知道先生……」「嗯。」「這裡水越來越多了喵……」沒有回答。目光沿著外側岩壁掃過。黑岩仍然濕滑。",
                    journal_title="積水漫過靴底",
                    journal_body="凹陷積水上升。外面仍不安全。",
                    sets=["ch013.sawWater"],
                ),
                hs(
                    "hotspot.ch013.oldPath",
                    "不屬於天然岩壁的痕跡",
                    "岩壁高處有削平過的邊角、腐蝕金屬樁，以及一個接一個的落腳位，像一條被歲月啃斷的路。她起初只覺得岩壁亂，看久了也察覺痕跡太整齊。「以前真的有人會走這裡喵……？」一截殘階斜露出來。「上面有路。」「你管那個叫路喵……？」「應該是。」",
                    journal_title="上面有路",
                    journal_body="岩壁上有人工落腳位與殘階。判斷上面有路。是否可靠，只說應該是。",
                    requires=["ch013.sawWater"],
                    sets=["ch013.sawOldPath"],
                    reveals=["fact.character.oldClimbPath"],
                ),
                hs(
                    "hotspot.ch013.findEgg",
                    "岩縫裡的灰白物",
                    "她鞋尖碰到積水下的硬物。黑岩縫裡卡著一顆灰白色的東西，只有上半截露出水面，外殼有細密紋路，約半個腦袋大小。她眼睛亮了，立刻蹲下要抱出來，試了幾次紋絲不動。「幫我弄出來喵……」",
                    journal_title="岩縫裡的蛋形物",
                    journal_body="岩縫裡有一顆灰白色蛋形物。她想取出，卻搬不動。",
                    requires=["ch013.sawOldPath"],
                    sets=["ch013.foundEgg"],
                    reveals=["fact.character.eggFound"],
                ),
                hs(
                    "hotspot.ch013.pullEgg",
                    "以金屬雙指取出",
                    "左手扣住弧面用力一拽，沒有動。右手食指與中指抵進石縫。黑岩裂響後，那顆灰白色東西鬆脫滾落，原處留下半圓凹坑。用左手掂量，隨手遞給她。她說好重。平靜看著她：「石頭。」她側頭瞪過來。灰白外殼沒有苔痕、沒有腐蝕，也沒有聲音、沒有熱度。看了一會，仍說：「石頭。」",
                    journal_title="石頭，還是蛋形物",
                    journal_body="以金屬雙指取出蛋形物。自己稱它石頭。她堅持那是蛋。外殼沒有聲音，也沒有熱度。物種與來源仍不知道。",
                    requires=["ch013.foundEgg"],
                    sets=["ch013.tookEgg"],
                    grants=["item.eggShaped"],
                    reveals=["fact.character.eggFound"],
                ),
            ],
            [
                act(
                    "action.ch013.startClimb",
                    "沿舊痕往上走",
                    "她把蛋形物抱緊。沒有繼續爭論。轉身沿著岩壁舊痕往上走。她跟了上去。",
                    requires=["ch013.tookEgg"],
                    sets=["ch013.startedClimb"],
                    next_scene="scene.ch013.oldClimb",
                )
            ],
        ),
        scene(
            "scene.ch013.oldClimb",
            "殘破上行舊道",
            "place.ch013.oldClimb",
            [
                "所謂的路，比她想像中還要糟糕。有些只剩半截石階，有些只留下金屬樁，更多地方只剩鑿出的落腳位。",
                "走得並不快。每到斷口都會先停半息。左手始終貼著岩壁。",
            ],
            [
                hs(
                    "hotspot.ch013.brokenSteps",
                    "半截石階",
                    "她問以前的人為什麼把通道修在這種地方。「不知道。」她視線落到外側缺了一大塊的石階。下方沒有地面，只有黑暗。她把話吞回去。",
                    journal_title="殘破舊道",
                    journal_body="舊道殘破。為何修在這裡，不知道。",
                    sets=["ch013.sawBrokenSteps"],
                ),
                hs(
                    "hotspot.ch013.unreadMarks",
                    "拼不成字形的刻線",
                    "斷階外沿殘留粗淺刻線。她想湊近，左手已攔在身前。「我只是想看一下喵……」「走。」經過時刻線她仍回頭看。那些線不像觀測塔文字，也不像石碑碑文。她說不出任何一筆的含義。沒有聲音。",
                    journal_title="看不懂的刻線",
                    journal_body="舊道上有殘缺刻線。她說不出讀法。沒有補完。",
                    requires=["ch013.sawBrokenSteps"],
                    sets=["ch013.sawUnreadMarks"],
                    reveals=["fact.character.unreadClimbMarks"],
                ),
                hs(
                    "hotspot.ch013.handEgg",
                    "高差前遞過蛋形物",
                    "前方落腳位比她膝蓋還高。她抱著東西試了兩次都爬不上去。伸出左手。她說不准扔，才把蛋形物遞過來。手臂微微下沉。「很重。」把東西放到平整石面，她才抓住手爬上去，立刻抱回懷裡。",
                    journal_title="先放下蛋形物",
                    journal_body="高差前她把蛋形物遞過來。先放到石面，再拉她上來。",
                    requires=["ch013.sawUnreadMarks"],
                    sets=["ch013.helpedClimb"],
                ),
                hs(
                    "hotspot.ch013.fallingRock",
                    "上方崩落的黑岩",
                    "上方傳來極輕碎裂聲。「靠裡。」將她連同懷裡的東西扯向岩壁內側。碎石擦著外側殘階滾落，墜向下方。很久都沒有聲音傳回來。「它是不是還在掉喵……？！」片刻後：「嗯。」「跟緊。」從那之後她沒有再往下看。",
                    journal_title="碎石沒有回聲",
                    journal_body="上方黑岩崩落。碎石墜下後很久沒有回聲。下方真相仍看不清。",
                    requires=["ch013.helpedClimb"],
                    sets=["ch013.dodgedRock"],
                ),
                hs(
                    "hotspot.ch013.narrowRidge",
                    "外側石脊",
                    "舊道繞過突出黑岩，只剩被雨水沖亮的石脊。避開中央，靴底落在靠近岩壁的舊凹槽。「照著踩。」她髮絲糊住臉，騰不出手。「看腳下。」「我看不見喵……！」伸出左手替她撥開髮絲。她踩進凹槽挪過轉角。",
                    journal_title="照著踩",
                    journal_body="窄脊上讓她照著落腳。替她撥開擋眼的髮絲。蛋形物始終沒有放下。",
                    requires=["ch013.dodgedRock"],
                    sets=["ch013.crossedRidge"],
                ),
            ],
            [
                act(
                    "action.ch013.toPlatform",
                    "踏上斷層平台",
                    "向上傾斜的黑岩忽然轉平。靴底踩過破碎石板，聲音比先前沉悶。那是一片相對平整的斷層平台。",
                    requires=["ch013.crossedRidge"],
                    sets=["ch013.onPlatform"],
                    next_scene="scene.ch013.highPlatform",
                )
            ],
            records=["record.ch013.brokenMarks"],
        ),
        scene(
            "scene.ch013.highPlatform",
            "高位平台",
            "place.ch013.highPlatform",
            [
                "破碎石板邊緣立著幾根斷掉的金屬柱，排列成弧線，像早已失去作用的護欄。",
                "她剛想鬆一口氣，卻發現人停住了。",
            ],
            [
                hs(
                    "hotspot.ch013.blackFog",
                    "下方的黑霧",
                    "不是一片霧，而是一整片吞沒下方世界的黑色霧海。斷崖一層壓著一層沉進霧裡。霧線之上，一座塔身般的巨大殘骸斜插在遠方崖壁間。再往下，什麼都看不清。",
                    journal_title="黑霧下方看不清",
                    journal_body="平台下是黑霧。更遠處有巨大殘骸斜插。霧下真相暫不揭露。",
                    sets=["ch013.sawFog"],
                ),
                hs(
                    "hotspot.ch013.lookBack",
                    "回望來路",
                    "她回頭望向來時方向。沒有觀測塔，沒有村落，沒有荒原，也沒有鏡面峭壁。只有雲霧、黑岩與雨後灰白天光。她耳朵垂下：「真的回不去了喵……」",
                    journal_title="回不去了",
                    journal_body="來路已被雲霧與黑岩隔開。觀測塔與村落都看不見了。",
                    requires=["ch013.sawFog"],
                    sets=["ch013.lookedBack"],
                ),
                hs(
                    "hotspot.ch013.eastView",
                    "東方的遠景",
                    "更遠的東方，雲層壓得很低。海霧與灰光之間似乎有一座孤島黑影。再遠些，一道彎月般輪廓橫在天與海交界，像山，也像被折斷後留下的東西。海平線盡頭還有幾點極小白影，像帆，又太遠。「那邊也是陸地喵……？！」「不知道。」",
                    journal_title="看不清的遠景",
                    journal_body="東方似有島影、彎月輪廓與極小白影。是不是陸地，不知道。",
                    requires=["ch013.lookedBack"],
                    sets=["ch013.sawEast"],
                    reveals=["fact.character.distantEast"],
                ),
                hs(
                    "hotspot.ch013.darkGate",
                    "斷崖間的人工黑影",
                    "黑霧對岸較近一處斷崖間，有一片巨大人工黑影。它像城牆，也像斷橋，更像嵌進懸崖邊緣的古老門戶。殘道都朝那裡匯聚。「那裡有路。」她說也可能有更大的麻煩。「嗯。」「那我們還要去喵……？」「沒有別的路。」",
                    journal_title="那裡有路",
                    journal_body="遠方人工黑影是舊道匯聚之處。沒有別的路。那裡是什麼，尚未確認。",
                    requires=["ch013.sawEast"],
                    sets=["ch013.sawDarkGate"],
                    reveals=["fact.character.highPlatform"],
                ),
                hs(
                    "hotspot.ch013.silentName",
                    "她無聲動了嘴唇",
                    "她望著那片人工黑影，嘴唇忽然動了一下。沒有聲音。停了片刻，又無聲地動了一次。最後仍然什麼都沒有說。那個名字停在舌尖，沒有出口。",
                    journal_title="名字沒有出口",
                    journal_body="她望著遠方黑影，嘴唇動了兩次，沒有發出聲音。那個名字沒有說出來。",
                    requires=["ch013.sawDarkGate"],
                    sets=["ch013.sawSilentName"],
                ),
            ],
            [
                act(
                    "action.ch013.finish",
                    "停在平台上",
                    "遠方那片伏在斷崖之間的人工黑影，在雨後灰光中沉默地等待著。",
                    requires=["ch013.sawSilentName"],
                    sets=["ch013.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH014 = {
    "id": "v1.script.ch014",
    "chapterId": "v1.ch014",
    "startSceneId": "scene.ch014.platformDawn",
    "locations": [
        {"id": "place.ch014.highPlatform", "arcId": "v1.arc.02", "displayName": "裂痕關下方高位平台", "modernAffiliation": None},
        {"id": "place.ch014.pavilion", "arcId": "v1.arc.02", "displayName": "半塌石亭", "modernAffiliation": None},
    ],
    "items": [MOON, EGG],
    "records": [
        {
            "id": "record.ch014.mapLines",
            "placeId": "place.ch014.pavilion",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "平台、霧海、對岸斷崖。遠處實心黑塊。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["最遠小圈未封口，後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch014.platformDawn",
            "天亮前的平台",
            "place.ch014.highPlatform",
            [
                "天色開始變淡。雨沒有停，只是比先前更細。黑霧仍在下方。",
                "遠方人工黑影比夜裡清楚了一點，看得見，卻還找不到能直接通過的路。",
            ],
            [
                hs(
                    "hotspot.ch014.cannotCross",
                    "現在過不去",
                    "殘道確實都指向那裡，只是中間斷得太多。收回視線：「先停一下。」「不過去喵……？」「現在不行。」她也覺得那邊很麻煩。",
                    journal_title="先停一下",
                    journal_body="對岸仍遠，中間斷路太多。現在不能過去。",
                    sets=["ch014.paused"],
                ),
                hs(
                    "hotspot.ch014.findPavilion",
                    "半塌石亭",
                    "舊道在平台旁分出岔口，其中一條貼壁向內，盡頭有半塌石製結構，遠看像矮小石亭。一半屋頂塌掉。「那裡可以坐喵……？」「可以。」",
                    journal_title="半塌石亭",
                    journal_body="平台旁有半塌石亭。可以暫時坐下。",
                    requires=["ch014.paused"],
                    sets=["ch014.foundPavilion"],
                ),
            ],
            [
                act(
                    "action.ch014.enterPavilion",
                    "走進石亭",
                    "先沿靠岩壁一側走一圈，鞋尖撥開鬆動碎石。殘留石梁暫時沒有落下碎屑，才在靠外位置停下。",
                    requires=["ch014.foundPavilion"],
                    sets=["ch014.inPavilion"],
                    next_scene="scene.ch014.pavilion",
                )
            ],
        ),
        scene(
            "scene.ch014.pavilion",
            "石亭裡的方位圖",
            "place.ch014.pavilion",
            [
                "石亭裡並不乾燥。雨水從塌掉的一側斜落進來，地上只剩一道較乾的窄帶。",
                "牆面上殘留幾道舊刻線，已經磨得很淡。",
            ],
            [
                hs(
                    "hotspot.ch014.wallMarks",
                    "牆上的舊刻線",
                    "有些刻線只剩半截，有些沿石縫斷開，拼不成完整字形。她湊近看了一會。沒有讀法浮上來。「看不出來喵……」她沒有替斷線補上缺失，只沿著牆面看過一遍便收回視線。",
                    journal_title="看不出來",
                    journal_body="石亭牆面刻線殘缺。她看不出來，也沒有補完。",
                    sets=["ch014.sawWallMarks"],
                ),
                hs(
                    "hotspot.ch014.drawMap",
                    "石板上的方位圖",
                    "她說不能就這樣忘掉，用鏽蝕金屬片蘸黑泥在石板上畫。先畫平台與邊緣，再抹出下方霧海，接著畫對岸斷崖。看不清的斷口沒有直接連上，只在兩端點下記號。最後在遠處點一個實心黑塊。最遠一側她沒有立刻落筆，只畫了幾個沒有封口的小圈。「那邊可能是島喵。」「可能……？」「太遠了，看不清喵。」「看不清的東西不能直接畫死。先留個空記號，以後看清楚了再補喵。」",
                    journal_title="看不清就留空",
                    journal_body="她在石板上畫方位。確認的黑影塗成實心，最遠小圈留著缺口。看不清的沒有畫死。",
                    requires=["ch014.sawWallMarks"],
                    sets=["ch014.drewMap"],
                    reveals=["fact.character.mapDrawn"],
                ),
                hs(
                    "hotspot.ch014.jessicaName",
                    "導師教過畫地圖",
                    "「妳會畫地圖……？」「當然會喵……以前導師教過本姑娘。」「傑西卡……？」金屬片停住。雨水打淡一小段黑線。她盯著那道線：「……不知道喵……那個名字有時候會自己冒出來……可是認真去想，反而什麼都想不起來了。」沒有追問。",
                    journal_title="傑西卡之名再次浮現",
                    journal_body="她說導師教過畫地圖。傑西卡這個名字再次浮現。她說認真去想反而想不起來。身分關係仍不清楚。",
                    requires=["ch014.drewMap"],
                    sets=["ch014.heardJessica"],
                    reveals=["fact.character.jessicaUnconfirmed"],
                ),
                hs(
                    "hotspot.ch014.moonStoneRecord",
                    "月之石記下線條",
                    "她屈指碰向胸前月之石。淡藍晶石沉靜一瞬，極細銀紋自石中浮起，交錯一瞬，很快隱去。肩側淡藍流光沒有變亮，也沒有向外擴散。盯著那一閃而逝的銀紋。此前打碎晶柱時，沒有見過這些細線。「這是……？」「在記錄喵。」",
                    journal_title="月之石在記錄",
                    journal_body="月之石浮出極細銀紋，她說在記錄。銀紋很快隱去。沒有光芒溢出。",
                    requires=["ch014.heardJessica"],
                    sets=["ch014.sawSilverLines"],
                    reveals=["fact.character.moonStoneRecordsMap"],
                ),
                hs(
                    "hotspot.ch014.recordRules",
                    "記錄也要挑",
                    "她說月之石可以留下文字、圖形和路線的樣子，留下來不等於看得懂，也不是什麼都能收進去。不懂的東西也不能亂改，要照著記下來。問她在觀測塔裡的時候，她耳朵貼到腦後：「……我忘了喵……」",
                    journal_title="留下來不等於看得懂",
                    journal_body="她說記錄要挑選，不懂也不能亂改。觀測塔裡她忘了記錄。",
                    requires=["ch014.sawSilverLines"],
                    sets=["ch014.heardRecordRules"],
                    reveals=["fact.character.recordSelective"],
                ),
            ],
            [
                act(
                    "action.ch014.continueTalk",
                    "聽她說記錄",
                    "她繼續補線。檐水暈開一小段時，她先抬頭找回亭外崖角，才重新落筆。遠處沒有封口的小圈，她沒有添上任何一筆。",
                    requires=["ch014.heardRecordRules"],
                    sets=["ch014.readyTalk"],
                    next_scene="scene.ch014.recorderTalk",
                )
            ],
            records=["record.ch014.mapLines"],
        ),
        scene(
            "scene.ch014.recorderTalk",
            "記錄者",
            "place.ch014.pavilion",
            [
                "石亭外雨水從檐角落下。她低頭看著石板上的線，聲音慢慢輕了下去。",
            ],
            [
                hs(
                    "hotspot.ch014.recorderWord",
                    "記錄者",
                    "她說有些東西如果沒有人記下來，就真的沒有了。不是壞掉，也不是丟掉。是從來沒有存在過一樣。「所以……記錄不是把東西寫下來……」「什麼……？」「是把它們留下來，不讓世界忘掉。」「導師說，能做到這件事的人，才叫記錄者。」「記錄者……？」「導師才是記錄者……本姑娘那時候只是研究學徒……」",
                    journal_title="記錄者概念",
                    journal_body="她說能把事物留下來、不讓世界忘掉的人，才叫記錄者。她說自己那時只是研究學徒。",
                    sets=["ch014.heardRecorder"],
                    reveals=["fact.character.recorderConcept"],
                ),
                hs(
                    "hotspot.ch014.memoryBreak",
                    "送交資料之後中斷",
                    "她說後來導師讓她把一批資料送去……話停住了。再開口，喉嚨裡只有很輕的氣音。金屬片尖端碰上石面，黑泥積成小點。那句沒有說完的話仍停在原處。「送去哪裡……？」「……不知道……」她按住額角。前面的事還能想起一點，後面忽然就沒有了。「這正常……？」同樣的中斷已經見過不止一次。「不知道。」",
                    journal_title="回憶中斷",
                    journal_body="她的回憶停在送交資料之後。送去哪裡，不知道。後面想不起來。沒有補完。",
                    requires=["ch014.heardRecorder"],
                    sets=["ch014.heardBreak"],
                    reveals=["fact.character.memoryBreak"],
                ),
                hs(
                    "hotspot.ch014.eggOnMap",
                    "蛋形物壓到地圖",
                    "她挪動膝蓋時，蛋形物滑出淺凹，壓在剛畫好的線上。她連忙抱住。看了一眼：「石頭是聽不見的。」她把蛋形物抱回懷裡，仍堅持那是蛋。沒有再爭論太久。被壓到的線糊了一小段。",
                    journal_title="地圖被壓糊",
                    journal_body="蛋形物滾出淺凹，壓糊一小段線。系統仍稱蛋形物。",
                    requires=["ch014.heardBreak"],
                    sets=["ch014.eggRolled"],
                ),
                hs(
                    "hotspot.ch014.redraw",
                    "雨停後重描",
                    "雨已經停了。她把蛋形物抵在兩塊碎石之間，刮掉被壓糊的黑泥，抬頭找回對岸斷崖，把線接回原處。再屈指碰向月之石。晶石內部再次浮出極細銀紋，很快沉下去。沒有聲音，也沒有光芒溢出。蛋形物仍安靜卡在碎石之間。",
                    journal_title="重描後再記錄",
                    journal_body="雨停後她重描被壓糊的線。月之石再次浮出銀紋。蛋形物沒有反應。",
                    requires=["ch014.eggRolled"],
                    sets=["ch014.redrewMap"],
                    reveals=["fact.character.moonStoneRecordsMap"],
                ),
            ],
            [
                act(
                    "action.ch014.finish",
                    "離開半塌石亭",
                    "天光從雲層後慢慢滲出。兩人離開石亭，重新踏上濕滑舊道。遠方人工黑影在雨後灰光中露出了更多輪廓。",
                    requires=["ch014.redrewMap"],
                    sets=["ch014.completed"],
                    completes=True,
                )
            ],
            records=["record.ch014.mapLines"],
        ),
    ],
}

CH015 = {
    "id": "v1.script.ch015",
    "chapterId": "v1.ch015",
    "startSceneId": "scene.ch015.leavePavilion",
    "locations": [
        {"id": "place.ch015.oldRoad", "arcId": "v1.arc.02", "displayName": "雨後舊道", "modernAffiliation": None},
        {"id": "place.ch015.approach", "arcId": "v1.arc.02", "displayName": "裂痕關外圍殘牆", "modernAffiliation": None},
        {"id": "place.ch015.giantGate", "arcId": "v1.arc.02", "displayName": "裂痕關坍塌巨門", "modernAffiliation": None},
    ],
    "items": [MOON, EGG],
    "records": [
        {
            "id": "record.ch015.mapRecall",
            "placeId": "place.ch014.pavilion",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "平台、霧海、對岸斷崖。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["離開石亭後，讀取條件不足"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch015.leavePavilion",
            "雨後舊道",
            "place.ch015.oldRoad",
            [
                "雨過之後，黑岩泛著冷冽濕光。半塌石亭很快被拋在身後。",
                "蛋形物依舊安靜。灰白外殼被天光照亮，邊緣泛著一層很淡的冷色。",
            ],
            [
                hs(
                    "hotspot.ch015.lookBack",
                    "回望石亭",
                    "她回頭看了一眼。石亭裡被雨水沖花的方位圖已經看不清。她收回視線，抱著蛋形物繼續往前。",
                    journal_title="方位圖看不清了",
                    journal_body="離開石亭後，石板上的方位圖已被雨水沖花。",
                    sets=["ch015.lookedBack"],
                ),
                hs(
                    "hotspot.ch015.twistedStake",
                    "新近扭曲的金屬樁",
                    "舊道短暫收窄。一根金屬樁中段有被向外折扭的痕跡，折口邊緣殘留向外翻起的毛刺。旁邊黑岩有刮痕，雨水還沒完全沖掉碎屑。鏽層裂開處露出更亮的金屬。幾粒細屑仍卡在樁與岩的接縫裡。",
                    journal_title="新近的刮痕",
                    journal_body="金屬樁被向外折扭，旁邊有刮痕與未沖走的碎屑。痕跡看起來不久。是誰留下的，仍不知道。",
                    requires=["ch015.lookedBack"],
                    sets=["ch015.sawStake"],
                    reveals=["fact.character.recentMarks"],
                ),
                hs(
                    "hotspot.ch015.fogFriction",
                    "霧下的輕微摩擦",
                    "她剛要開口，斷崖下方迷霧裡忽然傳來一聲極輕的摩擦，像什麼東西擦過濕冷岩面。兩人同時安靜。水珠落下後，那道聲音沒有再出現。抬手示意她先別出聲。霧面始終看不見更深處。「走。」",
                    journal_title="霧下有聲音",
                    journal_body="迷霧下傳來極輕摩擦，隨後不再出現。霧下是什麼，看不見。",
                    requires=["ch015.sawStake"],
                    sets=["ch015.heardFriction"],
                    reveals=["fact.character.fogFriction"],
                ),
            ],
            [
                act(
                    "action.ch015.toApproach",
                    "繼續向前",
                    "舊道逐漸離開貼崖窄處，路面變寬。石階連成能供多人並行的道路。前方牆影已經高過兩人身形。",
                    requires=["ch015.heardFriction"],
                    sets=["ch015.roadWidened"],
                    next_scene="scene.ch015.approach",
                )
            ],
            records=["record.ch015.mapRecall"],
        ),
        scene(
            "scene.ch015.approach",
            "多層修補的殘牆",
            "place.ch015.approach",
            [
                "兩側開始出現厚重牆基。有些早已塌成黑石堆，有些又被更深色石材與金屬樁重新壓住。",
                "新舊石料的接縫彼此錯開。",
            ],
            [
                hs(
                    "hotspot.ch015.repairLayers",
                    "不同時代的修補層",
                    "最底層石材已被雨水磨白，上方補強石切面仍清楚。幾根金屬樁穿過更早的補強層，斜嵌進下方牆基。她的目光始終落在越來越清楚的牆影上。",
                    journal_title="塌了又修",
                    journal_body="殘牆有多層修補。不同時代的石料與金屬樁疊在一起。",
                    sets=["ch015.sawRepairs"],
                    reveals=["fact.character.repairLayers"],
                ),
                hs(
                    "hotspot.ch015.nameGate",
                    "裂痕關",
                    "斷裂高台、橫倒石梁、半掩門柱與向兩側延伸的殘牆逐漸分開層次。她忽然停下：「裂痕關……」又更慢地念了一遍。嘴唇動了兩次，始終沒有下一個音節。她按住額角。名字仍在，再往後只剩空白。「不知道為什麼……可是這裡應該叫這個名字。」「本姑娘應該知道更多才對……可是想不起來。」",
                    journal_title="她叫出裂痕關",
                    journal_body="她無意識叫出裂痕關。為什麼叫這個名字、以前有沒有來過，她想不起來。",
                    requires=["ch015.sawRepairs"],
                    sets=["ch015.heardName"],
                    reveals=["fact.character.crackPassNamed"],
                ),
                hs(
                    "hotspot.ch015.placeAndThing",
                    "地方，還要有東西",
                    "想起石亭裡月之石曾浮起銀紋。問她月之石裡的記錄能不能看。她摸了摸吊墜。月之石安靜貼在衣襟上，沒有銀紋，也沒有亮起。「記錄不是不能看……只是要有地方……還要有東西。」等著。她說：「想不起來。」又低聲念了「地方……」「東西……」第二個詞之後便沒有了。最後鬆開月之石。",
                    journal_title="地方＋東西",
                    journal_body="她說記錄不是不能看，只是要有地方，還要有東西。後面想不起來。月之石沒有亮起。",
                    requires=["ch015.heardName"],
                    sets=["ch015.heardPlaceThing"],
                    reveals=["fact.character.placeAndThing"],
                ),
                hs(
                    "hotspot.ch015.scorchMarks",
                    "牆基焦痕與擦傷",
                    "牆基下有幾道不大的黑色焦痕，藏在補強石下方。旁邊金屬樁有扭曲與不規則擦傷，凹痕裡卡著淺色石粉。她問是不是被燒過。沒有回答。拂開積水後，水下露出更細痕跡，像尖銳硬物從牆根刮過。",
                    journal_title="焦痕與擦傷",
                    journal_body="牆基有焦痕與刮痕。是否被燒過，沒有下結論。",
                    requires=["ch015.heardPlaceThing"],
                    sets=["ch015.sawScorch"],
                    reveals=["fact.character.scorchMarks"],
                ),
            ],
            [
                act(
                    "action.ch015.toGate",
                    "穿過石梁下的窄縫",
                    "石道轉過緩彎，斷裂石梁壓在中央，底部被清出勉強能通過的縫。先俯身穿過。她把蛋形物壓緊，側身鑽過。等她站穩，前方忽然敞開。",
                    requires=["ch015.sawScorch"],
                    sets=["ch015.passedBeam"],
                    next_scene="scene.ch015.giantGate",
                )
            ],
            records=["record.ch015.mapRecall"],
        ),
        scene(
            "scene.ch015.giantGate",
            "坍塌巨門",
            "place.ch015.giantGate",
            [
                "兩側殘牆向外坍開，露出被灰白天光填滿的空地。風從開闊處迎面吹來。",
                "一座巨大的關門出現在前方。它比遠處看見時還要大。",
            ],
            [
                hs(
                    "hotspot.ch015.gateLook",
                    "巨大關門",
                    "門樓塌去半邊，斷裂石柱斜插在石道兩旁。另一側門柱仍立著。門洞下方沒有完全堵死，坍塌石梁之間被清出一條通路。她仰頭：「這門好大……」",
                    journal_title="坍塌巨門",
                    journal_body="前方是坍塌巨門。門洞下仍有清出的通路。",
                    sets=["ch015.sawGate"],
                ),
                hs(
                    "hotspot.ch015.innerWall",
                    "門後更深的牆影",
                    "最古老石材沉在底部。深色補強層疊在上方。門後道路向內折去。更深處橫著一道較低牆影，沒有外門高大，牆體卻更厚，貼著裂痕邊緣延伸，直到沒入霧裡。",
                    journal_title="更深層防線",
                    journal_body="巨門後方還有更低、更厚的牆影。更深之處被斷梁遮住。",
                    requires=["ch015.sawGate"],
                    sets=["ch015.sawInnerWall"],
                    reveals=["fact.character.arrivedCrackPass"],
                ),
                hs(
                    "hotspot.ch015.eggQuiet",
                    "安靜的蛋形物",
                    "她把蛋形物又托高一點。灰白外殼仍舊安靜，沒有孵化，也沒有反應。",
                    journal_title="蛋形物沒有反應",
                    journal_body="抵達巨門前，蛋形物依舊安靜。沒有反應。",
                    requires=["ch015.sawInnerWall"],
                    sets=["ch015.eggQuiet"],
                ),
            ],
            [
                act(
                    "action.ch015.finish",
                    "走向門洞",
                    "一滴水從門樓缺口落下。收回視線，沿著碎石間清出的通路走向門洞。她抱著蛋形物跟在後面。前方是裂痕關，像另一段路的開始。",
                    requires=["ch015.eggQuiet"],
                    sets=["ch015.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}


def main() -> None:
    write("ch011.json", CH011)
    write("ch012.json", CH012)
    write("ch013.json", CH013)
    write("ch014.json", CH014)
    write("ch015.json", CH015)


if __name__ == "__main__":
    main()
