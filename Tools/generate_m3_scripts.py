#!/usr/bin/env python3
"""產生 Ch.06～Ch.10 可玩劇本。文案依底稿，不補完缺失，不寫入作者層。"""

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

CH006 = {
    "id": "v1.script.ch006",
    "chapterId": "v1.ch006",
    "startSceneId": "scene.ch006.villageStart",
    "locations": [
        {"id": "place.ch006.village", "arcId": "v1.arc.02", "displayName": "廢棄聚落", "modernAffiliation": None},
        {"id": "place.ch006.emptyHouse", "arcId": "v1.arc.02", "displayName": "相對完整的房屋", "modernAffiliation": None},
        {"id": "place.ch006.plaza", "arcId": "v1.arc.02", "displayName": "廢棄聚落廣場", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch006.terminal",
            "placeId": "place.ch006.plaza",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "侵蝕反應：1.1%", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["終端文字崩碎，後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch006.villageStart",
            "死寂的村落",
            "place.ch006.village",
            [
                "空氣彷彿在這一刻凍結。死寂的村落裡，那抹微弱的燈光在破碎的石牆後，不自然地晃動了一下。",
                "露露仍抓著衣角。風停了。光又動了：平移、爬升，又忽然下沉，最後隱沒在坍塌的土牆後。",
            ],
            [
                hs(
                    "hotspot.ch006.shadow",
                    "爪牙般的影子",
                    "她指向一處映射的影子。一堆交錯的木質架子在月光下拉出宛如巨大爪牙般的陰影。「那是木頭。」目光仍停在那抹光最後出現的位置。",
                    journal_title="木頭的影子",
                    journal_body="她以為看見鬼。那只是木頭架子投下的影子。光仍在移動。",
                    sets=["ch006.sawShadow"],
                ),
                hs(
                    "hotspot.ch006.movingLight",
                    "移動的光",
                    "火把、燭火、月光折射，甚至殘骸間的螢光植物，都能解釋一道靜止的光。但它在移動。軌跡清晰，像有什麼東西正帶著它，在這片沉寂的廢墟中穿行。幽光在蒼藍瞳孔裡一閃，又沉回黑暗。",
                    journal_title="移動的光",
                    journal_body="村落裡有一道光在移動。沙塵平整，沒有腳印。",
                    sets=["ch006.sawMovingLight"],
                    reveals=["fact.character.movingLight"],
                ),
                hs(
                    "hotspot.ch006.noPrints",
                    "平整的沙塵",
                    "沿著光暈消失的方向掃過地面。沙塵平整，沒有腳印。她說也可能是幽靈，或者導師說過的夜行獸。沒有回答。",
                    journal_title="沒有腳印",
                    journal_body="光消失的方向沒有腳印。她提起夜行獸。那是什麼，仍不知道。",
                    requires=["ch006.sawMovingLight"],
                    sets=["ch006.checkedPrints"],
                ),
            ],
            [
                act(
                    "action.ch006.followLight",
                    "跟上那道光",
                    "朝光線最後消失的方向邁步。她猶豫了幾秒，還是跟了上來。剛跨過第一座廢棄的石製門欄，光源便消失了。不是熄滅。前一刻還在殘牆間晃動，下一刻便再也看不見。",
                    requires=["ch006.sawMovingLight"],
                    sets=["ch006.followedLight"],
                    next_scene="scene.ch006.emptyHouse",
                )
            ],
        ),
        scene(
            "scene.ch006.emptyHouse",
            "空屋",
            "place.ch006.emptyHouse",
            [
                "越往深處走，殘牆越密。一棟相對完整的房屋出現在前方。她推開半掩的木門，朽爛門軸擦出一聲乾澀長響。",
                "沉積了不知多少年的塵土味撲面而來，裡面卻沒有腐爛的惡臭。",
            ],
            [
                hs(
                    "hotspot.ch006.room",
                    "矮床與空杯",
                    "門後先露出一張矮床。床褥乾癟，床沿搭著半條褪色布料。旁邊的木桌上擱著一只空杯，兩張高低不同的矮凳都收在桌下。抽屜裡空無一物。",
                    journal_title="空屋",
                    journal_body="屋內有床、空杯與矮凳。抽屜是空的。",
                    sets=["ch006.sawRoom"],
                ),
                hs(
                    "hotspot.ch006.cabinet",
                    "木櫃與骨雕",
                    "櫃裡幾件編織紋路古怪的衣物仍疊著，最上方覆著一層完整的灰。櫃旁一雙鞋尖朝外，並排對著房門。床腳躺著一隻用不知名獸骨雕成的小獸。她撿起來，模糊看見一個孩子坐在床邊，聲音卻傳不到耳邊。輪廓散開後，她把骨雕放回原處。",
                    journal_title="骨雕",
                    journal_body="床腳有一隻骨雕小獸。她彷彿看見孩子，臉看不清，聲音也傳不到。屋內沒有遺骸。",
                    sets=["ch006.sawCarving"],
                    reveals=["fact.character.emptyHomes"],
                ),
                hs(
                    "hotspot.ch006.jars",
                    "封閉容器",
                    "裡間幾乎被一座巨大石台佔滿。她掀開蓋子，細小顆粒才剛被碰到，便無聲塌陷，化成黑色乾粉。第二個也是。第三個只剩一層黏在底部的黑痕。",
                    journal_title="化成黑粉",
                    journal_body="容器裡的東西一碰就塌成黑粉。沒有能吃的。",
                    requires=["ch006.sawCarving"],
                    sets=["ch006.sawJars"],
                ),
                hs(
                    "hotspot.ch006.hiddenSlot",
                    "石台暗格",
                    "指尖沿著台角移動，在底部摸到一道更深的細縫。暗格滑出，裡面只有一塊灰褐色的東西。她聞了聞，沒有氣味，也刮不下碎屑。敲在石台邊，只發出近似金屬的悶響。她張口便想去咬。右手扣住她的手腕。「會死。」",
                    journal_title="暗格裡的東西",
                    journal_body="暗格裡有一塊灰褐色東西。沒有氣味，刮不碎。她想咬，被攔住。",
                    requires=["ch006.sawJars"],
                    sets=["ch006.foundBlock"],
                ),
            ],
            [
                act(
                    "action.ch006.fleeSmoke",
                    "衝出屋門",
                    "灰褐色塊狀物砸在地上，碎成數瓣。濃煙從裂口湧出。屏住呼吸，將她扛上肩，衝出房間，直到主街較開闊處才放下。屋門裡的濃煙沒有立刻散去。",
                    requires=["ch006.foundBlock"],
                    sets=["ch006.leftHouse"],
                    next_scene="scene.ch006.plaza",
                )
            ],
        ),
        scene(
            "scene.ch006.plaza",
            "廣場與石碑",
            "place.ch006.plaza",
            [
                "兩人順著主幹道繼續前行。兩側石屋一棟比一棟高。再往前，視野隨之一空。大片青石板沿弧線鋪成一座寬闊廣場。",
                "廣場中心是一座乾涸水池。水池後方橫著一片半塌拱廊，巨大的石碑從殘拱後升起。碑頂早已崩裂，碑面也被歲月磨得無法辨認。",
            ],
            [
                hs(
                    "hotspot.ch006.upperLight",
                    "牆上橫移的光",
                    "一抹幽光從對面二層石牆上平穩滑過。月光仍從原來的方向落下，牆上的亮斑卻在橫向移動。「不是月光……」四周仍沒有腳步。",
                    journal_title="不是月光",
                    journal_body="牆上的亮斑橫向移動。不是月光。仍看不見是什麼在帶著它。",
                    sets=["ch006.sawUpperLight"],
                ),
                hs(
                    "hotspot.ch006.street",
                    "主街與旗桿",
                    "深灰色石板大半被黃沙埋住。每隔一段距離，路旁便凹下一道乾涸排水渠。風化旗桿頂端空空蕩蕩，金屬環被風吹得輕輕撞擊。",
                    journal_title="空街",
                    journal_body="主街仍看得出規劃。旗桿上什麼也沒有。",
                    sets=["ch006.sawStreet"],
                ),
                hs(
                    "hotspot.ch006.stele",
                    "石碑",
                    "斑駁的碑面覆蓋著厚厚灰塵。銀白食指觸上碑面。掌骨深處忽然湧起熟悉的灼熱。接觸處亮起一點幽藍，光紋沿著碑面刻痕向上攀升。",
                    journal_title="石碑亮起",
                    journal_body="右手觸上石碑後，碑面亮起幽藍光紋。掌骨深處灼熱。",
                    sets=["ch006.touchedStele"],
                    erosion="ch06.detect.1.1",
                ),
                hs(
                    "hotspot.ch006.terminal",
                    "沙中的金屬裝置",
                    "一座半埋在黃沙裡的金屬裝置正在震動。銀藍色外殼上浮出閉目的眼瞳徽記。徽記睜開後，半空凝成一行文字。她嘴唇無聲地跟著那些字形動了動。隨後光流扭曲，整行文字從右向左接連崩碎。她低聲念出剛才看見的詞：「侵蝕……？」",
                    journal_title="侵蝕反應",
                    journal_body="終端顯示「侵蝕反應：1.1%」。文字隨即崩碎。她念出「侵蝕」，其餘沒有留下。",
                    requires=["ch006.touchedStele"],
                    sets=["ch006.sawDetect"],
                    reveals=["fact.character.erosionDetect"],
                ),
            ],
            [
                act(
                    "action.ch006.finish",
                    "看著熄滅的終端",
                    "廣場重新陷入死寂。她仍望著已經空無一物的半空。那個詞落下後，終端沒有再亮起。",
                    requires=["ch006.sawDetect"],
                    sets=["ch006.completed"],
                    completes=True,
                )
            ],
            records=["record.ch006.terminal"],
        ),
    ],
}

CH007 = {
    "id": "v1.script.ch007",
    "chapterId": "v1.ch007",
    "startSceneId": "scene.ch007.plaza",
    "locations": [
        {"id": "place.ch007.plaza", "arcId": "v1.arc.02", "displayName": "最後的石碑", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch007.lastStele",
            "placeId": "place.ch007.plaza",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "當時間再次停止。", "missing": False},
                {"text": "曙光歷1872年。月面出現大量", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["碑面剝落，缺字不補"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch007.plaza",
            "清出碑文",
            "place.ch007.plaza",
            [
                "那個詞落下後，終端沒有再亮起。風從半塌的拱廊間穿過。",
                "她問剛才那行字是否看得懂。回答：「沒有。」她說自己明明不認得那些字，卻知道它們是「侵蝕反應：1.1%」。",
            ],
            [
                hs(
                    "hotspot.ch007.fingerHeat",
                    "銀白食指",
                    "抬起右手。銀白食指在灰暗天光下泛著冷光。「石碑亮起時，這裡也在發熱。」她問那個數字是不是在檢測這隻手。回答：「可能。」",
                    journal_title="檢測",
                    journal_body="石碑亮起時，右手發熱。那個數字是否在檢測這隻手，只能說可能。",
                    sets=["ch007.checkedFinger"],
                ),
                hs(
                    "hotspot.ch007.clearSand",
                    "碑座下的積沙",
                    "她以手掌掃開表層浮沙。一塊壓在碑座旁的石頭紋絲不動。左手扣住石塊邊緣，將碎石緩緩抬離碑面。最後一層積沙滑落，一段黑色碑面逐漸露出。",
                    journal_title="清沙",
                    journal_body="碑座下方另有更深、更古老的刻字。字形與終端文字相似，卻遠沒有那般工整。",
                    sets=["ch007.clearedSand"],
                ),
                hs(
                    "hotspot.ch007.firstRead",
                    "第一行刻痕",
                    "她將指尖落在第一道凹痕上。碑上的線條依舊陌生，某個讀法卻毫無徵兆地浮進腦海。「當時間再次停止。」聲音仍是她的，停頓與語調卻平直得近乎陌生。她猛地抽回手。「剛才那句……是我說的喵……？」「嗯。」「可是我不認得那些字。」「但妳念出來了。」",
                    journal_title="當時間再次停止",
                    journal_body="她念出「當時間再次停止。」她說自己不認得那些字。把字形畫到沙上後，她仍看不懂。",
                    requires=["ch007.clearedSand"],
                    sets=["ch007.readFirstLine"],
                    reveals=["fact.character.unknownScriptRead"],
                ),
                hs(
                    "hotspot.ch007.copyFail",
                    "沙上的複製",
                    "依照碑上的形狀在沙面描摹。她指出接錯的轉折。第一行被完整複製下來後，她說：「看不懂喵……」又照著手指自行移動的方向再畫一遍，仍看不懂。掌心抹過沙地，那些複製出的線條全部被擦去。",
                    journal_title="畫下來就看不懂",
                    journal_body="把碑文畫到沙上後，她看不懂。缺的不是筆畫，而是她自己也說不清的讀法。",
                    requires=["ch007.readFirstLine"],
                    sets=["ch007.copiedFailed"],
                ),
            ],
            [
                act(
                    "action.ch007.readDates",
                    "繼續讀下方碑文",
                    "目光移向下一行時，另一段含義已自行浮現。「曙光歷1752年。」「奉觀月塔之命，建立第一觀測站。」她閉上眼想了片刻，再睜開時，眉間仍只有茫然。",
                    requires=["ch007.readFirstLine"],
                    sets=["ch007.readStation"],
                    next_scene="scene.ch007.steleLower",
                    reveals=["fact.character.observeStation"],
                )
            ],
            records=["record.ch007.lastStele"],
        ),
        scene(
            "scene.ch007.steleLower",
            "殘缺的紀錄",
            "place.ch007.plaza",
            [
                "孤月仍停在原來的位置，冰冷而明亮。",
                "石碑的更下方仍有幾行碑文埋在沙裡。",
            ],
            [
                hs(
                    "hotspot.ch007.year1872",
                    "曙光歷1872年",
                    "「曙光歷1872年。月面出現大量■■■■」中間一段碑面已經剝落。她試了幾次，只能越過那組殘缺文字。「觀測站開始長期記錄。」問：「是說月亮會變……？」「嗯。」她仰起頭。「可是……它現在連位置都沒有動過喵……」",
                    journal_title="缺字的月面紀錄",
                    journal_body="曙光歷1872年那行有一段碑面剝落。缺字無法補上。月亮仍停在原處。",
                    sets=["ch007.read1872"],
                    reveals=["fact.character.moonUnmoved"],
                ),
                hs(
                    "hotspot.ch007.slab",
                    "下沉的青石板",
                    "碑座下方細沙正沿著縫隙向下流。一塊青石板猛地向碑面傾去。左肩抵住石板邊緣。她找來池沿一塊黑色石條，墊進石板下方。石條中央浮出一條細裂，卻沒有斷開。左肩沾滿石屑，外套肩線被磨開一道口子。「能動。」「一點。」",
                    journal_title="撐住石板",
                    journal_body="清沙時青石板傾倒。左肩抵住後，以石條墊住。肩膀有一點疼。碑面保住了。",
                    requires=["ch007.read1872"],
                    sets=["ch007.savedStele"],
                ),
                hs(
                    "hotspot.ch007.missingShard",
                    "對不上的碎片",
                    "她找到兩塊帶有刻痕的黑色碎片。第一塊弧度與缺口錯開。第二塊能貼近斷口，刻痕卻在相接處岔向另一側。剩下的只有幾片不帶刻痕的碎屑。「找不到的部分，只能空著了喵……」",
                    journal_title="空著的缺口",
                    journal_body="碑面缺了一塊。找到的碎片對不上。找不到的部分只能空著。",
                    requires=["ch007.savedStele"],
                    sets=["ch007.leftGap"],
                ),
                hs(
                    "hotspot.ch007.laterYears",
                    "其後的年份",
                    "「曙光歷18■■■。北境出現巨大■■■■，■■未知。」年份已被磨掉，後面的名字也看不清。下一行保存得相對完整：「曙光歷1888年。凡觀測者，每月接受一次侵蝕檢測。」兩人同時看向已經熄滅的終端。「所以……那台終端原本不是為你準備的喵……」「嗯。」「侵蝕，不只出現在我身上。」她問侵蝕是不是一種病。回答：「不知道。」",
                    journal_title="每月檢測",
                    journal_body="碑文寫著觀測者每月接受一次侵蝕檢測。更早一行缺字。侵蝕是否為病，仍不知道。",
                    requires=["ch007.leftGap"],
                    sets=["ch007.readDetectRule"],
                ),
                hs(
                    "hotspot.ch007.lastLines",
                    "最後的碑文",
                    "「曙光歷1896年。第一石柱恢復正常。」其後再也找不到新的日期，只有一大片未曾刻字的空白。「第一石柱是什麼喵……？」「不知道。」最底部字形更深：「願觀測永不滅。」她問這裡不會還有人。回答：「也許吧。」",
                    journal_title="紀錄停在1896年",
                    journal_body="碑文停在曙光歷1896年。第一石柱是什麼，仍不知道。最底部寫著「願觀測永不滅。」",
                    requires=["ch007.readDetectRule"],
                    sets=["ch007.readLastLines"],
                    reveals=["fact.character.firstPillarNamed"],
                ),
            ],
            [
                act(
                    "action.ch007.seeTower",
                    "離開廣場",
                    "夜幕邊緣正在變淡。她說，明明不認識的字從嘴裡說出來，比看見怪物還可怕。沿著先前幽光消失的方向穿過長街。一抹淡黃光芒從左側屋脊上掠過。光束另一端，連著高地上一座仍在運轉的塔。「原來不是燈在走喵……」",
                    requires=["ch007.readLastLines"],
                    sets=["ch007.completed"],
                    completes=True,
                )
            ],
            records=["record.ch007.lastStele"],
        ),
    ],
}

CH008 = {
    "id": "v1.script.ch008",
    "chapterId": "v1.ch008",
    "startSceneId": "scene.ch008.towerApproach",
    "locations": [
        {"id": "place.ch008.towerApproach", "arcId": "v1.arc.02", "displayName": "觀測塔前", "modernAffiliation": None},
        {"id": "place.ch008.towerInterior", "arcId": "v1.arc.02", "displayName": "觀測塔內部", "modernAffiliation": None},
        {"id": "place.ch008.observatory", "arcId": "v1.arc.02", "displayName": "塔頂觀測室", "modernAffiliation": None},
    ],
    "items": [
        MOON,
        {"id": "item.badge30101", "playerVisibleName": "編號30101徽章", "trueCategory": None, "authorOnly": False},
    ],
    "records": [
        {
            "id": "record.ch008.badge30101",
            "placeId": "place.ch008.towerApproach",
            "anchorItemId": "item.badge30101",
            "fragments": [
                {"text": "30101", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["徽章含義想不起，後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch008.towerApproach",
            "仍在運轉的塔",
            "place.ch008.towerApproach",
            [
                "那座高塔矗立在村落外圍深處。灰白色巨石層層壘起，塔身表面遍布裂痕。",
                "一道淡黃光芒從塔身上方轉出，掃過臺階與腳邊的黃沙。她說：「它還在轉喵……」",
            ],
            [
                hs(
                    "hotspot.ch008.tower",
                    "高塔",
                    "廣場上的石碑早已殘破，周圍房屋也幾乎全部倒塌。唯獨眼前這座高塔仍維持著原本的輪廓。問這裡是否很久沒有人來過。回答：「不知道。」",
                    journal_title="高塔",
                    journal_body="村落裡只有這座高塔仍維持輪廓。塔頂的光還在轉。",
                    sets=["ch008.sawTower"],
                ),
                hs(
                    "hotspot.ch008.badge",
                    "沙中的徽章",
                    "她撥開黃沙，一枚約半個掌心大小的圓形徽章出現。拂過凹槽後，五個數字逐漸顯露出來。「30101。這是編號還是什麼喵……？」搖頭。一對相向的月牙與中央瞳形紋路，和門頭、先前發藍光的裝置相同。她說好像見過，可是想不起來。",
                    journal_title="30101",
                    journal_body="拾得一枚徽章，上面是30101與雙月牙瞳形紋。含義仍不知道。她說好像見過，想不起來。",
                    sets=["ch008.foundBadge"],
                    grants=["item.badge30101"],
                    reveals=["fact.character.badge30101"],
                ),
                hs(
                    "hotspot.ch008.badgeTouch",
                    "以右手觸碰徽章",
                    "銀白食指剛碰到徽章邊緣，一股冰冷沿著指骨向內刺入。掌骨深處驟然灼熱。周圍景象被撕開。廣場忽然被無數模糊身影填滿。所有人的嘴都在動，傳入耳中的卻只有沙沙聲。臉看不清。片刻之間，那些身影碎成微光。回過神後，只說：「有人。」「他們，真的活過。」",
                    journal_title="他們真的活過",
                    journal_body="右手觸碰徽章後，看見廣場上曾有人。臉看不清，聲音也只剩沙沙聲。他們真的活過。",
                    requires=["ch008.foundBadge"],
                    requires_item="item.badge30101",
                    sets=["ch008.sawPast"],
                    erosion="ch08.badgeContact",
                    reveals=["fact.character.peopleLived"],
                ),
            ],
            [
                act(
                    "action.ch008.enterTower",
                    "推開石門",
                    "將徽章收進外套內側暗袋。低沉的摩擦聲響起，大量灰塵落下。塔內空氣冰冷而乾燥。牆壁裡嵌著金屬構件，接縫依然嚴密。",
                    requires=["ch008.sawPast"],
                    sets=["ch008.enteredTower"],
                    next_scene="scene.ch008.towerInterior",
                )
            ],
            records=["record.ch008.badge30101"],
        ),
        scene(
            "scene.ch008.towerInterior",
            "塔內",
            "place.ch008.towerInterior",
            [
                "第一扇半開的門後，長桌上還擺著幾件生鏽工具。另一間房裡，石床沿著牆面整齊排列。幾間房裡都空著。",
                "積塵上只有兩串新鮮的腳印。",
            ],
            [
                hs(
                    "hotspot.ch008.rooms",
                    "空房間",
                    "工具、矮凳、石床與金屬扣件都還在。第三間房中央留著一張弧形長桌，座椅全都朝向同一面牆。牆上的金屬板黯淡無光。",
                    journal_title="空房",
                    journal_body="塔內房間空著。生活痕跡還在，人沒有留下。",
                    sets=["ch008.sawRooms"],
                ),
                hs(
                    "hotspot.ch008.storage",
                    "儲藏區",
                    "金屬門上的符號，她念成「■■儲藏區」。櫃內整齊排列著密封容器。取出一份，封裝表面仍印著那對月牙與瞳形紋路。她眼睛一亮：「食物喵……！」",
                    journal_title="儲藏區",
                    journal_body="儲藏區門上有缺字。櫃裡有密封容器。是否能吃，仍不確定。",
                    sets=["ch008.foundStorage"],
                ),
                hs(
                    "hotspot.ch008.ration",
                    "黑色內盒",
                    "她指尖貼上黑盒：「■■營養……原錠。」「萬象……■■研究院。」盒底還有「曙光歷1890年。」拆開後，銀白方塊沒有氣味，也幾乎壓不動。咬下一小角。「沒有味道。」先前反覆抽動的疼痛沒有再次出現。「但不餓了。」她咬了一口，把碎屑吐進掌心。",
                    journal_title="沒有味道的方塊",
                    journal_body="盒上文字有缺字。方塊沒有味道，吃下後不再那麼餓。其餘幾盒收進暗袋。",
                    requires=["ch008.foundStorage"],
                    sets=["ch008.ateRation"],
                    grants=["item.rationBox"],
                ),
                hs(
                    "hotspot.ch008.stairs",
                    "盤旋石階",
                    "最初幾層還能看見床鋪、書架與餐具。再往上，生活留下的東西漸漸少了，只剩工作臺、金屬櫃與黯淡的晶體面板。更高處只剩觀測設備、殘缺星圖與破裂鏡片。",
                    journal_title="向上的石階",
                    journal_body="塔越往上，生活痕跡越少，觀測設備越多。牆上弧線旁的文字已無法辨認。",
                    requires=["ch008.ateRation"],
                    sets=["ch008.climbed"],
                ),
            ],
            [
                act(
                    "action.ch008.toObservatory",
                    "推開金屬大門",
                    "門上刻著月牙徽記。以左手抵住門扉，緩緩向內推開。門後是一座巨大的圓形空間。中央矗立著一台陌生的裝置。她碰過按鍵、凹槽與晶體，沒有任何東西亮起。",
                    requires=["ch008.climbed"],
                    sets=["ch008.enteredObservatory"],
                    next_scene="scene.ch008.observatory",
                )
            ],
        ),
        scene(
            "scene.ch008.observatory",
            "沒有月亮的天空",
            "place.ch008.observatory",
            [
                "周圍設備大多由金屬構件拼接而成。中央的裝置卻幾乎看不見拼接痕跡。平台上的黑色把手沒有鏽蝕。",
                "右手食指忽然傳來一陣灼熱。銀白指骨深處，幾道赤紅紋路緩緩亮起。",
            ],
            [
                hs(
                    "hotspot.ch008.handle",
                    "黑色把手",
                    "「它在回應。」走到平台前，抬起右手，緩緩碰向黑色把手。世界驟然翻轉。群星遍布。一座神庭懸浮於雲端之上。視線越過神庭，在群星之間搜尋。沒有月亮。下一瞬，整幅畫面驟然崩潰。",
                    journal_title="無月的天空",
                    journal_body="碰觸黑色把手後，看見群星與懸浮神庭。那片天空裡沒有月亮。畫面隨即崩潰。",
                    sets=["ch008.touchedHandle"],
                    erosion="ch08.observatoryHandle",
                    reveals=["fact.character.skyWithoutMoon"],
                ),
                hs(
                    "hotspot.ch008.moonNow",
                    "破碎穹頂外的孤月",
                    "透過觀測室破碎的穹頂看向夜空。那輪巨大的孤月依舊懸掛在世界盡頭。「我看見了天空。」「那時候，天空裡沒有月亮。」她過了很久才低聲開口：「……可是，月亮不是一直都在那裡嗎……？」",
                    journal_title="月亮仍在",
                    journal_body="記錄景象裡沒有月亮。眼前的孤月仍停在原處。她問月亮不是一直都在那裡嗎。",
                    requires=["ch008.touchedHandle"],
                    sets=["ch008.sawMoonNow"],
                    reveals=["fact.character.skyWithoutMoon"],
                ),
            ],
            [
                act(
                    "action.ch008.finish",
                    "望著那輪孤月",
                    "沉默了很久，才吐出三個字。「不知道。」",
                    requires=["ch008.sawMoonNow"],
                    sets=["ch008.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH009 = {
    "id": "v1.script.ch009",
    "chapterId": "v1.ch009",
    "startSceneId": "scene.ch009.rooftop",
    "locations": [
        {"id": "place.ch009.rooftop", "arcId": "v1.arc.02", "displayName": "塔頂", "modernAffiliation": None},
        {"id": "place.ch009.controlRoom", "arcId": "v1.arc.02", "displayName": "塔頂控制室", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch009.inspectComplete",
            "placeId": "place.ch009.controlRoom",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "巡檢完成", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["按鍵無回應，後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch009.rooftop",
            "塔頂光源",
            "place.ch009.rooftop",
            [
                "天空中，那輪孤月依舊懸在原處。",
                "走到塔頂另一側時，遠處那束引導前來的燈光，依舊筆直投向黑暗中的村落。",
            ],
            [
                hs(
                    "hotspot.ch009.beam",
                    "投向村落的光柱",
                    "沿著光柱反向望去。一扇不起眼的石門藏在殘破護牆後方，那道光正從門後穿出。",
                    journal_title="光從門後出來",
                    journal_body="引導前來的光，來自塔頂一扇石門後方。",
                    sets=["ch009.foundDoor"],
                ),
            ],
            [
                act(
                    "action.ch009.enterControl",
                    "推開石門",
                    "門面沒有把手。以左掌抵住石門，緩緩發力。門後沒有揚起灰塵，只有一股微涼而乾燥的空氣。中央是一座巨大的聚光裝置。深處一顆拳頭大小的晶體持續散發著光芒。",
                    requires=["ch009.foundDoor"],
                    sets=["ch009.enteredControl"],
                    next_scene="scene.ch009.controlRoom",
                )
            ],
        ),
        scene(
            "scene.ch009.controlRoom",
            "控制室",
            "place.ch009.controlRoom",
            [
                "工作臺上沒有積灰。幾件檢修工具依照長短排列整齊。",
                "身後忽然傳來一聲悶響，石門自行合攏。牆壁縫隙中的冷光隨之亮起。",
            ],
            [
                hs(
                    "hotspot.ch009.tools",
                    "檢修工具",
                    "她用指腹在桌面上輕輕抹過，沒有沾到半點灰塵。抽出其中一件細長器具，又沿著原來的凹槽放了回去。",
                    journal_title="沒有灰塵的工作臺",
                    journal_body="控制室工作臺沒有積灰。工具按輪廓嵌在凹槽裡。",
                    sets=["ch009.sawTools"],
                ),
                hs(
                    "hotspot.ch009.lockedDoor",
                    "合攏的石門",
                    "雙手扣住門縫，石門仍紋絲不動。內側沒有鎖舌，也看不見能夠拉動的機關。她貼著牆尋找，只傳回沉悶的空響。",
                    journal_title="門關了",
                    journal_body="石門自行合攏。向內拉不開。當時還不知道門是向外推的。",
                    sets=["ch009.doorLocked"],
                ),
                hs(
                    "hotspot.ch009.footsteps",
                    "門外的腳步",
                    "控制臺角落的指示燈亮起一瞬綠光，隨即熄滅。門外傳來極輕的腳步。每一步的間隔幾乎相同。最後一步落下後，聲音停在門外。",
                    journal_title="門外的腳步",
                    journal_body="綠燈閃過之後，門外有規律的腳步。最後停在門外。",
                    requires=["ch009.doorLocked"],
                    sets=["ch009.heardSteps"],
                ),
                hs(
                    "hotspot.ch009.inspector",
                    "走進來的身影",
                    "厚重石門緩緩向內推開。最先出現的是一隻握著維修工具的手。部分關節已被冰冷金屬取代。半張蒼老的人臉，另一半被黯淡金屬取代。它沒有看向兩人，徑直朝控制臺走去。她髮絲與手臂表面浮起淡藍流光，本人沒有察覺。",
                    journal_title="巡檢的身影",
                    journal_body="一個半人半金屬的身影走進來，沒有看向這邊。它開始檢查設備。",
                    requires=["ch009.heardSteps"],
                    sets=["ch009.sawInspector"],
                ),
                hs(
                    "hotspot.ch009.duty",
                    "檢查與校正",
                    "它打開檢修板，調整內部構件，再重新合攏。隨後校正聚光裝置的鏡面。每完成一次調整，便退開半步，望向光柱落入射孔的位置。最後光柱邊緣不再晃動。",
                    journal_title="它在校正",
                    journal_body="那道身影按固定順序檢查設備，並校正鏡面。光柱比先前更集中。",
                    requires=["ch009.sawInspector"],
                    sets=["ch009.watchedDuty"],
                    reveals=["fact.character.inspectorDuty"],
                ),
                hs(
                    "hotspot.ch009.button",
                    "磨損的按鍵",
                    "它站在地面兩道磨痕之間，食指把中央最深的按鍵壓到底部。按鍵沒有亮起。周圍的指示燈也沒有任何變化。它仍維持著按壓的動作，數息後才抬起。",
                    journal_title="沒有回應的按鍵",
                    journal_body="它按下那枚磨損的按鍵。按鍵沒有亮起。它仍完成了這個動作。",
                    requires=["ch009.watchedDuty"],
                    sets=["ch009.sawButton"],
                ),
                hs(
                    "hotspot.ch009.core",
                    "胸口的裂口",
                    "它彎腰整理工具時，胸前破敗衣料滑向一側。裂口深處看不見齒輪，也沒有裸露的金屬骨架。只有一團赤紅色的半流體物質，緩慢搏動。",
                    journal_title="胸口的赤紅",
                    journal_body="它胸口裂口裡有一團赤紅、緩慢搏動的東西。用途仍不知道。她當時沒有看見。",
                    requires=["ch009.sawButton"],
                    sets=["ch009.sawCore"],
                    reveals=["fact.character.redCoreSeen"],
                ),
                hs(
                    "hotspot.ch009.passBy",
                    "經過身旁",
                    "它經過身旁時，右手食指忽然灼熱。赤紅紋路伴隨那具軀殼胸口的搏動一明一滅。以左手扣住右腕。它停下腳步，視線落在發亮的右手上，沒有移向臉。數息後，它重新低下頭，從身旁走過，推開石門離開。",
                    journal_title="它看了右手",
                    journal_body="經過時右手亮起。它停下看了那隻手，隨後離開。沒有攻擊。",
                    requires=["ch009.sawCore"],
                    sets=["ch009.inspectorLeft"],
                    erosion="ch09.inspectorPass",
                ),
                hs(
                    "hotspot.ch009.voice",
                    "終端合成聲",
                    "控制室角落的終端亮起微弱綠光。「……偵測未知個體……」「……權限核對中……」「……身分驗證失敗。」綠光隨即熄滅。",
                    journal_title="身分驗證失敗",
                    journal_body="終端說偵測到未知個體，權限核對後身分驗證失敗。那個「未知個體」是什麼，仍不知道。",
                    requires=["ch009.inspectorLeft"],
                    sets=["ch009.heardVoice"],
                ),
                hs(
                    "hotspot.ch009.label",
                    "按鍵旁的刻字",
                    "她湊近按鍵旁的刻字，過了片刻才輕聲念出：「巡檢……完成。」「剛才那個……是巡檢員喵。」",
                    journal_title="巡檢完成",
                    journal_body="按鍵旁寫著「巡檢完成」。她判斷剛才那個是巡檢員。它為什麼不攻擊，仍不知道。",
                    requires=["ch009.heardVoice"],
                    sets=["ch009.readLabel"],
                    reveals=["fact.character.inspectorDuty"],
                ),
            ],
            [
                act(
                    "action.ch009.finish",
                    "再等一會兒",
                    "「門是向外推的。」她看向門縫，想起那道身影離開時的動作。「所以剛才……我們拉反了喵……？」門外已經聽不見腳步聲。仍決定再等一會兒。",
                    requires=["ch009.readLabel"],
                    sets=["ch009.completed"],
                    completes=True,
                )
            ],
            records=["record.ch009.inspectComplete"],
        ),
    ],
}

CH010 = {
    "id": "v1.script.ch010",
    "chapterId": "v1.ch010",
    "startSceneId": "scene.ch010.controlAfter",
    "locations": [
        {"id": "place.ch010.controlRoom", "arcId": "v1.arc.02", "displayName": "塔頂控制室", "modernAffiliation": None},
        {"id": "place.ch010.stairs", "arcId": "v1.arc.02", "displayName": "觀測塔中層", "modernAffiliation": None},
        {"id": "place.ch010.standby", "arcId": "v1.arc.02", "displayName": "巡檢待命室", "modernAffiliation": None},
    ],
    "items": [MOON],
    "records": [
        {
            "id": "record.ch010.inspectorDuty",
            "placeId": "place.ch010.standby",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "確認、校正、按下、等待。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["職責殘響後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch010.controlAfter",
            "失效的按鍵",
            "place.ch010.controlRoom",
            [
                "聚光裝置仍在低聲運轉。控制臺中央，那枚磨損的按鍵沒有亮起。",
                "她問它每次都會按這個。回答：「應該是。」「可是……它等不到回應喵。」",
            ],
            [
                hs(
                    "hotspot.ch010.button",
                    "磨損的按鍵",
                    "巡檢員進入控制室後，從未偏離原本的路徑。只有經過身旁、右手亮起的那一刻，它才停下腳步。銀白食指深處仍殘留著一絲灼熱。",
                    journal_title="等不到回應",
                    journal_body="那枚按鍵仍沒有亮起。它每次都會按，卻等不到回應。",
                    sets=["ch010.lookedButton"],
                ),
            ],
            [
                act(
                    "action.ch010.pushDoor",
                    "向外推開石門",
                    "以左掌抵住門面，向外推去。門外的環形廊道空無一人。那種沉重而規律的腳步聲已經消失。",
                    requires=["ch010.lookedButton"],
                    sets=["ch010.openedDoor"],
                    next_scene="scene.ch010.stairs",
                )
            ],
        ),
        scene(
            "scene.ch010.stairs",
            "向下的引導",
            "place.ch010.stairs",
            [
                "控制室外沒有其他開啟的門。環廊繞過半圈後，也只剩那一道向下的通路。",
            ],
            [
                hs(
                    "hotspot.ch010.terminalAgain",
                    "再次亮起的終端",
                    "原本已經熄滅的終端忽然亮起微弱綠光。斷裂的音節一個也無法辨認。她停在原地，耳朵慢慢立起。「它剛才……好像又提到了身分。」「不是確認成功……是失敗。」「像是……不是本站人員。」「還有……下層、補錄、權限……」「順序我不確定喵。」「所以大概是下面有個地方，可以補錄某種權限喵。」",
                    journal_title="破碎的終端語音",
                    journal_body="終端再次響起。她只能拼出身分失敗、下層、補錄、權限等殘詞。順序不確定。",
                    sets=["ch010.heardBrokenVoice"],
                ),
                hs(
                    "hotspot.ch010.runes",
                    "牆上的符文",
                    "控制室牆面上的細小符文一枚接著一枚亮起。她說：「路徑……引導……」「後面看不清了喵。」光線越過石門，最後停在通往下層的階梯邊緣。",
                    journal_title="路徑引導",
                    journal_body="牆上符文亮起，像在引導向下。後半看不清。",
                    requires=["ch010.heardBrokenVoice"],
                    sets=["ch010.sawRunes"],
                ),
                hs(
                    "hotspot.ch010.doors",
                    "中層的石門",
                    "有些石門刻著雙月牙徽記，有些浮雕像是不同階段的月相。她指著一扇封閉石門：「這扇門上的刻紋，和上面的不一樣喵。」問能否讀。她說：「不能喵……！」引導光還在向下。",
                    journal_title="讀不出的門",
                    journal_body="中層石門上的刻紋與上層不同。她讀不出。引導光繼續向下。",
                    requires=["ch010.sawRunes"],
                    sets=["ch010.sawDoors"],
                ),
                hs(
                    "hotspot.ch010.relief",
                    "弧形浮雕",
                    "引導光停在一面弧形牆壁前。牆上刻著兩道相互環繞的月牙。浮雕底部的石面比周圍更光滑，灰塵也更薄。以左手按住浮雕一側。深處傳來卡扣鬆動聲，整面弧形石壁向內滑開。",
                    journal_title="隱藏的門",
                    journal_body="中層浮雕後方有一道暗門。門後是一間弧形房間。",
                    requires=["ch010.sawDoors"],
                    sets=["ch010.openedRelief"],
                ),
            ],
            [
                act(
                    "action.ch010.enterStandby",
                    "走進暗門",
                    "銀白冷光從門縫滲出。房間比塔頂控制室寬一些。一排半嵌入牆內的座艙整齊排列。",
                    requires=["ch010.openedRelief"],
                    sets=["ch010.enteredStandby"],
                    next_scene="scene.ch010.standby",
                )
            ],
        ),
        scene(
            "scene.ch010.standby",
            "待命室",
            "place.ch010.standby",
            [
                "那些座艙像椅子，又像被立起來的石棺。大部分是空的。少數座艙裡殘留著早已停止活動的軀殼。",
                "最靠近弧形牆中央的一個座艙裡，正坐著剛才那個巡檢員。它低垂著頭。胸口那團赤紅物質極其緩慢地搏動。",
            ],
            [
                hs(
                    "hotspot.ch010.husks",
                    "停止的軀殼",
                    "有一具殘骸的胸口位置空空蕩蕩。另一具只剩下半截金屬手臂，手指仍保持著握住工具的姿勢。她的聲音一下子低了許多：「這裡……好多空位置喵。」",
                    journal_title="空座艙",
                    journal_body="待命室裡多數座艙是空的。有的軀殼已經停止，仍維持工作姿勢。",
                    sets=["ch010.sawHusks"],
                ),
                hs(
                    "hotspot.ch010.labels",
                    "牆上的標識",
                    "她皺起眉頭。「巡……」「巡檢……？」「待命。」「維護輪次……？後面有個詞我看不懂啊喵。」「所以。它完成巡檢後，就會回到這裡喵。等下一次……？」回答：「應該是。」",
                    journal_title="巡檢待命",
                    journal_body="牆上標識能讀出巡檢、待命。維護輪次後面有一個詞她看不懂。",
                    requires=["ch010.sawHusks"],
                    sets=["ch010.readLabels"],
                    reveals=["fact.character.standbyRoom"],
                ),
                hs(
                    "hotspot.ch010.sync",
                    "靠近待命艙",
                    "沒有碰巡檢員，只是靠近。右手食指忽然灼熱。銀白食指上的赤紅紋路以極慢的頻率明滅。待命艙旁的晶體隨之閃了一下。又過了片刻，巡檢員胸口那團赤紅物質也搏動了一次。她說：「它們跟著你的手在亮。」「快點離它遠點。」",
                    journal_title="三處同步",
                    journal_body="靠近後，右手、待命艙晶體與胸口赤紅物質依序明滅。原因仍不清楚。",
                    requires=["ch010.readLabels"],
                    sets=["ch010.synced"],
                    erosion="ch10.standbySync",
                    reveals=["fact.character.mechSync"],
                ),
                hs(
                    "hotspot.ch010.dutyLoop",
                    "被塞入的流程",
                    "向後退去。耳邊的聲音忽然全部消失。眼前沒有出現新的景象。幾個動作卻接連浮入意識：打開檢修板、調整內部構件、校正鏡面、回到控制臺、按下那枚磨損的按鍵。確認、校正、按下、等待。歸位。右腳不知何時轉向通往塔頂的石門。立即收緊左手，鞋底重新壓回原處。右手沒有真正抬起。",
                    journal_title="被塞入的流程",
                    journal_body="意識裡接連浮現巡檢動作。身體幾乎要轉向塔頂。勉強停住。那些動作沒有畫面，順序卻清楚。",
                    requires=["ch010.synced"],
                    sets=["ch010.feltLoop"],
                ),
                hs(
                    "hotspot.ch010.wake",
                    "巡檢員抬頭",
                    "原本低垂頭顱的巡檢員忽然抬起頭。義眼深處亮起一點暗紅。「它醒了喵……！」幾個破碎音節從它喉嚨深處擠出。她說它好像在說權限，又改口說不像異常，比較像中斷。它握住維修工具，尖端停在銀白食指的關節接縫上。那不是揮向敵人的姿勢。更像要將一件出現偏差的構件拆開、校正，再重新裝回原位。",
                    journal_title="它不知道該把人當成什麼",
                    journal_body="巡檢員抬頭。她聽成權限、中斷，仍不確定。工具尖端對準右手食指接縫，像要校正構件。",
                    requires=["ch010.feltLoop"],
                    sets=["ch010.inspectorRose"],
                    reveals=["fact.character.mechSync"],
                ),
            ],
            [
                act(
                    "action.ch010.finish",
                    "叫她先走",
                    "「走。」她向門外退去，回頭時發現人仍站在原處。確認、校正、按下，等待。那些動作再次浮起。鞋尖緩慢轉向通往塔頂的石門。巡檢員也在同一刻離開待命艙。她猛地衝回來，抓住左臂。「希拉達——！」",
                    requires=["ch010.inspectorRose"],
                    sets=["ch010.completed"],
                    completes=True,
                )
            ],
            records=["record.ch010.inspectorDuty"],
        ),
    ],
}


def main() -> None:
    write("ch006.json", CH006)
    write("ch007.json", CH007)
    write("ch008.json", CH008)
    write("ch009.json", CH009)
    write("ch010.json", CH010)


if __name__ == "__main__":
    main()
