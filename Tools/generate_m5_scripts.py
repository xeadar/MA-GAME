#!/usr/bin/env python3
"""產生 Ch.16～Ch.20 可玩劇本。文案依底稿，不補完缺失，不寫入作者層。"""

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
BADGE = {"id": "item.badge30101", "playerVisibleName": "編號30101徽章", "trueCategory": None, "authorOnly": False}
RATION = {"id": "item.rationBox", "playerVisibleName": "黑色包裝乾糧", "trueCategory": None, "authorOnly": False}
POTTERY = {"id": "item.potteryShards", "playerVisibleName": "五枚陶片", "trueCategory": None, "authorOnly": False}
PACK = {"id": "item.travelPack", "playerVisibleName": "灰褐色背包", "trueCategory": None, "authorOnly": False}
CLOTH = {"id": "item.grayCloth", "playerVisibleName": "灰布", "trueCategory": None, "authorOnly": False}

CH016 = {
    "id": "v1.script.ch016",
    "chapterId": "v1.ch016",
    "startSceneId": "scene.ch016.collapsedGate",
    "locations": [
        {"id": "place.ch016.collapsedGate", "arcId": "v1.arc.03", "displayName": "坍塌巨門門洞", "modernAffiliation": None},
        {"id": "place.ch016.outerDefense", "arcId": "v1.arc.03", "displayName": "外層防區狹長空地", "modernAffiliation": None},
        {"id": "place.ch016.barracks", "arcId": "v1.arc.03", "displayName": "半塌軍營建築", "modernAffiliation": None},
    ],
    "items": [MOON, EGG, BADGE],
    "records": [
        {
            "id": "record.ch016.templeRecall",
            "placeId": "place.ch016.outerDefense",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "懸浮神庭。淡金色輪廓。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["觀測塔裡那一次的後半看不清"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch016.collapsedGate",
            "坍塌巨門門洞",
            "place.ch016.collapsedGate",
            [
                "巨門沒有真正打開。它只是塌了。數根斷裂石梁彼此交疊，壓在傾斜的門框之間。",
                "原本足以容納巨獸並行的入口，如今只剩一道從碎石與鏽蝕構件下方清出的狹長縫隙。",
            ],
            [
                hs(
                    "hotspot.ch016.enterGap",
                    "踏入門洞",
                    "先走了進去。鞋底踩住一塊鬆動碎石，碎石向前滾出幾圈，很快消失在陰影深處。沒有回聲。門洞的斷面仍向陰影深處延伸，天光照不到盡頭。",
                    journal_title="門洞沒有回聲",
                    journal_body="穿過坍塌巨門下清出的狹縫。碎石滾進陰影，沒有回聲。",
                    sets=["ch016.enteredGap"],
                ),
                hs(
                    "hotspot.ch016.stoneSlots",
                    "錯開的石塊與凹槽",
                    "兩側並非單純的石壁，而是一層又一層彼此錯開的巨大石塊。石塊之間留有規整凹槽，有些仍嵌著斷裂金屬軸，有些只剩下被硬生生拔空的黑洞。幾道凹槽彼此對齊，位置正對另一側殘留的金屬軸。右手始終沒有碰觸牆面。",
                    journal_title="門洞兩側的凹槽",
                    journal_body="門洞兩側是錯開的巨石與規整凹槽。有的還嵌著斷裂金屬軸。",
                    requires=["ch016.enteredGap"],
                    sets=["ch016.sawSlots"],
                ),
                hs(
                    "hotspot.ch016.eggStuck",
                    "蛋形物卡住通道",
                    "她側著身子站在一根斜落的金屬架前。她自己原本能夠穿過，可懷裡那顆灰白色蛋形物橫在胸前，無論向左還是向右，都會先撞上突出的斷口。沒有接過那顆蛋形物。只是用左肩抵住斜落的金屬架，手掌扣住上方一處還算完整的連接點，緩慢向外撐開。通道多出了一點空隙。「過來。」她抱著蛋形物從身側挪過去。",
                    journal_title="撐開金屬架",
                    journal_body="蛋形物卡住狹縫。以左肩撐開金屬架，讓她抱著蛋形物通過。沒有把蛋形物交出去。",
                    requires=["ch016.sawSlots"],
                    sets=["ch016.passedEgg"],
                ),
                hs(
                    "hotspot.ch016.clearedPath",
                    "被清理過的窄路",
                    "越往裡走，門洞上方的斷梁越密。一些地方明顯被清理過。足以阻斷道路的大塊碎石被移到兩側，尖銳金屬構件也被壓向牆根，只留下中間一條勉強可供人通行的路。路中央只清出足夠一人通過的寬度。",
                    journal_title="門洞裡的窄路",
                    journal_body="門洞深處有被清理過的痕跡。中間只留一人通行的寬度。是誰清的，還不知道。",
                    requires=["ch016.passedEgg"],
                    sets=["ch016.sawClearedPath"],
                ),
            ],
            [
                act(
                    "action.ch016.toDefense",
                    "走出陰影",
                    "走出最後一片陰影時，眼前驟然明亮。門後沒有延伸的街道，一片狹長空地被夾在兩道高牆之間。",
                    requires=["ch016.sawClearedPath"],
                    sets=["ch016.leftTunnel"],
                    next_scene="scene.ch016.outerDefense",
                )
            ],
        ),
        scene(
            "scene.ch016.outerDefense",
            "外層防區",
            "place.ch016.outerDefense",
            [
                "身後的外牆高大殘破，前方那道牆略低一些，卻更加厚重。牆體向左右延伸，直到沒入兩側斷崖與霧色。",
                "中央道路被數座矮厚石墩、幾道下陷深槽與坍塌構件切成數段。每向前一段，便必須改變方向，繞過下一處阻礙。",
            ],
            [
                hs(
                    "hotspot.ch016.wallHoles",
                    "朝向巨門的孔洞",
                    "外牆內側分布著一排排狹長孔洞。孔洞內部漆黑一片，看不清裡面的結構。她問那些洞是做什麼的。看了一會兒：「都朝著門。」她這才發現，不只是身後外牆上的狹孔。就連兩側高牆殘存的開口、矮厚石墩前方的凹口，甚至地面那些平行延伸的深槽，全都朝向剛剛穿過的坍塌巨門。沒有一處面向內牆。",
                    journal_title="開口都朝向巨門",
                    journal_body="外牆孔洞、石墩凹口與地面深槽都朝向坍塌巨門。沒有一處面向內牆。用途仍不清楚。",
                    sets=["ch016.sawHoles"],
                    reveals=["fact.character.defenseHoles"],
                ),
                hs(
                    "hotspot.ch016.drainGroove",
                    "被刮過的排水溝",
                    "她避開一處積水時，腳下忽然傳來細小水聲。一股水流正沿著牆根的窄溝緩慢流走。兩側泥層留下筆直刮痕，不像被雨水自然沖開。她蹲下看了看：「這裡好像有被清過喵……」沒有回答，只將視線移向前方。",
                    journal_title="排水溝被清過",
                    journal_body="牆根窄溝的淤泥被刮到兩側。不像雨水自然沖開。",
                    requires=["ch016.sawHoles"],
                    sets=["ch016.sawDrain"],
                ),
                hs(
                    "hotspot.ch016.woodWedges",
                    "撐牆的木楔",
                    "數步之外，一段向內傾斜的牆體下方插著幾根粗大木楔。木料被雨水浸成深褐色，表面雖有裂紋，卻遠沒有周圍那些古老構件腐朽。她伸手碰了碰其中一根木楔。牆體上方立即落下幾縷濕灰。左手扣住她的手腕，將她向後拉開。「別碰。」「為什麼喵……？」指向那幾根木楔。「它們撐著牆。」",
                    journal_title="木楔撐著牆",
                    journal_body="傾斜牆下有尚未腐朽的木楔。她伸手去碰，被拉開。木楔撐著牆。",
                    requires=["ch016.sawDrain"],
                    sets=["ch016.sawWedges"],
                ),
                hs(
                    "hotspot.ch016.someoneCame",
                    "是否有人來過",
                    "她回頭看向排水溝，又看了看那些尚未朽壞的木楔。「這裡是不是有人來過喵……？」「不知道。」回答得很快。她也沒有像平常那樣立刻反駁。水仍沿著露出的溝底向前流。木楔上的裂口也沒有覆上周圍那種厚重黑垢。",
                    journal_title="有人來過？",
                    journal_body="排水溝與木楔都不像久無人至。是誰來過，不知道。",
                    requires=["ch016.sawWedges"],
                    sets=["ch016.askedVisitors"],
                ),
                hs(
                    "hotspot.ch016.templeLight",
                    "內牆缺口外的神庭",
                    "走過一座倒塌石構架時，一層淡金色光芒忽然落在前方地面。那光不像火焰或晶燈。內牆在前方塌開了一道巨大缺口。遠方高空之上，懸著一座神庭。它不依附山巔，也未落在地面。層層圓形庭臺自中央向外依次展開。整座神庭流動著淡金色的光澤。她懷裡那顆灰白色蛋形物依舊安靜，沒有因那片淡金光澤產生任何反應。",
                    journal_title="再次看見神庭",
                    journal_body="內牆缺口外看見懸浮神庭。淡金色光澤從庭臺內部滲出。蛋形物沒有反應。",
                    requires=["ch016.askedVisitors"],
                    sets=["ch016.sawTemple"],
                    reveals=["fact.character.sawTempleAgain"],
                ),
                hs(
                    "hotspot.ch016.memoryRecall",
                    "觀測塔裡見過",
                    "先前那些畫面從意識深處重新浮現。沒有完整的聲音。世界也沒有再次翻轉。只有幾個清晰片段。群星遍布。同樣懸浮在雲端之上的神庭。以及沒有月亮的天空。「我見過它。」「你來過這裡……？！」「沒有。」低頭看了一眼自己的右手。銀白色食指與中指安靜垂在身側。「在觀測塔。」停了一下。「那個黑色把手。」「滿天星星，卻沒有月亮的那一次……？！」「嗯。」「但它也在。」她說看見的不是幻覺。回答：「至少它不是。」她試著把這種看見稱作記憶回溯，又說不一定對。只應了一聲：「回溯。」",
                    journal_title="神庭與觀測塔重疊",
                    journal_body="神庭與觀測塔裡無月的那一次重疊。她暫稱記憶回溯，並說不一定對。",
                    requires=["ch016.sawTemple"],
                    sets=["ch016.recalledTower"],
                    reveals=["fact.character.memoryRecallName"],
                ),
                hs(
                    "hotspot.ch016.moonHidden",
                    "此刻看不見月亮",
                    "天光已經大亮。厚重雲層被洗成灰白色。即使那輪巨大的月亮仍停留在某個方向，此刻也不可能被肉眼辨認。她仰頭找了一會兒：「偏偏現在也看不見月亮……這樣根本沒辦法確認喵。」沒有回答。",
                    journal_title="白日看不見月亮",
                    journal_body="天光大亮，此刻看不見月亮。無法核對它是否仍停在原處。",
                    requires=["ch016.recalledTower"],
                    sets=["ch016.moonHidden"],
                ),
                hs(
                    "hotspot.ch016.innerWallDamage",
                    "內牆近期損傷",
                    "走近後，內牆上的損傷比遠看時更加嚴重。一處巨大凹陷從牆根向上延伸，裂口裡填著尺寸不一的深色石磚。伸出左手，抹去一根金屬樁表面的薄灰。灰層下方露出幾道更明亮的擦痕。「近期還有新的損傷。」一根粗大金屬樁甚至不是沿著牆面彎折。它像被某種力量整根壓入牆體深處。",
                    journal_title="內牆有新傷",
                    journal_body="內牆多層修補之外，還有近期擦痕。金屬樁被整根壓入牆體。",
                    requires=["ch016.moonHidden"],
                    sets=["ch016.sawInnerDamage"],
                    reveals=["fact.character.innerWallDamage"],
                ),
                hs(
                    "hotspot.ch016.fallenStele",
                    "傾倒石碑上的徽記",
                    "兩人在一座傾倒石碑旁停下。石碑上沒有能夠閱讀的文字，只有一枚被反覆破壞過的徽記。最底層的刻痕幾乎已經磨平，只剩下幾道交錯弧線。她蹲在石碑旁看了很久：「最下面的圖案被磨掉了，後來又刻過別的……」「這裡是不是換過很多個主人喵……？」「有可能。」「這些牆也是一層一層補上去的喵……？」看著深淺不一的修補層。「也許。」",
                    journal_title="被反覆改過的徽記",
                    journal_body="傾倒石碑上沒有可讀文字。徽記被磨過又重刻。是否換過主人，只能說有可能。",
                    requires=["ch016.sawInnerDamage"],
                    sets=["ch016.sawStele"],
                ),
            ],
            [
                act(
                    "action.ch016.toBarracks",
                    "穿過殘破建築",
                    "中央道路被一整片坍塌牆體徹底堵死。唯一能繼續前進的路，便是穿過牆邊一座殘破建築。先走進去。",
                    requires=["ch016.sawStele"],
                    sets=["ch016.enteredBarracks"],
                    next_scene="scene.ch016.barracks",
                )
            ],
            records=["record.ch016.templeRecall"],
        ),
        scene(
            "scene.ch016.barracks",
            "半塌軍營建築",
            "place.ch016.barracks",
            [
                "裡面比想像中寬闊。光線從坍塌屋頂落下，照亮兩側整齊排列的長方石板。",
                "沒有桌椅。沒有衣櫃。也沒有村落房屋裡常見的生活物件。",
            ],
            [
                hs(
                    "hotspot.ch016.stoneBeds",
                    "成排石板",
                    "每塊石板都由低矮基座托起，尺寸幾乎完全相同。她伸手比了比長度：「這些好像是床喵……？！」又沿著一排石板望到屋子另一端：「這裡以前住過很多人喵……」「嗯。」",
                    journal_title="成排石板像床",
                    journal_body="建築裡有成排尺寸相同的石板。她猜想是床。以前是否住過很多人，只能應一聲。",
                    sets=["ch016.sawBeds"],
                ),
                hs(
                    "hotspot.ch016.wallSlots",
                    "牆上的橫槽",
                    "成排橫槽內側磨損得比周圍石面更深，部分槽底仍卡著鏽蝕金屬片。她問這些又是放什麼的。回答：「不知道。」",
                    journal_title="牆上橫槽",
                    journal_body="牆面有成排橫槽，槽底還卡著鏽蝕金屬片。放什麼的，不知道。",
                    requires=["ch016.sawBeds"],
                    sets=["ch016.sawWallSlots"],
                ),
                hs(
                    "hotspot.ch016.maybeBarracks",
                    "也許是軍營",
                    "她看了看成排石床，又望向牆上的橫槽：「這裡……不會是軍營喵？」「可能。」從半塌門口望出去，兩側牆孔、矮厚石墩與地面深槽，仍一路朝向最遠處的坍塌巨門。",
                    journal_title="可能是軍營",
                    journal_body="成排石床與朝向巨門的開口，讓她猜想這裡是軍營。只能說可能。",
                    requires=["ch016.sawWallSlots"],
                    sets=["ch016.guessedBarracks"],
                    reveals=["fact.character.possibleBarracks"],
                ),
                hs(
                    "hotspot.ch016.distantFigure",
                    "牆垛上的身影",
                    "另一道牆線從斷口之間露出一角。那裡的石面遠比外層完整，牆頂還亮著一點冷白色光芒。一道細小身影從光下走過，在牆垛旁停了片刻。她的耳朵瞬間豎起：「那裡有人喵……？！」距離太遠，看不清那道身影的模樣。它仍面朝來時的高牆與巨門。",
                    journal_title="高牆上有人",
                    journal_body="更深處高牆上有一道身影停在牆垛旁。距離太遠，看不清模樣。",
                    requires=["ch016.guessedBarracks"],
                    sets=["ch016.sawFigure"],
                    reveals=["fact.character.wallFigure"],
                ),
            ],
            [
                act(
                    "action.ch016.finish",
                    "望向高牆",
                    "那道身影沒有離開，只在牆垛旁停著。冷白光落在肩側。風聲在兩道高牆之間低低迴盪。",
                    requires=["ch016.sawFigure"],
                    sets=["ch016.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH017 = {
    "id": "v1.script.ch017",
    "chapterId": "v1.ch017",
    "startSceneId": "scene.ch017.followFigure",
    "locations": [
        {"id": "place.ch017.wallFoot", "arcId": "v1.arc.03", "displayName": "黑色牆體牆根", "modernAffiliation": None},
        {"id": "place.ch017.observeRoom", "arcId": "v1.arc.03", "displayName": "北側外防觀測石室", "modernAffiliation": None},
    ],
    "items": [MOON, EGG, BADGE, POTTERY],
    "records": [
        {
            "id": "record.ch017.pottery",
            "placeId": "place.ch017.observeRoom",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "北側外防。觀測室封存。換防交接。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["陶片其餘字句未能一次錄全"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch017.followFigure",
            "追向黑色牆體",
            "place.ch017.wallFoot",
            [
                "那道人影動了。牆垛上的冷白光從對方身後掠過，將輪廓拉得細長。",
                "那條高牆上的道路與所在的位置並不相連。牆體筆直落下，中間沒有階梯。",
            ],
            [
                hs(
                    "hotspot.ch017.figureLeaves",
                    "人影轉身離開",
                    "那道人影又朝坍塌巨門與兩道高牆之間看了一會兒，隨後轉身，沿著高處牆線向另一側走去。她喊那個人要走了。看向高牆延伸的方向：「跟上。」",
                    journal_title="跟上高牆人影",
                    journal_body="牆垛上的人影轉身離開。決定跟上。",
                    sets=["ch017.followed"],
                ),
                hs(
                    "hotspot.ch017.noStairs",
                    "牆根沒有階梯",
                    "穿過建築後門。那條高牆上的道路與所在位置並不相連。只看了一眼，便沿著牆根向人影消失的方向追去。她不斷仰頭搜尋牆頂：「看不見了喵……！」",
                    journal_title="追到牆根",
                    journal_body="高牆沒有通往地面的階梯。人影從牆頂消失。",
                    requires=["ch017.followed"],
                    sets=["ch017.lostSight"],
                ),
                hs(
                    "hotspot.ch017.blackWall",
                    "黑色牆體",
                    "前方牆根向內折轉，一道顏色更深的黑色牆體逐漸從外牆後方顯露出來。灰牆到了它面前便齊齊收口，不同年代的修補縫也全部停在黑色邊界之外。",
                    journal_title="修補停在黑牆外",
                    journal_body="黑色牆體與外層灰牆不同。修補縫停在黑色邊界之外。",
                    requires=["ch017.lostSight"],
                    sets=["ch017.sawBlackWall"],
                    reveals=["fact.character.blackWall"],
                ),
            ],
            [
                act(
                    "action.ch017.enterRoom",
                    "進入低矮石室",
                    "接近轉角時，前方出現一座依附於黑色牆體修築的低矮建築。建築只剩下半邊屋頂。先一步走了進去。",
                    requires=["ch017.sawBlackWall"],
                    sets=["ch017.enteredRoom"],
                    next_scene="scene.ch017.observeRoom",
                )
            ],
        ),
        scene(
            "scene.ch017.observeRoom",
            "觀測石室",
            "place.ch017.observeRoom",
            [
                "石室裡沒有窗戶。透過半塌屋頂灑落下來的光線，很快便在黑色牆面上發現一道不足手掌寬的橫向狹縫。",
                "狹縫很長，足有兩臂之長。下方排列著三座不同高度的石臺。",
            ],
            [
                hs(
                    "hotspot.ch017.slitWatch",
                    "狹縫後的長廊",
                    "她踏上石臺將臉靠近狹縫。牆後是一條保存得近乎完整的高位長廊。之前出現在牆垛上的人影，此刻正沿著長廊走來。對方手中拿著一柄長直器具，長度接近他本身的高度。人影在朝向巨門的那面牆前停了下來，將手中長柄器具貼近地面的凹槽，牆內隨即傳來數聲遲緩的金屬響動。就在人影收回器具轉身的那一刻，頭部忽然朝這邊偏了一點。狹縫太窄，看不清面孔。左手將她從石臺上拉下來。兩人退到狹縫看不見的位置。牆後沒有傳來加快的腳步。短暫停頓過後，那道人影重新邁步，最後消失在折角後方。",
                    journal_title="狹縫後的值守者",
                    journal_body="透過狹縫看見長廊上的人影。對方或許察覺了這邊，卻沒有過來。面孔看不清。",
                    sets=["ch017.watchedSlit"],
                    reveals=["fact.character.corridorFigure"],
                ),
                hs(
                    "hotspot.ch017.emptyRoom",
                    "被搬空的石室",
                    "她這才注意到，石室另外三面灰牆上，只剩一排排孔洞、斷在石內的鏽釘，以及被撬缺的牆角。「這房子似乎全被搬空了喵……」沒有說話。",
                    journal_title="石室被搬空",
                    journal_body="石室三面灰牆只剩孔洞與鏽釘。東西似乎都被搬走了。",
                    requires=["ch017.watchedSlit"],
                    sets=["ch017.sawEmpty"],
                ),
                hs(
                    "hotspot.ch017.bootPrints",
                    "未乾的靴印",
                    "門口泥層上有一枚靴印。第一枚之後，很快又能看見更多大小不同的鞋印，途中還混著被拖動東西留下的痕跡。她把腳放到最近一枚靴印旁邊比了一下：「比我的大好多喵……」牆根排水溝挖出的濕泥整齊堆在道路外側。幾根顏色較淺的木楔撐在矮牆內側。",
                    journal_title="新近靴印與木楔",
                    journal_body="門口有尚未乾透的靴印與拖痕。附近還有新木楔。是誰留下的，還不能確定。",
                    requires=["ch017.sawEmpty"],
                    sets=["ch017.sawPrints"],
                ),
                hs(
                    "hotspot.ch017.unreadablePlaque",
                    "看不懂的薄牌",
                    "附近低牆上固定著一塊長方形薄牌。薄牌表面刻著兩行文字。那些字排列整齊，筆畫比先前石碑上的刻文更加緊密。她從第一行看到第二行，始終沒有發出聲音。「我看不懂喵……」「你呢……？」看過牌面，又看了看附近尚未乾透的木楔。「不認識。但不算舊。」",
                    journal_title="薄牌文字不認識",
                    journal_body="低牆上的薄牌兩人都看不懂。字跡不算舊。牌上寫什麼，此刻不知道。",
                    requires=["ch017.sawPrints"],
                    sets=["ch017.sawPlaque"],
                    reveals=["fact.character.unreadablePlaque"],
                ),
                hs(
                    "hotspot.ch017.closedDoor",
                    "打不開的黑牆門",
                    "狹縫右側確實存在一道門的輪廓。用左手沿門體輪廓摸過。沒有鎖孔。沒有把手。也沒有足以插入指尖的縫隙。門面與牆體像是一塊完整的黑石。石室角落有一個向下挖開的坑洞。挖到半人深處，黑色牆體仍舊向下延伸，沒有露出邊緣。她問裡面的人到底是怎麼進去的。回答：「不知道。」",
                    journal_title="黑牆沒有入口",
                    journal_body="黑牆上有門的輪廓，卻沒有鎖孔與把手。向下挖也沒有露出邊緣。如何進入，不知道。",
                    requires=["ch017.sawPlaque"],
                    sets=["ch017.checkedDoor"],
                    reveals=["fact.character.blackWallSealed"],
                ),
                hs(
                    "hotspot.ch017.hiddenNiche",
                    "雨水沖開的暗格",
                    "一滴水從坑洞旁邊的側牆裂縫滲了出來。她撥開裂縫外的濕灰。後面不是普通石磚。深褐色表面帶著細微光澤。上方一大塊灰泥石層忽然向外鬆動。左手托住那塊已經傾斜的灰泥石層。「避開一點。」隨後鬆開並迅速後退。灰泥石層整塊脫落。一道狹長的凹口顯露出來。暗格內整齊疊放著五枚陶質的薄片。",
                    journal_title="牆裡的五枚陶片",
                    journal_body="雨水沖開灰泥後，露出暗格。裡面疊著五枚陶片。",
                    requires=["ch017.checkedDoor"],
                    sets=["ch017.foundPottery"],
                    grants=["item.potteryShards"],
                    reveals=["fact.character.potteryFound"],
                ),
                hs(
                    "hotspot.ch017.readPottery",
                    "讀陶片上的祀月文字",
                    "她將第一枚薄片移到有光的位置。數行細小文字密集排列在表面。她只看了一會兒，便開口念了出來。旁邊幾乎同時應了一聲。她抬頭：「你也讀得懂喵……？」「嗯。」「你不是什麼都不記得嗎……？」沉默了一會兒。「我認得這些字。想不起在哪裡見過。」她說至少不是什麼都沒留下。看向她：「妳也是。」陶片寫著北側外防觀測室封存記錄，以及候下次換防交接。第二枚寫著外層城牆、軍營與排水道均依前代廢址重建，內側黑牆不在修築名冊。第三枚警示開門禁止，並寫停止破拆、只保留外側觀察。第四枚先寫排水道已清、外牆已補、黑牆無異，其後換防一再延遲，最後是傳訊未至、外道無人。第五枚寫後任未至，並留下：若無人接替，勿使記錄留在雨中。",
                    journal_title="兩人都能讀陶片",
                    journal_body="五枚陶片上的祀月文字兩人都能讀。認得這些字，卻想不起在哪裡見過。後任未至。",
                    requires=["ch017.foundPottery"],
                    sets=["ch017.readPottery"],
                    erosion="ch17.potteryTouch",
                    reveals=["fact.character.readOldScript", "fact.character.noSuccessor"],
                ),
                hs(
                    "hotspot.ch017.twoCalendars",
                    "兩種紀年",
                    "「露露。」「嗯……？」頓了頓。「石碑上多少年？」「曙光曆的終止年份……」她脫口而出。話音剛落，又補了一句：「這裡是另一種曆法的年份。」緩緩把手中的陶片放到其餘四枚上。「兩種紀年。」「所以……這中間過了多久喵……？」「不知道。」她回頭看向石室外那塊薄牌。「封在牆裡的字，我們都能看懂。可是……外面牌子上的字，一個也不認識喵……」",
                    journal_title="兩種紀年對不上",
                    journal_body="石碑與陶片用了不同紀年。中間過了多久，不知道。牆裡的字能讀，外面薄牌的字不認識。",
                    requires=["ch017.readPottery"],
                    sets=["ch017.twoCalendars"],
                    reveals=["fact.character.twoCalendars"],
                ),
                hs(
                    "hotspot.ch017.recordPottery",
                    "月之石記下陶片",
                    "她將五枚陶片依次移到月之石前。每換一枚，晶石內部便浮起一層極細銀紋，片刻後又重新沉下。牆裡已經漏水。伸出左手：「給我。」她將陶片交過來。掀開破爛的披風，露出外套內側的暗袋。編號30101的徽章仍躺在裡面。將五枚陶片固定在另一側。",
                    journal_title="陶片收入暗袋",
                    journal_body="月之石以極細銀紋記下陶片。五枚陶片固定在暗袋另一側。徽章仍在。",
                    requires=["ch017.twoCalendars"],
                    sets=["ch017.storedPottery"],
                    reveals=["fact.character.moonStoneSilverPottery"],
                ),
                hs(
                    "hotspot.ch017.strangersCome",
                    "石室外有人靠近",
                    "石室外面傳來一聲金屬碰撞。隨後有腳步聲逐漸靠近，模糊交談聲也緊接著出現。不只一個人。向側前方移了半步，擋在她與石室入口之間。石室入口外的天光，忽然被一道身影遮去了一角。一道陌生男人的聲音隔著半塌牆體傳來。那句話的腔調與熟悉的語言並不完全相同，幾個音節甚至聽不真切。可問句的意思，仍能辨認。「裡面有人嗎……？」",
                    journal_title="外面有人問話",
                    journal_body="石室外來了不止一人。對方問裡面有沒有人。腔調陌生，意思仍能辨認。",
                    requires=["ch017.storedPottery"],
                    sets=["ch017.heardStrangers"],
                ),
            ],
            [
                act(
                    "action.ch017.finish",
                    "應了一聲",
                    "「有。」回答穿過半塌門口。外面安靜了片刻。",
                    requires=["ch017.heardStrangers"],
                    sets=["ch017.completed"],
                    completes=True,
                )
            ],
            records=["record.ch017.pottery"],
        ),
    ],
}

CH018 = {
    "id": "v1.script.ch018",
    "chapterId": "v1.ch018",
    "startSceneId": "scene.ch018.meetScavengers",
    "locations": [
        {"id": "place.ch018.observeRoom", "arcId": "v1.arc.03", "displayName": "北側外防觀測石室", "modernAffiliation": None},
        {"id": "place.ch018.plaque", "arcId": "v1.arc.03", "displayName": "石室外薄牌", "modernAffiliation": None},
    ],
    "items": [MOON, EGG, BADGE, POTTERY],
    "records": [
        {
            "id": "record.ch018.plaque",
            "placeId": "place.ch018.plaque",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "薄牌兩行。筆畫陌生。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["只記錄字形，未能讀出含義"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch018.meetScavengers",
            "石室相遇",
            "place.ch018.observeRoom",
            [
                "門口的天光仍被男人的身影遮住一角。他沒有立即走進來，只將手中長柄往旁邊移開。",
                "仍站在她前方。",
            ],
            [
                hs(
                    "hotspot.ch018.lockSpeaks",
                    "門外的拾荒者",
                    "「別動手……我們只是來拾荒的。」他的腔調很重，幾個音節聽來陌生，意思卻仍能辨清。男人的視線在空著的雙手上停了一會兒，才跨過門口散落的碎石。他鬢角夾著灰白。那根長柄末端彎起一道厚重的鐵鉤。門外隨即出現一名與他年紀相近的女人。她背著一個鼓脹的布袋。",
                    journal_title="拾荒的兩人",
                    journal_body="門外進來一對拾荒的男女。男人持長柄鐵鉤。他們說自己只是來拾荒。",
                    sets=["ch018.metPair"],
                    reveals=["fact.character.metScavengers"],
                ),
                hs(
                    "hotspot.ch018.askPurpose",
                    "詢問來意",
                    "「你們也是來拾荒的……？」「不是。」「那你們跑到這裡做什麼……？」「找路。」女人仍守在門邊，把每個字咬得很清楚：「你們從哪邊來……？」指向坍塌巨門。「下面。」男人順著所指望去：「北門下面……？」將「北門」兩個音節與眼前輪廓一併記下。「嗯。」「可那裡沒路啊……」「有缺口。」",
                    journal_title="從北門缺口上來",
                    journal_body="告訴對方是來找路，從下面的缺口上來。對方稱那裡為北門。",
                    requires=["ch018.metPair"],
                    sets=["ch018.explainedPath"],
                ),
                hs(
                    "hotspot.ch018.noMemory",
                    "不記得來處",
                    "女人問從哪座城來。回答：「不知道。」「連自己住哪都不知道……？」沉默了一瞬。「不記得。」她從身後探出半張臉：「忘記了……」男人又問知不知道這裡是哪。回答：「裂痕關。」「嗯……還有呢……？」沒有回答。",
                    journal_title="只知道裂痕關",
                    journal_body="不記得來處。只知道這裡是裂痕關。其餘說不出。",
                    requires=["ch018.explainedPath"],
                    sets=["ch018.saidNoMemory"],
                ),
            ],
            [
                act(
                    "action.ch018.toPlaque",
                    "走到薄牌前",
                    "男人走到低牆旁。兩人跟著出去，停在那塊長方形薄牌前。",
                    requires=["ch018.saidNoMemory"],
                    sets=["ch018.approachedPlaque"],
                    next_scene="scene.ch018.plaque",
                )
            ],
        ),
        scene(
            "scene.ch018.plaque",
            "石室外薄牌",
            "place.ch018.plaque",
            [
                "薄牌表面刻著兩行文字。筆畫整齊，仍然陌生。",
                "低牆外的風把牌面吹得發乾。",
            ],
            [
                hs(
                    "hotspot.ch018.plaqueTalk",
                    "薄牌與新世文字",
                    "男人用長柄在薄牌上敲出一聲脆響。「北側外防。過了清理線就不能亂走，牌上全寫著。」女人問是不是一個都不認識。她說：「嗯……不是我們熟悉的文字。」男人說這是新世通用的文字。她把「新世」重複了一遍。走到薄牌前：「上面寫了什麼……？」「關區、清理範圍，還有今年的日期。」「今年是哪一年……？」男人把手指按在薄牌的一角，念出當代年號。在牌面上找到那串數字，前方的字形依舊陌生。沒有伸手去碰。",
                    journal_title="新世曆的薄牌",
                    journal_body="對方說薄牌是新世通用文字，並念出當代年號。兩人仍認不得那些筆畫。",
                    sets=["ch018.heardNewEra"],
                    reveals=["fact.character.newEraYear"],
                ),
                hs(
                    "hotspot.ch018.oldCalendar",
                    "舊曆已經不用",
                    "她盯著對方所指的位置，輕聲提起陶片上的曆法。另外三人全都聽見了。男人把那個年號重新念了一遍。她立刻抬頭：「你聽過……？」「聽舊貨商提過。但……早就不用了。」「早就……不用了……？」「我出生前就沒人用。」她仍望著薄牌。不久之前，陶片上的每一字都能讀懂，卻認不出對方使用的文字。",
                    journal_title="舊曆已經不用",
                    journal_body="提起陶片上的曆法後，對方說那曆早就不用了。牆裡的字能讀，薄牌的字不能讀。",
                    requires=["ch018.heardNewEra"],
                    sets=["ch018.heardOldCalendar"],
                    reveals=["fact.character.oldCalendarUnused"],
                ),
                hs(
                    "hotspot.ch018.recordPlaque",
                    "先記住薄牌",
                    "她屈起手指，碰了碰胸前的月之石。那枚淡藍色晶石安靜地貼在衣襟上，極細的銀紋自石中浮起，像是將薄牌上的文字短暫映了一遍。靠近一步，站到她身旁。「先記住。」她抬頭看了一眼，握著月之石的手指鬆了一點。「嗯。」",
                    journal_title="月之石映下薄牌",
                    journal_body="月之石浮起極細銀紋，把薄牌文字短暫映了一遍。只記錄，沒有讀出含義。",
                    requires=["ch018.heardOldCalendar"],
                    sets=["ch018.recordedPlaque"],
                    reveals=["fact.character.plaqueRecorded"],
                ),
            ],
            [
                act(
                    "action.ch018.toMeal",
                    "回到石室用餐",
                    "兩人把聲音壓得很低。交談停下時，女人解下背後的布袋，轉身走回石室。「先吃東西……」男人嘆了口氣，立刻跟上。",
                    requires=["ch018.recordedPlaque"],
                    sets=["ch018.invitedMeal"],
                    next_scene="scene.ch018.fireMeal",
                )
            ],
            records=["record.ch018.plaque"],
        ),
        scene(
            "scene.ch018.fireMeal",
            "石室火光",
            "place.ch018.observeRoom",
            [
                "那團火光並不明亮，只在灰石之間留下柔和的橙色。",
                "長柄工具仍靠在男人伸手可及的位置，通往屋外的路卻沒有被擋住。",
            ],
            [
                hs(
                    "hotspot.ch018.sitByFire",
                    "在火邊坐下",
                    "女人從布袋裡取出硬餅、乾肉與切碎的根莖。她的耳朵慢慢抬了起來。「有味道……」還沒開口，她已挺直腰背。「本姑娘只是確認一下喵……」「嗯。」「不是想吃……」「嗯。」「……你不要每次都嗯喵……」女人終於笑了一聲。用左手接住遞來的硬餅。「謝謝。」",
                    journal_title="火邊的硬餅",
                    journal_body="對方分了硬餅與熱湯。以左手接過。她說自己只是確認味道。",
                    sets=["ch018.ateBread"],
                ),
                hs(
                    "hotspot.ch018.eggTalk",
                    "蛋形物被問起",
                    "女人看向她身旁的蛋形物：「那是什麼……？」她立刻把蛋形物往自己身邊攬了攬，堅持那是蛋。男人只看了一眼：「石頭吧。」她難以置信地看過兩人。女人用木勺敲了敲鍋沿：「因為確實很像……」她氣鼓鼓地護住蛋形物，不再讓任何人看。旁觀的人仍只看見一顆灰白色蛋形物。",
                    journal_title="蛋形物仍被稱作蛋",
                    journal_body="她堅持那顆灰白之物是蛋。對方說像石頭。物種與來源仍不知道。",
                    requires=["ch018.ateBread"],
                    sets=["ch018.eggTalk"],
                    reveals=["fact.character.eggStillUnnamed"],
                ),
                hs(
                    "hotspot.ch018.names",
                    "互報姓名",
                    "男人問還不知道怎麼稱呼。「希拉達。」她嚥下湯水：「露露納德。叫露露就好喵……」「洛克。」男人用拇指指向自己，隨後又指向還在攪動湯勺的女人。「珍妮。我妻子。」珍妮頭也沒回：「暫時還是。」",
                    journal_title="洛克與珍妮",
                    journal_body="互報姓名。對方是洛克與珍妮。珍妮說自己暫時還是他的妻子。",
                    requires=["ch018.eggTalk"],
                    sets=["ch018.exchangedNames"],
                    reveals=["fact.character.lockeJenny"],
                ),
                hs(
                    "hotspot.ch018.needRoad",
                    "只需要路",
                    "洛克問珍妮是否真準備把人帶走。吃完最後一口硬餅。「我們只需要路。」珍妮問去哪裡。「有人的地方。」「哪裡都行……？」「嗯。」珍妮說先到外面的落腳點，其他事出去再想。「謝謝。」",
                    journal_title="先離開關區",
                    journal_body="只說需要路，去有人的地方。珍妮答應先帶到外面的落腳點。",
                    requires=["ch018.exchangedNames"],
                    sets=["ch018.askedRoad"],
                ),
                hs(
                    "hotspot.ch018.whyCome",
                    "為什麼還來這裡",
                    "她問他們常不常來，害不害怕。洛克把長柄工具背回身上：「怕。」「那為什麼還來喵……？」「因為家裡的鍋不會自己變滿。」",
                    journal_title="拾荒是為了過活",
                    journal_body="洛克說害怕，仍會來。原因是家裡的鍋不會自己變滿。",
                    requires=["ch018.askedRoad"],
                    sets=["ch018.heardLivelihood"],
                ),
                hs(
                    "hotspot.ch018.fingerSeen",
                    "披風滑開",
                    "她抱緊蛋形物從石臺跳下。向左側身避讓，右側正貼著石臺，右手便順勢按住邊緣。披風隨著動作從手腕滑開。珍妮正要開口，聲音卻驟然卡在喉嚨裡。碎石間最後一抹跳動的餘火，正落在那根與血肉之間沒有接縫的銀白色食指上。",
                    journal_title="銀白食指露出",
                    journal_body="起身時披風滑開。銀白色食指露在餘火裡。珍妮看見了。",
                    requires=["ch018.heardLivelihood"],
                    sets=["ch018.fingerSeen"],
                    reveals=["fact.character.fingerExposed"],
                ),
            ],
            [
                act(
                    "action.ch018.finish",
                    "餘火仍在",
                    "餘火在碎石間縮成一點暗紅。右手仍按在石臺邊緣。",
                    requires=["ch018.fingerSeen"],
                    sets=["ch018.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH019 = {
    "id": "v1.script.ch019",
    "chapterId": "v1.ch019",
    "startSceneId": "scene.ch019.handSeen",
    "locations": [
        {"id": "place.ch019.observeRoom", "arcId": "v1.arc.03", "displayName": "北側外防觀測石室", "modernAffiliation": None},
        {"id": "place.ch019.outerGap", "arcId": "v1.arc.03", "displayName": "裂痕關外牆缺口", "modernAffiliation": None},
        {"id": "place.ch019.fork", "arcId": "v1.arc.03", "displayName": "關外岔路", "modernAffiliation": None},
    ],
    "items": [MOON, EGG, BADGE, POTTERY, RATION],
    "records": [
        {
            "id": "record.ch019.leavePass",
            "placeId": "place.ch019.outerGap",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "關外。車轍。神庭仍在。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["牆垛上的人影沒有再出現"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch019.handSeen",
            "機械化的手",
            "place.ch019.observeRoom",
            [
                "餘火在碎石間縮成一點暗紅。右手仍按在石臺邊緣。",
                "珍妮拉起布袋肩帶的動作停住了。",
            ],
            [
                hs(
                    "hotspot.ch019.jennySees",
                    "珍妮看見右手",
                    "洛克聞聲抬起身，先是看見珍妮發白的臉，隨後才看見石臺邊緣那一點銀白。他向側前方跨出一步，將珍妮擋在身後。「別動。」沒有再動。滑開的披風只露出一根食指。銀白色的指骨從血肉中延伸出來，表面沒有覆蓋皮膚，也找不到拼接留下的縫隙。珍妮的視線停在那裡。「那是……機械化……？」陌生的詞落進石室。沒有回答。",
                    journal_title="被稱作機械化",
                    journal_body="右手食指露出。珍妮說出機械化。這個詞此前沒有聽過。沒有回答。",
                    sets=["ch019.heardMechanized"],
                    reveals=["fact.character.mechanizedWord"],
                ),
                hs(
                    "hotspot.ch019.canControl",
                    "能否控制",
                    "洛克問能不能控制它。銀白色食指在石臺邊緣緩慢屈起，指尖停了一息，隨後重新落回石面。「能。」洛克扯開綁帶，長柄滑到手里。「遮起來。」用左手拉回披風，將披風邊緣繞過手腕，壓進皮革束帶下方。",
                    journal_title="遮回右手",
                    journal_body="表示能控制那根手指。依對方要求，重新用披風遮住右手。",
                    requires=["ch019.heardMechanized"],
                    sets=["ch019.coveredHand"],
                    erosion="ch19.coverHand",
                ),
                hs(
                    "hotspot.ch019.luluStepsIn",
                    "她擋到中間",
                    "她從石臺旁擠了過來，硬是將半個身子塞進與洛克之間。「他能控制喵……！」左手落在她肩上。「露露。」她抿住嘴，終於抱著蛋形物回到身旁。珍妮重新拉好布袋：「我們帶你們離開關區。只到外面的岔路。」洛克沉默一息：「就到岔路。」",
                    journal_title="只送到岔路",
                    journal_body="她想擋在前面。被叫住後回到身旁。對方答應帶離關區，只到外面的岔路。",
                    requires=["ch019.coveredHand"],
                    sets=["ch019.agreedFork"],
                ),
            ],
            [
                act(
                    "action.ch019.leaveRoom",
                    "離開石室",
                    "等右手全部遮蓋好，洛克才示意外面。「走吧。」最後一點餘火被風壓進灰裡。",
                    requires=["ch019.agreedFork"],
                    sets=["ch019.leftRoom"],
                    next_scene="scene.ch019.leavePass",
                )
            ],
        ),
        scene(
            "scene.ch019.leavePass",
            "走出關區",
            "place.ch019.outerGap",
            [
                "石室外的天光仍是近乎白色。珍妮沿著低牆外側前行。洛克落後她幾步。兩人走在更後方。",
                "先前的人影沒有再次出現。",
            ],
            [
                hs(
                    "hotspot.ch019.paleStones",
                    "踩淺色的地方",
                    "「踩淺色的地方。」洛克用長柄末端點了點泥路邊緣。「右邊的牆底空了。」先踏上白石標出的路痕。靴底壓過時，附近泥層微微下陷，右側牆根隨即滲出一小股黑水。將落腳的位置讓給她。",
                    journal_title="跟著白石走",
                    journal_body="洛克要人踩淺色石塊。右側牆底是空的。把落腳處讓給她。",
                    sets=["ch019.followedPath"],
                ),
                hs(
                    "hotspot.ch019.crossDitch",
                    "扶她過窄溝",
                    "她來到窄溝前。懷裡的蛋形物擋住了她往下看的視線。石頭在泥裡輕晃了一下。伸出左手，托住她的左臂，帶著她跨過斷石。她低頭確認蛋形物沒有碰壞，才小聲嘀咕：「差一點喵……」步幅比先前短了一些。",
                    journal_title="扶過窄溝",
                    journal_body="窄溝前以左手扶她過去。蛋形物沒有放下。",
                    requires=["ch019.followedPath"],
                    sets=["ch019.crossedDitch"],
                ),
                hs(
                    "hotspot.ch019.gear",
                    "缺齒的齒輪",
                    "洛克撥開碎磚時，一枚沾滿濕灰的齒輪滾了出來。珍妮撿起齒輪。外圈的齒尖缺了半圈，中央套環卻仍保持完整。她緩慢轉了一下，沒有卡住。她問都壞成這樣了也要帶走。珍妮又轉了一次：「裡面還能用。」",
                    journal_title="還能用的齒輪",
                    journal_body="珍妮撿起缺齒齒輪。她說裡面還能用，便收進布袋。",
                    requires=["ch019.crossedDitch"],
                    sets=["ch019.sawGear"],
                ),
                hs(
                    "hotspot.ch019.hollowWall",
                    "牆根的空響",
                    "珍妮撥開牆根濕灰，露出一截銀灰色金屬構件。洛克將長柄橫到她身前：「別動。」鐵鉤敲了兩下，牆內傳回相同的空響。珍妮收回手。那截金屬構件仍裸露在碎石下方。四人繼續向前。",
                    journal_title="牆內是空的",
                    journal_body="牆根露出金屬構件。敲擊後牆內是空響。沒有繼續挖。",
                    requires=["ch019.sawGear"],
                    sets=["ch019.heardHollow"],
                ),
                hs(
                    "hotspot.ch019.outside",
                    "走出外牆缺口",
                    "外牆缺口逐漸出現在前方。剛走出牆影，銀色髮絲便被風掀離肩背。向外側挪開半步，擋住缺口最強的一股風。從關外望去，坍塌巨門只剩半道灰黑輪廓。更高處的牆垛之上，那道人影曾經站立的位置，如今只有風。她抱著蛋形物來到身旁：「我們真的出來了喵……」「嗯。」",
                    journal_title="走出裂痕關",
                    journal_body="四人走出外牆缺口。關外風大。牆垛上的人影沒有再出現。",
                    requires=["ch019.heardHollow"],
                    sets=["ch019.leftPass"],
                    reveals=["fact.character.leftCrackPass"],
                ),
                hs(
                    "hotspot.ch019.templeFar",
                    "關外再看神庭",
                    "那座神庭仍懸在更高處。失去殘垣斷壁的切割後，整座神庭展開在關外天際。她停了下來：「從這裡看，好像更大了喵……」最後看了一眼那片淡金色輪廓。隨後沿著車轍向前。遠方神庭最高層的一列狹窄燈格裡，其中一格忽然由暗轉亮。圓柱深處傳來一聲極輕的構件轉動，很快又止住。最高處的那一格燈，仍然亮著。",
                    journal_title="神庭高處亮了一格",
                    journal_body="關外再看神庭。最高處有一格燈由暗轉亮。那一格仍亮著。為何亮起，不知道。",
                    requires=["ch019.leftPass"],
                    sets=["ch019.sawTempleLamp"],
                    reveals=["fact.character.templeLamp"],
                ),
            ],
            [
                act(
                    "action.ch019.toFork",
                    "走到岔路",
                    "路面很快出現一道分岔。其中一條仍保留著兩道很深的車轍。另一條窄得多，斜斜穿入右側低地。",
                    requires=["ch019.sawTempleLamp"],
                    sets=["ch019.reachedFork"],
                    next_scene="scene.ch019.fork",
                )
            ],
            records=["record.ch019.leavePass"],
        ),
        scene(
            "scene.ch019.fork",
            "關外岔路",
            "place.ch019.fork",
            [
                "珍妮先踏上那條窄路，隨後才停下來。",
                "洛克用長柄工具的鐵鉤末端指向前方車轍。",
            ],
            [
                hs(
                    "hotspot.ch019.mainRoad",
                    "主路通往邊境之城",
                    "「順著這條主路走。半路還會碰上幾條岔道。別離開車轍最深的那一條，它通往邊境之城。」她問他們不去城裡嗎。珍妮說家不在城裡，從這邊回去近很多。",
                    journal_title="主路通往邊境之城",
                    journal_body="洛克指向最深的車轍，說它通往邊境之城。洛克與珍妮的家不在城裡。",
                    sets=["ch019.heardCityRoad"],
                    reveals=["fact.character.borderCityRoad"],
                ),
                hs(
                    "hotspot.ch019.hideHand",
                    "別讓人看見那隻手",
                    "「還有一件事。」洛克用手背碰了碰自己的右腕。「到了有人的地方，別讓人看見那隻手。」左手壓過腕間束帶，披風仍牢牢覆在右手上。「嗯。」「我至少還問了你。換成別人，看見它，未必肯開口。」再次收緊右腕的束帶。",
                    journal_title="有人處要遮手",
                    journal_body="洛克提醒到了有人的地方，別讓人看見那隻手。把束帶重新收緊。",
                    requires=["ch019.heardCityRoad"],
                    sets=["ch019.warnedHand"],
                    reveals=["fact.character.hideHandInTown"],
                ),
                hs(
                    "hotspot.ch019.halfRation",
                    "分出一半乾糧",
                    "「等一下。」掀開披風一角，從外套內側暗袋取出黑色包裝。裡面的銀白色方塊互相碰撞。洛克問這是什麼。「食物。」珍妮問能不能吃。「能。」她說只是沒有味道。將方塊逐一取出，分成相同的兩份。左側那一份收進外套內側。剩下的一半重新落回黑色包裝，遞向洛克。「給你們。」洛克沒有立刻接。「你們自己留著。」「還有一半。」「那兩塊餅不用還。」左手沒有收回。「不是還。」洛克最後還是伸出手，接住了它。",
                    journal_title="把一半乾糧給他們",
                    journal_body="把黑色包裝裡的乾糧分成兩半。一半留下，一半交給洛克與珍妮。不是還餅。",
                    requires=["ch019.warnedHand"],
                    sets=["ch019.gaveHalf"],
                    reveals=["fact.character.halfRation"],
                ),
                hs(
                    "hotspot.ch019.farewell",
                    "在岔路分開",
                    "她向珍妮走近一步：「再見，珍妮。」頓了頓，又朝洛克補了一句。珍妮沉默了一會兒：「路上小心。」已踏上主路。她回身揮了揮尾巴，這才跟上。走到土坡最高處時，步子慢了一拍。隨後，兩人一同消失在土坡另一側。另一條路上，洛克重新打開黑色包裝。珍妮沒有伸手：「先別吃。」他把包裝塞進裝著拾荒物的夾層。",
                    journal_title="岔路分別",
                    journal_body="在岔路與洛克、珍妮分開。兩人沿主路走向邊境之城。對方沒有立刻食用那一半乾糧。",
                    requires=["ch019.gaveHalf"],
                    sets=["ch019.parted"],
                ),
            ],
            [
                act(
                    "action.ch019.finish",
                    "沿主路向前",
                    "主路上只剩兩行深淺不同的腳印。前方道路逐漸變寬。",
                    requires=["ch019.parted"],
                    sets=["ch019.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH020 = {
    "id": "v1.script.ch020",
    "chapterId": "v1.ch020",
    "startSceneId": "scene.ch020.cityRoad",
    "locations": [
        {"id": "place.ch020.cityRoad", "arcId": "v1.arc.03", "displayName": "通往瓦爾贊的主路", "modernAffiliation": "弗里"},
        {"id": "place.ch020.stall", "arcId": "v1.arc.03", "displayName": "城外布棚攤位", "modernAffiliation": "弗里"},
        {"id": "place.ch020.southGate", "arcId": "v1.arc.03", "displayName": "瓦爾贊南門", "modernAffiliation": "弗里"},
        {"id": "place.ch020.bountyBoard", "arcId": "v1.arc.03", "displayName": "南門懸賞榜", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, BADGE, POTTERY, RATION, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch020.bounty",
            "placeId": "place.ch020.bountyBoard",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "懸賞榜。數字八百。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["榜上文字仍無法閱讀"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch020.cityRoad",
            "城牆升起",
            "place.ch020.cityRoad",
            [
                "土坡另一側的道路逐漸變寬。越往前走，地面留下的痕跡便越多。",
                "道路盡頭，一段灰白色城牆正從低矮山脊後方緩慢升起。",
            ],
            [
                hs(
                    "hotspot.ch020.seeWall",
                    "看見城牆",
                    "牆體沿著地勢向兩側延伸，中央城門比周圍高出一截。城門前方已經聚集了不少人。她的耳朵一下豎了起來：「好多人喵……」腳步慢了下來。",
                    journal_title="前方有城",
                    journal_body="主路盡頭出現城牆與城門。門前已經聚了不少人。",
                    sets=["ch020.sawWall"],
                ),
                hs(
                    "hotspot.ch020.wagon",
                    "貨車上的殘件",
                    "一輛裝滿木箱的四輪貨車追了上來。趕車男人遠遠抬手：「靠邊！」帶著她退到路旁。最外側木箱沒有完全蓋好，幾截鏽蝕金屬從縫隙裡露了出來。其中一件像是某種獸類的腿骨，關節位置仍連著數片厚重甲殼。看著木箱縫隙裡露出的金屬關節：「構造和塔裡的那個很像。」",
                    journal_title="殘件像塔裡的構造",
                    journal_body="貨車上露出金屬殘件。構造和觀測塔裡見過的很像。是什麼，還沒有名稱。",
                    requires=["ch020.sawWall"],
                    sets=["ch020.sawWagon"],
                    reveals=["fact.character.wagonParts"],
                ),
                hs(
                    "hotspot.ch020.crowd",
                    "路上的各種人",
                    "一名身材矮壯的男人推著堆滿礦石的雙輪車。另一側，一名有著灰色獸耳的青年背著長筒皮袋穿過貨車。更靠近城門的位置，一名身形高挑的女人披著深綠斗篷，尖長耳朵從淺金色髮絲間露出少許。她腰間沒有兵器，背後卻固定著一柄細長木弓。",
                    journal_title="路上不只一種人",
                    journal_body="城門前有矮人、獸耳青年與尖耳女子。這裡的人與先前廢墟不同。",
                    requires=["ch020.sawWagon"],
                    sets=["ch020.sawCrowd"],
                ),
                hs(
                    "hotspot.ch020.windCloak",
                    "風掀開披風",
                    "一陣風從道路前方吹來。肩上的披風被掀開一角。她的目光立即落向右手。「等一下喵。」她騰不出手，只能用尾巴纏住披風邊緣，用力向路旁拉了一下。停下腳步。「怎麼了？」「洛克說過，不能讓別人看見喵。」「遮住了。」「風一吹就會露出來喵。」",
                    journal_title="風會掀開披風",
                    journal_body="風把披風掀開一角。她提醒右手不能讓別人看見。只靠披風不夠穩。",
                    requires=["ch020.sawCrowd"],
                    sets=["ch020.cloakLifted"],
                ),
            ],
            [
                act(
                    "action.ch020.toStall",
                    "走向布棚",
                    "她朝道路兩側搜尋，很快看見一座搭在城外石牆旁的低矮布棚。棚下掛著背包、皮帶與舊水囊。",
                    requires=["ch020.cloakLifted"],
                    sets=["ch020.foundStall"],
                    next_scene="scene.ch020.stall",
                )
            ],
        ),
        scene(
            "scene.ch020.stall",
            "城外布棚",
            "place.ch020.stall",
            [
                "布棚後坐著一名身材矮壯的婦人。她正用一把短刀削去皮帶邊緣翹起的毛刺。",
                "聽見腳步聲，她才抬起眼睛。",
            ],
            [
                hs(
                    "hotspot.ch020.askPack",
                    "詢問背包",
                    "她看了看布條，又看向懸掛的背包。「有不容易壞的背包喵……？」婦人從身後扯下一只灰褐色皮包。右側肩帶已經斷裂。「兩吉爾。」她眨了一下眼睛：「吉爾……？」婦人捏出一枚金色硬幣：「金幣。」將左手伸進外套暗袋，指尖碰到被布帶固定住的五枚薄片。停了一息，又將左手收了回來。「沒有。」",
                    journal_title="沒有吉爾",
                    journal_body="背包要兩吉爾。第一次聽見吉爾，對方說是金幣。身上沒有。",
                    sets=["ch020.heardGil"],
                    reveals=["fact.character.gilNamed"],
                ),
                hs(
                    "hotspot.ch020.repairOffer",
                    "提出修補換背包",
                    "她看著斷掉肩帶的背包，又看了看木箱旁裂開的護袋與扯裂的寬肩帶。「我可以幫你修喵。」「你會修皮……？」「會刺繡……」「這不是布。」她沒有碰護袋，只沿著裂口看了一遍：「內層沒有斷……外面的線先鬆了。」婦人手裡的短刀停住了。",
                    journal_title="以修補換背包",
                    journal_body="她提出修好護袋與肩帶，換那只背包。婦人讓她先修一個。",
                    requires=["ch020.heardGil"],
                    sets=["ch020.offeredRepair"],
                ),
                hs(
                    "hotspot.ch020.holdEgg",
                    "代為托住蛋形物",
                    "她低頭看了看懷裡的東西，又看過來。伸出左手。她立即後退半步：「你不准亂放。」「嗯。」「也不能讓它滾下去喵……」「嗯。」「更不能拿它墊東西喵……！」沒有回答。她又看了兩息，才小心翼翼將蛋形物交到左臂上。單手托住。蛋形物的重量讓手臂向下一沉，隨後便穩穩停在胸前。",
                    journal_title="托住蛋形物",
                    journal_body="她修補時，以左臂托住蛋形物。沒有放下，也沒有拿去墊東西。",
                    requires=["ch020.offeredRepair"],
                    sets=["ch020.heldEgg"],
                ),
                hs(
                    "hotspot.ch020.repaired",
                    "修好護袋與肩帶",
                    "她沒有沿著裂口直接下針。先挑開兩側仍然完整的線腳，將一段厚度相近的窄皮壓進內層，再沿著原有紋樣逐針收回。婦人接過護袋，向兩側撐開。補過的位置沒有變形。婦人又把裂開的寬肩帶推過去。她很快拆開重縫。婦人什麼也沒說，只拿起那只灰褐色背包，扔到她懷裡。「拿走。」又把一捆裁剩的布條推過去。她挑出兩條較乾淨的灰布，將其餘布條收進背包。婦人又給了一小團線，要她自己把肩帶修好。她在包內添了一道交叉固定帶，蛋形物放進去後，被舊布與兩條皮帶牢牢扣在中央。輕輕晃了一下，裡面沒有傳出碰撞聲。",
                    journal_title="換到背包",
                    journal_body="她修好護袋與肩帶，換到灰褐色背包。蛋形物改放進背包。另得兩條灰布。",
                    requires=["ch020.heldEgg"],
                    sets=["ch020.gotPack"],
                    grants=["item.travelPack", "item.grayCloth"],
                    reveals=["fact.character.packByRepair"],
                ),
            ],
            [
                act(
                    "action.ch020.wrapHand",
                    "到矮牆後纏布",
                    "「先去後面。」兩人繞到布棚後方一段矮牆旁。城門方向被堆放的木箱遮住。",
                    requires=["ch020.gotPack"],
                    sets=["ch020.wentBehind"],
                    next_scene="scene.ch020.wrap",
                )
            ],
        ),
        scene(
            "scene.ch020.wrap",
            "灰布遮手",
            "place.ch020.stall",
            [
                "她先確認沒有人看向這邊。",
                "「右手。」",
            ],
            [
                hs(
                    "hotspot.ch020.wrapFingers",
                    "用灰布纏住兩指",
                    "伸出被披風覆住的右手。銀白色食指與中指從袖口下方露了出來。她立即低下頭，將第一條灰布纏上食指。纏到第二根手指時，屈了一下指節。她停住：「太緊了喵……？」「一點。」她把布條鬆開半圈，重新調整位置。灰布逐漸蓋住銀白色指骨。她又用第二條布帶從指根繞到手背，最後在腕側打結。「動一下喵。」依次屈起兩根手指，布條仍貼在原位。她把披風重新蓋回去。「這樣就算被風吹開，也只會看見受傷的手喵。」看了一眼右手。「嗯。」",
                    journal_title="灰布遮住兩指",
                    journal_body="她用灰布纏住右手食指與中指。布條不會因屈指滑開。披風重新蓋上。",
                    sets=["ch020.wrappedHand"],
                    erosion="ch20.wrapCloth",
                    reveals=["fact.character.clothWrapped"],
                ),
            ],
            [
                act(
                    "action.ch020.toGate",
                    "回到南門前",
                    "兩人重新回到道路。城門前的人群比先前更加密集。",
                    requires=["ch020.wrappedHand"],
                    sets=["ch020.returnedGate"],
                    next_scene="scene.ch020.southGate",
                )
            ],
        ),
        scene(
            "scene.ch020.southGate",
            "瓦爾贊南門",
            "place.ch020.southGate",
            [
                "一支四人隊伍正穿過城門前的人群。走在最前方的男人背著寬盾。",
                "城門上方嵌著一塊深色石牌，石牌上的文字與裂痕關薄牌相同，筆畫整齊而陌生。",
            ],
            [
                hs(
                    "hotspot.ch020.races",
                    "城門前的種族",
                    "幾名矮人推著裝滿金屬殘件的拖車。右側一名守衛有著黑色獸耳。另一側站著一名矮人守衛。更遠處，一名披著長斗篷的精靈正與貨車主人交談。她走得越來越慢：「原來這裡有這麼多種族喵……」沒有停下。她立即快走幾步跟上。",
                    journal_title="南門前有多種族",
                    journal_body="南門前看見矮人、獸耳守衛與精靈。她說原來這裡有這麼多種族。",
                    sets=["ch020.sawRaces"],
                    reveals=["fact.character.manyRaces"],
                ),
                hs(
                    "hotspot.ch020.gateSign",
                    "認不得的城門石牌",
                    "她仰頭看了一會兒，仍認不出石牌上任何一個字。前方忽然傳來守衛的喊聲：「瓦爾贊南門……！貨車走右道，行人靠左……！」她抬起頭，將那個名字小聲重複了一遍：「瓦爾贊……」",
                    journal_title="這裡叫瓦爾贊",
                    journal_body="城門石牌仍讀不懂。守衛喊出瓦爾贊南門。她把這個名字重複了一遍。",
                    requires=["ch020.sawRaces"],
                    sets=["ch020.heardValzan"],
                    reveals=["fact.character.valzanNamed"],
                ),
            ],
            [
                act(
                    "action.ch020.toBoard",
                    "走向懸賞榜",
                    "城門左側砌著一座寬大的石棚。棚頂下方並排架著八塊木板，數十張紙張與薄木片被釘在上面。她朝那邊走去。跟在她身後。",
                    requires=["ch020.heardValzan"],
                    sets=["ch020.approachedBoard"],
                    next_scene="scene.ch020.bountyBoard",
                )
            ],
        ),
        scene(
            "scene.ch020.bountyBoard",
            "南門懸賞榜",
            "place.ch020.bountyBoard",
            [
                "木板最上方刻著一行較大的文字。她看了片刻：「還是不認識喵……」",
                "雖然文字無法閱讀，部分告示卻畫著粗略圖像。",
            ],
            [
                hs(
                    "hotspot.ch020.eightHundred",
                    "八百吉爾的懸賞",
                    "一張紙上是一頭四足獸形輪廓。背部突出數道尖銳構件，胸腹中央還畫著一枚被圓圈標出的黑點。旁邊標著能辨認的數字。「八百……？」旁邊有人接過話：「懸賞八百吉爾。」一名身穿深藍斗篷的年輕男子朝圖像抬了抬下巴：「裂痕關東坡深處那兩頭機械生命……帶回有編號的左腿，一條也值四百吉爾。」她把「機械生命」四個字念了一遍。",
                    journal_title="東坡機械生命懸賞",
                    journal_body="懸賞榜上有人轉述：東坡兩頭機械生命，合計八百吉爾。文字仍讀不懂，數字能認。",
                    sets=["ch020.heardBounty"],
                    reveals=["fact.character.eastSlopeBounty"],
                ),
                hs(
                    "hotspot.ch020.ironBeast",
                    "鐵基獸舊榜",
                    "更高處釘著一張發黃的皮紙。圖像已經有些模糊，只能看出一頭伏低身體的巨大獸形。她抬起手指：「那個也是機械生命喵……？」短刃女人說：「鐵基獸。」年輕男子說小時候那張懸賞就掛在那裡了。灰衣人說上一次百年暴走留下的東西，沒有那麼容易處理。那張懸賞下方的細條仍完整垂著。",
                    journal_title="鐵基獸懸賞仍在",
                    journal_body="舊榜上畫著鐵基獸。旁人說那是上一次百年暴走留下的東西。細條仍沒人撕走。",
                    requires=["ch020.heardBounty"],
                    sets=["ch020.sawIronBeast"],
                    reveals=["fact.character.ironBeastPoster"],
                ),
                hs(
                    "hotspot.ch020.erosionNotice",
                    "侵蝕通報",
                    "最右側的一塊木板前幾乎沒有人停留。那裡釘著數張帶有紅色邊框的告示。其中一張畫著人形輪廓，右臂被塗成深黑色。一名孩子剛抬手指向圖像，身旁女人便壓下他的手：「那是侵蝕通報，別碰。」她悄悄走到右側，尾巴繞到披風後方，壓住可能被風吹開的下緣。「別讓它露出來喵……」「嗯。」",
                    journal_title="紅框是侵蝕通報",
                    journal_body="紅框告示被稱作侵蝕通報。旁人叫孩子別碰。她用尾巴壓住披風下緣。",
                    requires=["ch020.sawIronBeast"],
                    sets=["ch020.sawErosionNotice"],
                    reveals=["fact.character.erosionNotice"],
                ),
                hs(
                    "hotspot.ch020.noGuild",
                    "沒有隊伍也沒有公會",
                    "持盾男人注意到這邊：「外地人……？」點了點頭。「哪個隊的……？」「沒有隊伍。」短刃女人問公會也沒登記。「沒有。」「只是在旅行……？」「嗯。」她立即開口，聲音忽然停住，抿了一下嘴：「我也是。」",
                    journal_title="尚未登記公會",
                    journal_body="告訴對方沒有隊伍，也沒有公會登記。只是在旅行。",
                    requires=["ch020.sawErosionNotice"],
                    sets=["ch020.saidTravelers"],
                    reveals=["fact.character.noGuildYet"],
                ),
                hs(
                    "hotspot.ch020.freeGuild",
                    "弗里公會與裂杯",
                    "年輕男子撕下一條細紙：「東坡那張不接。」灰衣人問交哪裡的。他說關務所，守關方的印。短刃女人說那就不接，進城看弗里公會的。她低聲重複：「弗里……」短刃女人回頭朝城內指了一下：「進門沿石路直走……掛裂杯木牌的就是。」四人轉身向城門走去。她看著他們離開：「酒館……？」",
                    journal_title="弗里公會與裂杯",
                    journal_body="旁人提到弗里公會，並指向掛裂杯木牌的酒館。尚未進城。",
                    requires=["ch020.saidTravelers"],
                    sets=["ch020.heardFreeCup"],
                    reveals=["fact.character.freeGuildAndCup"],
                ),
                hs(
                    "hotspot.ch020.recordBoard",
                    "月之石對準懸賞榜",
                    "她仍然讀不懂上面的文字。月之石卻已經被她握在手中。淡藍色晶石表面浮出一縷極細銀光。",
                    journal_title="銀光對準懸賞榜",
                    journal_body="她握著月之石對準懸賞榜。晶石表面浮出極細銀光。榜上文字仍無法閱讀。",
                    requires=["ch020.heardFreeCup"],
                    sets=["ch020.recordedBoard"],
                    reveals=["fact.character.bountyRecorded"],
                ),
            ],
            [
                act(
                    "action.ch020.finish",
                    "停在南門外",
                    "南門就在前方。貨車走右道，行人靠左。兩人仍站在懸賞榜前。城門還沒有踏進去。",
                    requires=["ch020.recordedBoard"],
                    sets=["ch020.completed"],
                    completes=True,
                )
            ],
            records=["record.ch020.bounty"],
        ),
    ],
}


def main() -> None:
    write("ch016.json", CH016)
    write("ch017.json", CH017)
    write("ch018.json", CH018)
    write("ch019.json", CH019)
    write("ch020.json", CH020)


if __name__ == "__main__":
    main()
