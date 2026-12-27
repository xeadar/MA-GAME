#!/usr/bin/env python3
"""產生 Ch.21～Ch.25 可玩劇本。文案依底稿，不補完缺失，不寫入作者層。"""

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
PACK = {"id": "item.travelPack", "playerVisibleName": "灰褐色背包", "trueCategory": None, "authorOnly": False}
CLOTH = {"id": "item.grayCloth", "playerVisibleName": "灰布", "trueCategory": None, "authorOnly": False}

CH021 = {
    "id": "v1.script.ch021",
    "chapterId": "v1.ch021",
    "startSceneId": "scene.ch021.southGate",
    "locations": [
        {"id": "place.ch021.southGate", "arcId": "v1.arc.03", "displayName": "瓦爾贊南門", "modernAffiliation": "弗里"},
        {"id": "place.ch021.cityStreet", "arcId": "v1.arc.03", "displayName": "瓦爾贊主街", "modernAffiliation": "弗里"},
        {"id": "place.ch021.crackedCup", "arcId": "v1.arc.03", "displayName": "裂杯酒館", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch021.menu",
            "placeId": "place.ch021.crackedCup",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "裂杯。木牌上的數字。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["牌上文字仍無法閱讀"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch021.southGate",
            "瓦爾贊南門",
            "place.ch021.southGate",
            [
                "露露鬆開握著月之石的手。「記住了喵。」「看懂了…？」「沒有。」她把晶石收回衣襟。「可以先記住，之後說不定能看懂喵。」",
                "兩人隨著人流向瓦爾贊南門走去。貨車被引向右側較寬的通道，行人則沿著左側窄門依次進城。",
            ],
            [
                hs(
                    "hotspot.ch021.rememberUnread",
                    "先記住看不懂的字",
                    "她說可以先記住，之後說不定能看懂。晶石已收回衣襟。榜上文字仍然無法閱讀。",
                    journal_title="先記住，尚未看懂",
                    journal_body="她把無法閱讀的告示先記住。月之石收回衣襟。文字仍看不懂。",
                    sets=["ch021.rememberedUnread"],
                    reveals=["fact.character.enteredValzan"],
                ),
                hs(
                    "hotspot.ch021.gateGuard",
                    "穿過城門陰影",
                    "守衛的目光先掃過衣著，隨後落在她背後的舊包上。舊背包被裡面的東西撐得鼓起一塊。守衛盯了一眼，便將視線移向下一人。「往前走，別停在這裡。」帶著她穿過城門陰影。右手仍垂在灰布與披風之下。",
                    journal_title="南門守衛放行",
                    journal_body="守衛看過舊包後放行。穿過城門陰影。右手仍以灰布遮掩。",
                    requires=["ch021.rememberedUnread"],
                    sets=["ch021.enteredCity"],
                ),
                hs(
                    "hotspot.ch021.lookBackBoard",
                    "回頭看懸賞榜",
                    "身後的木板即將被石牆遮住時，她又回頭看了一眼。新的細條被人撕下，舊的告示被風掀起，鐵基獸那張發黃的懸賞仍掛在最高處。",
                    journal_title="鐵基獸舊榜仍在",
                    journal_body="進城前回望懸賞榜。鐵基獸那張發黃的懸賞仍掛在最高處。",
                    requires=["ch021.enteredCity"],
                    sets=["ch021.lookedBack"],
                ),
            ],
            [
                act(
                    "action.ch021.toStreet",
                    "沿主街往前",
                    "她的耳朵忽然抖了一下。沒有跟上來。「怎麼了…？」她愣了愣，搖了搖頭：「不知道…好像有人敲了什麼…聽不清喵…」沒有再問，繼續向前。",
                    requires=["ch021.lookedBack"],
                    sets=["ch021.heardKnock"],
                    next_scene="scene.ch021.cityStreet",
                )
            ],
        ),
        scene(
            "scene.ch021.cityStreet",
            "瓦爾贊主街",
            "place.ch021.cityStreet",
            [
                "石路兩側的招牌一塊接一塊掠過。牌面上的字跡各不相同，兩人卻連一個字也認不出。",
                "人流在這裡分成幾股。一股湧向左側的市集，一股沿著石階向上，其餘人則順著前方主街逐漸散開。",
            ],
            [
                hs(
                    "hotspot.ch021.unreadSigns",
                    "認不得的招牌",
                    "木製的、鐵皮的，還有幾塊只剩半截釘在牆上。牌面上的字跡各不相同，一個字也認不出。她跟在身後，兩隻耳朵不時轉向路過的攤販。「這裡的人好多喵…」「嗯。」",
                    journal_title="主街招牌讀不懂",
                    journal_body="瓦爾贊主街的招牌一個字也認不出。人流分成幾股。",
                    sets=["ch021.sawSigns"],
                    reveals=["fact.character.unreadCitySigns"],
                ),
                hs(
                    "hotspot.ch021.crackedSign",
                    "斷成兩截的酒杯木牌",
                    "一塊木牌從人群縫隙裡露出邊角。木牌從中斷成兩截，仍被一道鐵箍勉強束在一起。牌面中央畫著一只酒杯，斷痕恰好從杯身穿過。「到了。」她仰頭看了一眼那塊木牌：「就是這裡喵。」",
                    journal_title="裂杯木牌",
                    journal_body="找到從中斷成兩截的酒杯木牌。斷痕恰好從杯身穿過。",
                    requires=["ch021.sawSigns"],
                    sets=["ch021.foundCup"],
                ),
            ],
            [
                act(
                    "action.ch021.toTavern",
                    "進入裂杯酒館",
                    "酒館內比外面暗得多。橫梁下掛著幾盞晶燈，光只聚在桌面附近，人臉大多籠在陰影裡。",
                    requires=["ch021.foundCup"],
                    sets=["ch021.enteredTavern"],
                    next_scene="scene.ch021.crackedCup",
                )
            ],
        ),
        scene(
            "scene.ch021.crackedCup",
            "裂杯酒館",
            "place.ch021.crackedCup",
            [
                "靠牆的一張空桌。右側長凳貼著石牆，晶燈的光只照到桌面一角。",
                "纏著灰布的右手垂在牆面與長凳之間。",
            ],
            [
                hs(
                    "hotspot.ch021.sitWall",
                    "靠牆坐下",
                    "在右側坐下。纏著灰布的右手垂在牆面與長凳之間。她跟著坐到對面，背包卡在腿邊。「為什麼坐這裡喵…？」用左手按了一下右腕的灰布。「安靜。」「才不安靜喵，這裡吵死了。」沒有再解釋。",
                    journal_title="靠牆遮住右手",
                    journal_body="在裂杯靠牆坐下。灰布纏著的右手垂在牆面與長凳之間。",
                    sets=["ch021.satWall"],
                ),
                hs(
                    "hotspot.ch021.grayEar",
                    "灰耳女人詢問支系",
                    "一名灰耳女人穿著磨舊的皮甲，端著酒杯從桌旁經過。她先看了看她的耳朵，又將目光移向長凳旁的尾巴。「妳是哪一支的…？」「哪一支喵…？」女人抬起手指，碰了碰自己頭頂的灰色耳朵。「獸靈。」「本姑娘…不知道喵。」女人說沒見過這樣的耳朵，尾巴也對不上。她是傭兵，東坡那種懸賞接得比別人多。肩上別著一枚銀灰色狼牙。女人走開後，她抬手摸了摸自己的耳朵：「她也不認得喵…」",
                    journal_title="灰耳女人不認得支系",
                    journal_body="灰耳女人問她是哪一支獸靈。她說不知道。女人肩上別著銀灰狼牙。",
                    requires=["ch021.satWall"],
                    sets=["ch021.metGrayEar"],
                    reveals=["fact.character.beastkinBranchUnknown"],
                ),
                hs(
                    "hotspot.ch021.askPrice",
                    "問桌角木牌的價錢",
                    "桌角立著一塊小木牌，上面刻著幾行字與數字。她湊近看了看，抬手碰向胸口的月之石，指尖剛觸到晶面便停住。她緩緩收回手，改用手指點著牌面上的數字。「這個…是要多少喵？」夥計報了個數：「兩份燉肉，一份麵餅，四吉爾。」又指旁邊一行：「兩吉爾，只有麵餅沒有肉。」左手伸進外套暗袋，隨後又抽回。「沒有錢。」",
                    journal_title="雙人餐四吉爾",
                    journal_body="夥計說兩份燉肉、一份麵餅要四吉爾。身上沒有錢。牌上文字仍讀不懂。",
                    requires=["ch021.metGrayEar"],
                    sets=["ch021.heardPrice"],
                    reveals=["fact.character.mealPriceFour"],
                ),
                hs(
                    "hotspot.ch021.sewForMeal",
                    "以縫補抵飯錢",
                    "她從背包外袋取出剩下的線團與針具。「我會縫。布的、皮的都可以喵。」後廚走出一名體型壯碩的女人，把藤籃放到桌上。裡面是兩條脫線的圍裙繫帶、一塊邊角裂開的厚布和一只掌側開口的隔熱手套。「這些全部修好，兩碗燉肉，一份麵餅。」「成交喵。」她一針針修好。女人檢查後說：「行。」夥計端來兩碗燉肉與一份麵餅，另附一小碟醃菜。「醃菜不算錢。」「謝謝喵！」",
                    journal_title="縫補換得兩份餐",
                    journal_body="她修好藤籃裡的繫帶、厚布與隔熱手套，換得兩碗燉肉與一份麵餅。醃菜不算錢。",
                    requires=["ch021.heardPrice"],
                    sets=["ch021.earnedMeal"],
                    reveals=["fact.character.sewedForMeal"],
                ),
                hs(
                    "hotspot.ch021.overheard",
                    "鄰桌斷續的談話",
                    "鄰桌有人問是不是從北防過來的。「嗯。」「那條路現在不好走吧。」「不好走。」更遠處傳來：「東坡那兩頭，聽說已經有三支隊伍折了。」「核心藏得太深，砍不到就等於白跑。」後面的話混進喧鬧裡。她把身子往鄰桌靠了靠。把她的碗往回推了推。「坐好。」「聽一半就沒了嘛喵…」另一邊又有人說弗里那邊最近收得很緊，沒有推薦信根本進不去。她低聲重複：「弗里公會喵…」「妳認識…？」「不認識。懸賞榜前那個人說過喵。」「吃。」",
                    journal_title="東坡與推薦信",
                    journal_body="鄰桌提到東坡折了隊伍，核心藏得太深。另有人說沒有推薦信進不了弗里公會。話只聽到一半。",
                    requires=["ch021.earnedMeal"],
                    sets=["ch021.heardRumors"],
                    reveals=["fact.character.heardRecommendation"],
                ),
                hs(
                    "hotspot.ch021.oldMan",
                    "最裡側的老人",
                    "最裡側的桌邊坐著一位老人。面前只有一只陶杯。灰白的頭髮束在腦後，外衣袖口打著幾道細密的補丁。身旁放著磨舊的皮製工具袋。一名年輕人湊過去：「聽說您以前替人辨認過記錄者留下的東西。」老人說都是很久以前的事。年輕人提到公會新掛的委託。老人看了一眼銅牌：「是不是記錄者留下的，不是看一張告示就能斷定。」「我不接這種委託。」她的耳朵在「記錄者」三個字傳來時僵了一瞬。她沒有回頭，只低下頭。",
                    journal_title="老人不接記錄者委託",
                    journal_body="最裡側的老人說，是不是記錄者留下的，不是看一張告示就能斷定。他不接這種委託。",
                    requires=["ch021.heardRumors"],
                    sets=["ch021.sawOldMan"],
                    reveals=["fact.character.oldManRecorderTalk"],
                ),
                hs(
                    "hotspot.ch021.moonGleam",
                    "月之石掠過反光",
                    "她俯身把麵餅撕開一角。月之石隨著動作從衣襟滑出半截。移動的燈光正好擦過淡藍色石面。反光只亮了一瞬。她直起身時，月之石又被衣襟遮住。老人的手停在半空。陶杯裡的酒晃出一圈波紋。他的視線越過年輕人的肩膀，直直落在她的衣領上。很久沒有再動。",
                    journal_title="月之石反光一瞬",
                    journal_body="月之石從衣襟滑出半截，反光只亮了一瞬。老人停杯，視線落在衣領上。",
                    requires=["ch021.sawOldMan"],
                    sets=["ch021.moonGleamed"],
                    reveals=["fact.character.moonStoneGleamCup"],
                ),
            ],
            [
                act(
                    "action.ch021.finish",
                    "停在裂杯桌邊",
                    "窗縫透進來的光已經淡了幾分。老人仍坐在最裡側。月之石已收回衣襟。",
                    requires=["ch021.moonGleamed"],
                    sets=["ch021.completed"],
                    completes=True,
                )
            ],
            records=["record.ch021.menu"],
        ),
    ],
}

CH022 = {
    "id": "v1.script.ch022",
    "chapterId": "v1.ch022",
    "startSceneId": "scene.ch022.afterCup",
    "locations": [
        {"id": "place.ch022.crackedCup", "arcId": "v1.arc.03", "displayName": "裂杯酒館", "modernAffiliation": "弗里"},
        {"id": "place.ch022.guestRoom", "arcId": "v1.arc.03", "displayName": "老人住處客房", "modernAffiliation": "弗里"},
        {"id": "place.ch022.workshop", "arcId": "v1.arc.03", "displayName": "老人工作桌", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch022.array",
            "placeId": "place.ch022.workshop",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "縮小陣式。外環缺口。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["殘卷後半沒有寫清晶石由誰拿著"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch022.afterCup",
            "裂杯桌邊",
            "place.ch022.crackedCup",
            [
                "年輕人已經回到自己那桌。老人把陶杯輕輕放回桌面，視線又停留了一息。",
                "他把散落在桌面的小器具一件一件收攏進去，束好袋口，站起身。",
            ],
            [
                hs(
                    "hotspot.ch022.hideNecklace",
                    "把項鍊收好",
                    "老人經過這桌時，腳步停了下來。「把項鍊收好。」聲音很輕。她的手立刻按住衣領，把月之石重新塞進去。抬起頭。「你認得它…？」老人的視線停了一下。「這裡人多，不適合談。」",
                    journal_title="老人提醒收好項鍊",
                    journal_body="老人低聲說把項鍊收好。她把月之石塞回衣領。這裡人多，不適合談。",
                    sets=["ch022.hidNecklace"],
                ),
                hs(
                    "hotspot.ch022.lodgingOffer",
                    "借住一晚的條件",
                    "「你們今晚有落腳的地方嗎…？」兩人都沒有回答。「我家裡有幾間借給同行的空房，你們可以住一晚。」「代價。」「讓我看看她那條項鍊，仍由她拿著，我不碰。」「你想確認什麼…？」老人抬了抬工具袋。「我研究古代遺物，也修復殘缺的陣式。她那條項鍊，很像我在殘卷裡見過的東西。」「願意就跟上，不願意，也把它藏好。」",
                    journal_title="看項鍊換一晚住處",
                    journal_body="老人提供空房。代價是看月之石，仍由她拿著，他不碰。",
                    requires=["ch022.hidNecklace"],
                    sets=["ch022.heardOffer"],
                ),
                hs(
                    "hotspot.ch022.decideFollow",
                    "先看他要做什麼",
                    "她看過來：「真的要跟他走喵…？」望著老人的背影。「他在提醒妳收好。」「看著老頭的裝束也不太像惡人…能相信喵…？」「不能。」站起身。「先看他要做什麼，情況不對我們就離開。」她抓緊背包肩帶。「…那就跟上喵。」",
                    journal_title="不能輕信，先跟上",
                    journal_body="不能輕信老人。先看他要做什麼，情況不對就離開。",
                    requires=["ch022.heardOffer"],
                    sets=["ch022.followed"],
                ),
            ],
            [
                act(
                    "action.ch022.toStreet",
                    "跟上老人",
                    "酒館的喧鬧被關在身後。老人走在前面，落後半步，視線不時掃過周圍的巷口。",
                    requires=["ch022.followed"],
                    sets=["ch022.leftTavern"],
                    next_scene="scene.ch022.nightStreet",
                )
            ],
        ),
        scene(
            "scene.ch022.nightStreet",
            "夜裡的石板路",
            "place.ch022.guestRoom",
            [
                "市集大半已經收起，只剩門前的燈具把石板路照成一段段光斑。",
                "一陣風迎面灌來，吹開老人束起的灰白鬢髮。",
            ],
            [
                hs(
                    "hotspot.ch022.elfEars",
                    "髮下露出的耳廓",
                    "髮絲底下，一截微尖的耳廓露了出來。她的耳朵動了一下。「你是精靈族喵…？」「是。」老人沒有回頭。「那你活了很久喵…？」「夠久。但沒有久到什麼都能親眼見過，只是比別人多些時間查找留下來的東西。」",
                    journal_title="老人是精靈族",
                    journal_body="老人承認自己是精靈族。他說沒有久到什麼都能親眼見過。",
                    sets=["ch022.knewElf"],
                    reveals=["fact.character.oldManIsElf"],
                ),
                hs(
                    "hotspot.ch022.arriveHouse",
                    "抵達住處",
                    "經過一棟外牆重新砌過的房子時，老人抬手指了一下：「這裡以前塌過，那時候的磚色可不是這樣。」沒走多久，他看向前方一扇亮著微光的窗。「到了。」門推開時，屋裡的暖意先一步湧了出來。",
                    journal_title="抵達老人住處",
                    journal_body="跟著老人走到住處。屋裡留著一盞油燈。",
                    requires=["ch022.knewElf"],
                    sets=["ch022.arrivedHouse"],
                ),
            ],
            [
                act(
                    "action.ch022.toGuest",
                    "先看今晚的空房",
                    "老人領著他們穿過主屋和廊道，推開了一扇門扉。「今晚你們住這間。被子在櫃子裡，水在門邊的罐子裡。門栓可以從裡面扣上。」",
                    requires=["ch022.arrivedHouse"],
                    sets=["ch022.shownRoom"],
                    next_scene="scene.ch022.guestRoom",
                )
            ],
        ),
        scene(
            "scene.ch022.guestRoom",
            "借住的空房",
            "place.ch022.guestRoom",
            [
                "她踏入房間，掀開被子的一角，摸了摸墊被，又用指節按過床板與床腳。",
                "背包放到牆角。灰白色的蛋形物仍用交叉的皮帶固定在裡面。",
            ],
            [
                hs(
                    "hotspot.ch022.checkEgg",
                    "檢查背包裡的蛋形物",
                    "她把背包放到牆角，蛋形物仍用交叉的皮帶固定在裡面。然後她又檢查了一遍扣結，才放心鬆手。蛋形物沒有聲音，也沒有動靜。站在門邊，視線掃過窗戶、床底與門栓。",
                    journal_title="蛋形物仍無動靜",
                    journal_body="蛋形物仍固定在背包裡。檢查扣結後沒有任何動靜。",
                    sets=["ch022.checkedEgg"],
                    reveals=["fact.character.eggStillQuiet"],
                ),
            ],
            [
                act(
                    "action.ch022.toWorkshop",
                    "回到主屋工作桌",
                    "兩人回到主屋時，老人已經站在那張工作桌前，正把桌面攤開的雜物一一挪到一旁。",
                    requires=["ch022.checkedEgg"],
                    sets=["ch022.atWorkshop"],
                    next_scene="scene.ch022.workshop",
                )
            ],
            records=["record.ch022.array"],
        ),
        scene(
            "scene.ch022.workshop",
            "工作桌前",
            "place.ch022.workshop",
            [
                "牆邊木架上碼著石片與拓本。牆上釘著幾張不同年代的魔法陣臨摹圖。",
                "老人在桌邊坐下，抬手示意兩人也坐。",
            ],
            [
                hs(
                    "hotspot.ch022.nameStone",
                    "項鍊叫月之石",
                    "「這項鍊妳戴多久了…？」「很久了。」「那…妳是怎麼得到的…？買的嗎…？」她的手摸向衣領。「不是買的喵…是我導師送給我的。」她頓了一下。「成人禮物。」「它有名字嗎…？」「有啊…它叫月之石…導師一直這樣叫它。」老人低聲重複：「月之石…」",
                    journal_title="月之石是導師所贈",
                    journal_body="她說月之石是導師送的成人禮物。導師一直這樣叫它。",
                    sets=["ch022.namedStone"],
                    reveals=["fact.character.moonStoneFromMentor"],
                ),
                hs(
                    "hotspot.ch022.unreadRubbing",
                    "拓本上的古字",
                    "老人攤開第一份拓本。上面的文字十分古老，有些字形只剩模糊的輪廓，幾處邊角更是完全缺失。她看了片刻，搖了搖頭。「這些字本姑娘沒見過…」她的視線落在一座殘缺的陣圖上。「但這個看得懂一部分…」她指向外環兩道交錯的細線。「這裡要先固定喵…不然接上內環之後，兩邊會一起偏掉。」",
                    journal_title="古字沒見過，陣圖看得懂一部分",
                    journal_body="拓本古字她沒見過。殘缺陣圖她看得懂一部分，外環要先固定。",
                    requires=["ch022.namedStone"],
                    sets=["ch022.sawRubbing"],
                    reveals=["fact.character.unreadRubbing"],
                ),
                hs(
                    "hotspot.ch022.assembleArray",
                    "排出縮小陣式",
                    "細小的金屬節點一枚接著一枚落下。遇到缺角，兩人便同時停手。「這裡少了一段喵…」「原件破損時就已經沒有了。」老人說只能按照後世陣式的結構補上。「如果補錯呢…？」「這只是用來比對結構的縮小陣式，不會抽取項鍊裡的力量。補錯了，最多沒有反應。」「不會損傷它…？」「不會。」「至少這座陣式做不到…」許久之後，最外圈與最內圈之間，仍留著幾處無法連起的缺口。",
                    journal_title="縮小陣式仍有缺口",
                    journal_body="排出縮小陣式。缺角沒有補完。老人說這座陣式不會抽取項鍊裡的力量。",
                    requires=["ch022.sawRubbing"],
                    sets=["ch022.assembled"],
                ),
                hs(
                    "hotspot.ch022.noReaction",
                    "月之石放入中央",
                    "「把它放在中間。」她解下月之石，小心放到陣式中央。一息。兩息。三息。陣式沒有任何反應。老人重新調整最外圈的一枚節點，又等了片刻。仍然沒有變化。「果然…殘缺的部分沒有補對…」",
                    journal_title="陣式起初沒有反應",
                    journal_body="月之石放到陣式中央，起初沒有反應。殘缺的部分沒有補對。",
                    requires=["ch022.assembled"],
                    sets=["ch022.placedStone"],
                ),
                hs(
                    "hotspot.ch022.turnNode",
                    "轉動補上的節點",
                    "她看到外圈偏左時停了下來。那枚節點是老人依照後世陣式補上的。「這裡…」「怎麼了…？」「不知道喵…線沒有斷，可是這道槽不該朝裡…」她捏住節點，將朝向內環的細槽轉向左側。月之石表面掠過一縷極細的淡藍微光。光沿著晶石邊緣亮起，隨即熄滅。「剛才的光呢…？」老人說項鍊對這次改動有了反應。「至於妳為什麼會轉它，現在還看不出來。」「沒有喵。至少…本姑娘不記得了…」「剛才那一下，也不是照著導師教的東西改的…」「那就先不下結論。」",
                    journal_title="微光一閃即滅",
                    journal_body="她把補上的節點細槽轉向左側。月之石掠過極細微光，隨即熄滅。為何會轉，現在還看不出來。",
                    requires=["ch022.placedStone"],
                    sets=["ch022.turnedNode"],
                    reveals=["fact.character.arrayMicroglow"],
                ),
                hs(
                    "hotspot.ch022.scrollRecord",
                    "殘卷裡的晶石與記錄者",
                    "老人抽出另一張殘頁。「殘卷沒有留下名稱，只記載它曾經保存過一座陣式的結構。」「很接近，也不代表就是同一件喵。」「對。我只是想確認。」「記載那枚晶石的殘卷裡，同時出現過一位記錄者…」「我要說的不是現在的，而是第七文明末期，裂痕關記載裡的那一位。如果項鏈是同一件，那麼妳的導師也扯上了關連。」她緊緊握住月之石。「…只是長得像…跟我導師有什麼關係喵…？」「至於妳的導師，我大致能推斷出些什麼…但現在還說不了。」「晶石只留下結構。哪裡需要修、又該怎麼修，仍然要靠人判斷。」「記下的是整座陣式，還是只有關鍵節點喵…？」「殘卷沒有寫清楚。」「總共多少人沒有記載，只留下一句——扶老攜幼，盡數得渡。」「支援隊後來去了哪裡，能互相印證的史料到這裡就斷了。」",
                    journal_title="殘卷只留下結構與記錄者",
                    journal_body="殘卷記載晶石曾保存陣式結構，並出現過第七文明末期的記錄者。導師身分現在還說不了。史料到支援隊去向就斷了。",
                    requires=["ch022.turnedNode"],
                    sets=["ch022.heardScroll"],
                    reveals=["fact.character.arrayKeepsStructure"],
                ),
                hs(
                    "hotspot.ch022.eighteenHundred",
                    "年表上的一千八百年",
                    "「妳說過，導師隨支援隊去過裂痕關。」「項鍊的外形。記錄的用途。剛才的節點。」她的耳朵向後壓了些。「都只是巧合喵。」「嗯。」「接近也不能證明殘卷裡的記錄者就是妳導師。」「不能。」老人翻開年表。指尖停在其中一處。「這段記載，距離現在大約一千八百年。」她的手驟然收緊。「巧合喵…一定是…」過了很久，才又低聲重複。「巧合…」「這段記載，最早是誰寫下來的…？」老人搖頭。「不知道。流傳到我手裡以前，已經轉抄過很多次。」「你能確定殘卷裡那個人是記錄者，不是別的身分…？」「殘卷上是這樣記載的，不是我能確定的。」",
                    journal_title="接近也不能證明",
                    journal_body="老人說記載距離現在大約一千八百年。接近也不能證明殘卷裡的記錄者就是她的導師。最初作者不詳。",
                    requires=["ch022.heardScroll"],
                    sets=["ch022.heardYears"],
                    reveals=["fact.character.jessicaUnconfirmedStill"],
                ),
                hs(
                    "hotspot.ch022.jessicaName",
                    "殘卷上的名字",
                    "她仍緊緊握著月之石。過了很久，手指才鬆開一點。她慢慢抬起頭，聲音有些發緊。「那個記錄者…叫什麼名字喵？」老人看著她。「傑西卡。」",
                    journal_title="殘卷記載傑西卡",
                    journal_body="老人說殘卷裡那位記錄者叫傑西卡。是否即為她的導師，此刻仍不能證明。",
                    requires=["ch022.heardYears"],
                    sets=["ch022.heardJessica"],
                    reveals=["fact.character.jessicaNamedInScroll"],
                ),
            ],
            [
                act(
                    "action.ch022.finish",
                    "今夜先停在這裡",
                    "屋外不知何時落起細雨。她仍握著月之石。殘卷上的名字已經聽見。其餘的，還沒有答案。",
                    requires=["ch022.heardJessica"],
                    sets=["ch022.completed"],
                    completes=True,
                )
            ],
            records=["record.ch022.array"],
        ),
    ],
}

# Fix accidental syntax if any - ch022 unreadRubbing used sets[ which is invalid.
# Will be corrected below if the file fails to parse.

CH023 = {
    "id": "v1.script.ch023",
    "chapterId": "v1.ch023",
    "startSceneId": "scene.ch023.morningHouse",
    "locations": [
        {"id": "place.ch023.morningHouse", "arcId": "v1.arc.03", "displayName": "奧瑟維恩住處", "modernAffiliation": "弗里"},
        {"id": "place.ch023.streetWagon", "arcId": "v1.arc.03", "displayName": "主街貨車路口", "modernAffiliation": "弗里"},
        {"id": "place.ch023.guildHall", "arcId": "v1.arc.03", "displayName": "弗里冒險者公會大廳", "modernAffiliation": "弗里"},
        {"id": "place.ch023.guildBoard", "arcId": "v1.arc.03", "displayName": "公會告示木板", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch023.guildNotice",
            "placeId": "place.ch023.guildBoard",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "公會木板。圓形圖案。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["告示文字仍無法閱讀"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch023.morningHouse",
            "雨停後的住處",
            "place.ch023.morningHouse",
            [
                "雨在夜裡停了。窗縫透進淡光，木地板仍帶著潮氣。",
                "她蹲在牆角，逐條拉緊背包扣帶。灰白色蛋形物壓在最底下。她伸手按了一下，隔著布料沒有任何動靜。",
            ],
            [
                hs(
                    "hotspot.ch023.eggQuiet",
                    "再按一次蛋形物",
                    "灰白色蛋形物壓在背包最底下。她伸手按了一下，隔著布料沒有任何動靜。站在門邊，披風下緣繞過右臂，灰布又重新纏了一圈。",
                    journal_title="蛋形物仍無反應",
                    journal_body="清晨再按蛋形物，隔著布料沒有任何動靜。右手灰布重新纏過。",
                    sets=["ch023.eggQuiet"],
                ),
                hs(
                    "hotspot.ch023.namesGiven",
                    "互報姓名",
                    "老人伏在兩張殘拓前。她走到桌邊，指尖點向拓本邊緣的折角。「這裡…說不定也要轉…」話沒說完，她的手停在半空，又慢慢收了回去。老人沒有催她。「奧瑟維恩。」她愣了一下。「昨晚忘了說。我的名字。」她手按上衣領。「露露納德。」「希拉達。」奧瑟維恩放下探針。「這兩份拓本我還要看很久。空房給你們留著，什麼時候回來都行，不收錢。」「謝謝。」「我們需要工作。還有消息。」「那就去弗里公會。」「順著主街往東，門口立著盾牌木牌的那棟。」「你能替我們說話？」「公會裡的事，我幫不上忙。」",
                    journal_title="奧瑟維恩報上姓名",
                    journal_body="老人自報奧瑟維恩。她報露露納德，這邊報希拉達。公會的事他幫不上忙。空房不收錢。",
                    requires=["ch023.eggQuiet"],
                    sets=["ch023.namedAuth"],
                    reveals=["fact.character.autherveinNamed"],
                ),
            ],
            [
                act(
                    "action.ch023.toStreet",
                    "出門往主街",
                    "街上的石板還是濕的。兩人剛拐過第二個路口，前面的人群忽然停住了。",
                    requires=["ch023.namedAuth"],
                    sets=["ch023.leftHouse"],
                    next_scene="scene.ch023.streetWagon",
                )
            ],
        ),
        scene(
            "scene.ch023.streetWagon",
            "卡住的貨車",
            "place.ch023.streetWagon",
            [
                "一輛貨車斜卡在路中央。車輪陷進石縫，木箱歪斜，全靠繩子拉住。",
                "一個矮壯的身影指揮兩名搬運工把木箱往車廂另一側挪。",
            ],
            [
                hs(
                    "hotspot.ch023.dwarfSword",
                    "比人還高的重劍",
                    "那是個矮人。身高只到尋常成年人胸口，肩膀卻寬得幾乎擋住半條路。紅黑色重甲外罩著深色制式戰衣，胸前團徽被垂下的長鬍遮住大半。背上橫著一把重劍，比他整個人還高。「一、二——起！」輪子被撬出石縫。「慢慢過，先讓老人和孩子。」她停在原地，眼睛一直盯著那把劍。「好大的劍喵…比他本人還高…」「那個矮冬瓜叔叔，是怎麼拿的喵…？」",
                    journal_title="矮人與過高的重劍",
                    journal_body="路口有矮人指揮搬開貨車。他背負比自身更高的重劍。先讓老人和孩子通過。",
                    sets=["ch023.sawDwarf"],
                ),
                hs(
                    "hotspot.ch023.hideArm",
                    "把她拉到身後",
                    "一名搬運工扛著木箱從側面擠過來。左手扣住她的手腕，把她拉到身後。另一個挑貨的人從右側走近。側過身，右臂收向牆那一邊，披風垂下來遮住灰布。貨車旁，矮人的動作停了半拍。他的目光落在收攏的右臂上，很快又移開。「小姑娘，看劍可以。」「別站在貨車轉彎的地方。」「你聽見了喵…？」「我是矮人，不是聾子。」「劍比我高，是劍長，不是我矮。」「本姑娘知道了喵。」拉著她繼續往前，沒有回頭。",
                    journal_title="遮住右臂繼續走",
                    journal_body="把她拉到身後，右臂收向牆邊。矮人看過收攏的右臂，沒有追問。",
                    requires=["ch023.sawDwarf"],
                    sets=["ch023.hidArm"],
                    reveals=["fact.character.dwarfSawArm"],
                ),
            ],
            [
                act(
                    "action.ch023.toGuild",
                    "前往弗里公會",
                    "弗里冒險者公會的大門敞著。門檻上留著一排濕腳印。",
                    requires=["ch023.hidArm"],
                    sets=["ch023.reachedGuild"],
                    next_scene="scene.ch023.guildHall",
                )
            ],
        ),
        scene(
            "scene.ch023.guildHall",
            "冒險者公會大廳",
            "place.ch023.guildHall",
            [
                "左側是一整排木櫃檯。中間散著長桌和長凳。最遠的牆上釘著一整面木板。",
                "櫃檯上方掛著一排木牌，上面的字一個也不認得。",
            ],
            [
                hs(
                    "hotspot.ch023.wrongWindow",
                    "站錯窗口",
                    "她挑了人最少的一個窗口。窗後的人頭也沒抬。「回報還是交付？」「有委託書嗎。」「我們不是來交東西的。」對方朝另一側抬了抬下巴。「那你們站錯了。要申請的，去最左邊。」「最左邊在哪。」「牆邊，沒人排隊的那個。」她抬頭看向那排木牌：「全都長一樣喵。」",
                    journal_title="申請要去最左邊",
                    journal_body="誤站交付窗口。對方說要申請的去最左邊。櫃檯木牌仍讀不懂。",
                    sets=["ch023.wrongWindow"],
                ),
                hs(
                    "hotspot.ch023.needLetter",
                    "沒有推薦信不能受理",
                    "最左邊的窗口前沒有人排隊。「新申請？」「我們想知道，怎麼接委託。」「姓名、公會編號、推薦人。」「沒有編號，也沒有推薦人。」她往前湊了半步，說會修皮具、會縫帳篷。「這些不是申請要件。」「會做事，跟符合條件，是兩回事。」「要正式接委託，需要在冊冒險者的推薦信，或其他公會的轉籍文件。」「沒有這個，不能受理。」「現在不行。有推薦人之後再來。」她拉了拉袖口：「奧瑟維恩他…」「他說過，幫不上。」",
                    journal_title="公會要推薦信",
                    journal_body="沒有編號，也沒有推薦人。正式接委託需要推薦信或轉籍文件。現在不能受理。",
                    requires=["ch023.wrongWindow"],
                    sets=["ch023.refusedGuild"],
                    reveals=["fact.character.guildNeedsLetter"],
                ),
                hs(
                    "hotspot.ch023.escortTalk",
                    "護送缺守後車的人",
                    "長桌邊，一個背著長弓的女人喊還缺一個能守後車的。她拉著走過去。「請問，需要幫忙嗎喵？」女人打量兩人。「走過西線？接過護送？」「沒有。」「有委託經歷能證明嗎？」搖頭。她說會修補東西。女人說路上的帶子自己也會縫。「我們缺的是做過護送、不會丟下車追敵人的人。」「不是說你們做不了事。這趟，不能把後車交給新人。」「抱歉。」「知道了喵。」",
                    journal_title="後車不能交給新人",
                    journal_body="護送隊伍缺守後車的人。沒有護送經歷，不能把後車交給新人。",
                    requires=["ch023.refusedGuild"],
                    sets=["ch023.refusedEscort"],
                ),
                hs(
                    "hotspot.ch023.jobSplit",
                    "各管一段",
                    "握短戟的壯漢說自己是戰士，頂前面。披重甲的女人說自己是騎士，得護住車上的人。背長弓的女人說自己是遊俠，得探路、辨痕跡，不能同時守著後車。「大家都有武器，做的事卻不一樣喵…」「各管一段。」「原來她不是隨便趕我們走喵。」點了一下頭。「她缺的是能守車的人。」另一桌有人轉著細鐵絲要開鎖。抱法杖的女人說剛才試著辨認封印，精神力已經耗掉不少。白袍人說治療不是把手放上去就能一直做。傷者需要休息，他也一樣。「有人開門，有人解封，有人救人…不能互換喵。」",
                    journal_title="六職分工不能互換",
                    journal_body="大廳裡戰士、騎士、遊俠各管一段。開鎖、解封、治療也不能互換。施術與治療都耗精神力。",
                    requires=["ch023.refusedEscort"],
                    sets=["ch023.sawJobs"],
                    reveals=["fact.character.jobsCannotSwap"],
                ),
            ],
            [
                act(
                    "action.ch023.toBoard",
                    "走向最遠的木板",
                    "紙張層層疊疊，新的壓著舊的。她踮腳看告示角落相同的圓形圖案。",
                    requires=["ch023.sawJobs"],
                    sets=["ch023.approachedBoard"],
                    next_scene="scene.ch023.guildBoard",
                )
            ],
        ),
        scene(
            "scene.ch023.guildBoard",
            "公會告示木板",
            "place.ch023.guildBoard",
            [
                "她的手按上衣領。「這個圖案…南門那邊也有。」「記住了喵…可是上面的字，還是看不懂。」",
                "看著陌生的筆畫。「先記下。」",
            ],
            [
                hs(
                    "hotspot.ch023.recordNotice",
                    "先記下看不懂的告示",
                    "她踮腳，幾張告示角落都有相同的圓形圖案。上面的字還是看不懂。「先記下。」她點頭，卻沒有鬆開月之石。兩支隊伍爭論同一張告示。「報酬比上個月翻了一倍。」「翻一倍，是因為沒人敢接。」「路線圖只有一半，這價錢是在買命。」「同一張，兩種做法。」",
                    journal_title="告示先記下",
                    journal_body="公會告示有與南門相同的圓形圖案。文字仍看不懂。先記下。",
                    sets=["ch023.notedNotice"],
                    reveals=["fact.character.guildNoticeUnread"],
                ),
                hs(
                    "hotspot.ch023.eckhartName",
                    "矮人自報姓名",
                    "「那把劍喵…！」木板另一端，那名矮人正仰頭讀告示。「又是你們。」「剛才的…是剛才的叔叔喵。」「艾卡爾特。」矮人答得很乾脆。「露露納德。」「。。。」沒有報出姓名。艾卡爾特朝告示抬了抬下巴。「東坡深處，三天來回。」「這種寫法，等於沒寫。」「你要接？」「我是替隊裡來看條件的。路線圖只有一半的，我不替人拿主意。」「你們想接，先問清楚路線。」",
                    journal_title="艾卡爾特報名",
                    journal_body="矮人自報艾卡爾特。她報露露納德。這邊沒有報出姓名。路線圖只有一半，他不替人拿主意。",
                    requires=["ch023.notedNotice"],
                    sets=["ch023.metEckhart"],
                    reveals=["fact.character.eckhartNamed"],
                ),
                hs(
                    "hotspot.ch023.ironBeastTalk",
                    "鐵基獸目擊對不上",
                    "長凳那一側，剛回來的人說前天在瓦爾贊防禦系統外圍看見那頭鐵基獸在跑。另一人說昨天才從那邊回來，東側中午看見的那頭站了一整個下午沒動。「時間不同，位置也不同。誰敢說是同一頭？」一名老冒險者低聲說這樣子倒像百年暴走前的記載。「一頭亂跑就叫百年暴走？」「我沒說現在就是。」「只是以前也有人覺得不用怕。」轉身。「走。」「今天真的接不到委託了喵…」",
                    journal_title="目擊時地對不上",
                    journal_body="鐵基獸目擊的時間與位置對不上。有人提到百年暴走前的記載，但沒有說現在就是。",
                    requires=["ch023.metEckhart"],
                    sets=["ch023.heardSightings"],
                    reveals=["fact.character.sightingsDiffer"],
                ),
                hs(
                    "hotspot.ch023.noticeUpdate",
                    "新告示釘上木板",
                    "門口一個穿深色外衣的人快步進來，手裡捏著一張墨跡還沒乾透的紙。舊告示被取下。新紙釘上木板。一下。兩下。最前面的人讀完，手停在半空。「範圍變了！」「不是只有深處？」「外圍也算進去了？」剛才放下行囊的隊伍擠到木板前。「我們走的就是外面那條路。」「外面那條路，也不能走了。」艾卡爾特看完告示，轉身快步離開。她踮起腳，只看得見滿牆的字。「寫了什麼喵…？」沒有回答。目光穿過人群，停在最先讀完告示的人臉上。",
                    journal_title="異常範圍擴到外圍",
                    journal_body="新告示釘上木板。旁人說範圍變了，外圍也算進去。告示文字仍讀不懂。",
                    requires=["ch023.heardSightings"],
                    sets=["ch023.sawUpdate"],
                    reveals=["fact.character.bountyRangeExpanded"],
                ),
            ],
            [
                act(
                    "action.ch023.finish",
                    "離開公會",
                    "今天接不到委託。新告示已經換上。木板上的字仍然無法閱讀。",
                    requires=["ch023.sawUpdate"],
                    sets=["ch023.completed"],
                    completes=True,
                )
            ],
            records=["record.ch023.guildNotice"],
        ),
    ],
}

CH024 = {
    "id": "v1.script.ch024",
    "chapterId": "v1.ch024",
    "startSceneId": "scene.ch024.leaveGuild",
    "locations": [
        {"id": "place.ch024.valzanStreet", "arcId": "v1.arc.03", "displayName": "瓦爾贊街道", "modernAffiliation": "弗里"},
        {"id": "place.ch024.dinner", "arcId": "v1.arc.03", "displayName": "奧瑟維恩住處餐桌", "modernAffiliation": "弗里"},
        {"id": "place.ch024.wolfYard", "arcId": "v1.arc.03", "displayName": "雷狼駐地外院", "modernAffiliation": "弗里"},
        {"id": "place.ch024.canalAlley", "arcId": "v1.arc.03", "displayName": "水渠邊窄巷", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch024.nodeChart",
            "placeId": "place.ch024.dinner",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "節點圖。導槽方向。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["導師記憶中間少了什麼，想不起來"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch024.leaveGuild",
            "公會門外",
            "place.ch024.valzanStreet",
            [
                "走出冒險者公會時，午後的光仍照在門前的石階上。",
                "「現在回去喵…？」看了看天色。「還早。我們四處走走。」",
            ],
            [
                hs(
                    "hotspot.ch024.walkCity",
                    "在城裡走走",
                    "她一會兒留意門口掛著的奇形招牌，一會兒湊近櫥窗裡的小物件。走過一間點心鋪，她停在櫥窗前：「這家本姑娘記住了喵！」「路也記住了？」她看看身後兩條相接的街道，抬手指向其中一邊，猶豫片刻，又換了方向。「下次你再帶我來！」",
                    journal_title="點心鋪記住了，路還沒",
                    journal_body="她記住一間點心鋪。相接的街道她還分不清方向。",
                    sets=["ch024.walked"],
                ),
                hs(
                    "hotspot.ch024.templeFar",
                    "暮色裡的曙光神庭",
                    "經過街口時，屋脊間露出一小片灰白的天空。更遠處，曙光神庭依舊懸在高空，淡金色的輪廓隱約浮在暮色裡。路上又聽見幾個人談起東坡。新換的懸賞似乎傳得很快。",
                    journal_title="神庭仍懸在高空",
                    journal_body="街口遠望曙光神庭。淡金色輪廓隱約浮在暮色裡。東坡的新懸賞傳得很快。",
                    requires=["ch024.walked"],
                    sets=["ch024.sawTemple"],
                    reveals=["fact.character.templeAtDusk"],
                ),
            ],
            [
                act(
                    "action.ch024.toDinner",
                    "回到住處晚餐",
                    "直到走進巷子，她才忽然停下腳步。「好香喵…」窗內透出溫暖的燈光。",
                    requires=["ch024.sawTemple"],
                    sets=["ch024.returnedHouse"],
                    next_scene="scene.ch024.dinner",
                )
            ],
        ),
        scene(
            "scene.ch024.dinner",
            "住處晚餐與殘拓",
            "place.ch024.dinner",
            [
                "奧瑟維恩正將一鍋燉肉從火爐旁移開。桌上已有切好的麵包、乾酪與幾只餐盤。",
                "她先把背包放到客房裡。灰白色的蛋形物仍安靜地待在背包中，沒有任何動靜。",
            ],
            [
                hs(
                    "hotspot.ch024.dinnerTalk",
                    "公會要推薦信",
                    "重新整理覆在右臂上的布料，確認灰布仍遮住那兩根銀白色的手指，才走到桌旁。「公會那邊怎麼樣？」「要推薦信。」左手接過餐具。「或者其他公會的轉籍文件喵…我們兩樣都沒有。」「那你們打算怎麼辦？」「不知道。」「新告示說異常範圍被調整到什麼外圍。」「應該是瓦爾贊東區的裂痕關外圍。」「嗯。」",
                    journal_title="兩樣文件都沒有",
                    journal_body="公會要推薦信或轉籍文件，兩樣都沒有。新告示的外圍，奧瑟維恩說應是裂痕關外圍。",
                    sets=["ch024.toldGuild"],
                    reveals=["fact.character.noLetterNoTransfer"],
                ),
                hs(
                    "hotspot.ch024.nodeTurn",
                    "導槽為何轉向側面",
                    "晚餐後，奧瑟維恩取來兩份古陣殘拓。「昨天妳提到的那一處，我重新驗證過了。」他將其中一枚節點轉了半圈。「確實能夠接上。」「後世仿製的陣式，大多將這類導槽朝向中心。妳為什麼認為它應該轉向側面？」「因為這座陣不是把力量全部收進中心的喵。」「這裡有入口，也有出口。」「如果前一段也有缺失呢？」「那就不能直接相信這個方向了喵。」「找其他還完整的地方。先確定哪一段沒有錯，再往前面推。」「導師以前教過我，整理資料也是這樣。不能因為兩塊碎片看起來接得上，就當作它們原本在一起。」",
                    journal_title="碎片接得上也不等於原本在一起",
                    journal_body="她說這座陣有入口也有出口，導槽不該全部朝向中心。碎片看起來接得上，也不能當作原本在一起。",
                    requires=["ch024.toldGuild"],
                    sets=["ch024.explainedNode"],
                ),
                hs(
                    "hotspot.ch024.recordChart",
                    "月之石記下節點圖",
                    "她取出月之石，將桌上的節點圖記錄下來。淡藍色的晶石在她掌心浮起細微光澤，很快又恢復平靜。",
                    journal_title="節點圖已記下",
                    journal_body="她以月之石記錄節點圖。晶石浮起細微光澤，很快恢復平靜。",
                    requires=["ch024.explainedNode"],
                    sets=["ch024.recordedChart"],
                    reveals=["fact.character.nodeChartRecorded"],
                ),
                hs(
                    "hotspot.ch024.askJessica",
                    "傑西卡是否就是導師",
                    "「昨晚殘卷裡，支援隊有一名記錄者。」「傑西卡。」她的手指忽然停住。「有沒有可能，傑西卡就是妳的導師？」她沒有回答。過了好一會兒，才低聲重複。「傑西卡…」奧瑟維恩說目前能確認的，只有第七文明末期的支援隊中，確實存在一位叫傑西卡的記錄者。「但關於她的來歷，以及是否曾有隨從或學徒，都找不到完整的記載。」她抬起左手停在殘陣旁，右手移向攤開的記錄。「我記得導師教過的東西…都在這裡。」「可是無法把它連繫到一起。」「中間好像少了什麼…」「妳最後一次見到導師，是什麼時候？」她的耳朵微微垂下。「送資料的時候。」「送去哪裡…？」「我…」她閉上眼睛。「想不起來。」「本姑娘真的想不起來。」「別問了。」",
                    journal_title="想不起最後一次見面",
                    journal_body="問傑西卡是否就是她的導師。她沒有回答。來歷與學徒記載不完整。最後一次見面是送資料，送去哪裡想不起來。",
                    requires=["ch024.recordedChart"],
                    sets=["ch024.askedJessica"],
                    reveals=["fact.character.mentorMemoryGap"],
                ),
                hs(
                    "hotspot.ch024.thunderWolf",
                    "雷狼不照公會規矩",
                    "「公會暫時走不通。」「那倒不一定非得從公會找起。」「瓦爾贊有一支歷史很久的傭兵團，叫雷狼。」「雷狼喵…？」「這是一個獨立登記的民間傭兵組織。」「雷狼團平時承接委託，也參與裂痕關的契約協防。」「也需要推薦信？」「他們不照公會那套規矩。」「但怎麼收人，我並不清楚。我跟他們沒有可以替陌生人作保的交情。」「在哪裡？」「明早我再告訴你們駐地在哪裡。」「你們今天在公會，有沒有遇見一名矮人騎士？」「有喵！！」「艾卡爾特。」「那就對了，他也是雷狼團的人。」「原來矮冬瓜叔叔是雷狼團的喵！」「明天去。」「本姑娘也去喵。」",
                    journal_title="雷狼不照公會收人",
                    journal_body="奧瑟維恩提到雷狼傭兵團。他們不照公會推薦制度收人，但他不清楚細節，也不能作保。艾卡爾特是雷狼團的人。",
                    requires=["ch024.askedJessica"],
                    sets=["ch024.heardWolves"],
                    reveals=["fact.character.thunderWolfNamed"],
                ),
            ],
            [
                act(
                    "action.ch024.toMorning",
                    "等到翌日清晨",
                    "一夜過去。翌日清晨，瓦爾贊的街道仍帶著夜間留下的濕氣。",
                    requires=["ch024.heardWolves"],
                    sets=["ch024.nextMorning"],
                    next_scene="scene.ch024.morningRoad",
                )
            ],
            records=["record.ch024.nodeChart"],
        ),
        scene(
            "scene.ch024.morningRoad",
            "前往雷狼駐地",
            "place.ch024.valzanStreet",
            [
                "她在出門前，重新替右手檢查了灰布。",
                "奧瑟維恩已經等在門旁，說明水渠、鐘樓、石牆與狼牙徽記。",
            ],
            [
                hs(
                    "hotspot.ch024.rewrap",
                    "重新纏緊灰布",
                    "她將有些鬆動的部分拆開，避開指節重新纏緊，再把末端固定在腕側。「動一下喵。」依次屈起食指與中指。「可以。」「這樣就不容易露出來了。」她確認右臂被遮得妥當，才背起背包。",
                    journal_title="灰布重新纏緊",
                    journal_body="出門前重新纏緊右手灰布。屈指後仍遮得妥當。",
                    sets=["ch024.rewrapped"],
                    erosion="ch24.rewrapCloth",
                ),
                hs(
                    "hotspot.ch024.directions",
                    "記住駐地方向",
                    "「出了巷子往右，沿水渠走到第三個路口。再往前會看見一座頂部殘缺的鐘樓，從那裡轉向西側的石牆。」「然後呢？」「雷狼團的駐地就在那附近。牆上有一枚很大的狼牙徽記，不難認。」她扳著手指數過去。「水渠、鐘樓、石牆、狼牙喵！」「回來的時候，鍋裡會有東西。」「知道了喵！」",
                    journal_title="水渠、鐘樓、石牆、狼牙",
                    journal_body="奧瑟維恩指出雷狼駐地：沿水渠到第三個路口，見殘缺鐘樓後轉向西側石牆。牆上有狼牙徽記。",
                    requires=["ch024.rewrapped"],
                    sets=["ch024.gotDirections"],
                ),
                hs(
                    "hotspot.ch024.escortPrice",
                    "護送漲到六十吉爾",
                    "幾名商人討論護送價格。「以前二十吉爾就有人接的護送，現在開到六十都找不著隊伍。」「誰敢去？最新那張懸賞連外圍都算進去了。」走到街道另一端時，她注意到一張帶紅色邊框的告示。上面畫著人形輪廓，其中一條手臂被大片深色陰影覆蓋。她的耳朵慢慢垂下。視線落在披風下的右臂上。",
                    journal_title="護送開到六十吉爾",
                    journal_body="商人說護送從二十吉爾漲到六十仍找不著隊伍。紅框告示畫著被陰影覆蓋的手臂。",
                    requires=["ch024.gotDirections"],
                    sets=["ch024.heardEscort"],
                    reveals=["fact.character.escortSixty"],
                ),
                hs(
                    "hotspot.ch024.wolfBadge",
                    "石牆上的狼牙徽記",
                    "深色石牆上那枚巨大的銀灰色狼牙徽記映入眼簾，下方的大門敞開著。走進大門，先觀察了一圈。外側院落相當寬闊。更深處是一道通往內院的拱門。",
                    journal_title="抵達雷狼駐地",
                    journal_body="石牆上有巨大的銀灰狼牙徽記。駐地大門敞開。",
                    requires=["ch024.heardEscort"],
                    sets=["ch024.arrivedYard"],
                ),
            ],
            [
                act(
                    "action.ch024.toYard",
                    "進入外院接洽",
                    "來到接洽處。「我們想找一支隊伍同行。」「有介紹人嗎？」「沒有。」「以前的委託紀錄呢？」「也沒有。」「那得先確認你們的情況。等一下吧。」兩人被安排在訪客區等候。",
                    requires=["ch024.arrivedYard"],
                    sets=["ch024.waited"],
                    next_scene="scene.ch024.wolfYard",
                )
            ],
        ),
        scene(
            "scene.ch024.wolfYard",
            "雷狼駐地外院",
            "place.ch024.wolfYard",
            [
                "右側車道盡頭停著一輛外來貨車。幾名承運人正與雷狼團員爭執。",
                "她忽然看見一個熟悉的矮壯身影從內院走出來。",
            ],
            [
                hs(
                    "hotspot.ch024.thirdMeet",
                    "第三次遇見艾卡爾特",
                    "「矮冬瓜叔叔喵！」矮人腳步一頓。「怎麼又是你們？」「我們又見面了喵！」「第三次了。」「你們怎麼找到這裡的？」「奧瑟維恩介紹的。」將公會受阻、尋找同行隊伍的事情簡單說明。「想進雷狼團，可不是找到駐地就行。」「知道。」「那你們還來？」「想試試。」「倒是乾脆。」提起昨日公會裡的東坡情報。「一份目擊說，傍晚看見鐵基獸往西移動。另一份卻說，中午牠還在東坡。兩邊的時間和位置，至少得再對一遍。」「至少你還知道不能把傳聞當成事實。」「不過，看得仔細不等於有能力出任務。」「明白。」艾卡爾特伸出右手。以左手與他相握。矮人的目光在始終藏於披風下的右臂上停了一瞬。「左撇子？」「嗯。」",
                    journal_title="第三次見面，左手相握",
                    journal_body="在駐地第三次遇見艾卡爾特。說明公會受阻。以左手握手。入團不是找到駐地就行。",
                    sets=["ch024.metThird"],
                    reveals=["fact.character.eckhartThirdMeet"],
                ),
                hs(
                    "hotspot.ch024.saveWorker",
                    "拉開雜役",
                    "車道方向突然傳來怒吼。車夫將楔木抽了出來。上層木箱向內側滑去。一名雜役正背對著木箱，彎腰拾取掉落的繩頭。「後面！」從車尾跨進內側通道，左手抓住雜役肩後的衣料，將人猛地拉向廊道。轉身，右手本能地伸向箱體。灰布覆住的手指抵上木板。下一瞬，指根深處突然傳來一陣灼痛。一道細窄的赤紅光芒從食指位置穿過灰布，射向木箱內側的鐵製護角。護角邊緣悄然缺了一小塊。咬緊牙關，勉強阻住木箱繼續滑落。「固定繩！」幾名團員抓住鬆脫的繩索。木箱終於重新穩住。收回右手，披風再次垂落，但指尖的灰布已然碎裂。",
                    journal_title="救人時亮起赤光",
                    journal_body="左手拉開雜役。右手抵住木箱時，赤紅細光穿過灰布。護角缺了一小塊。指尖灰布碎裂。不知其原理。",
                    requires=["ch024.metThird"],
                    sets=["ch024.savedWorker"],
                    erosion="ch24.redLight",
                    reveals=["fact.character.redLightRescue"],
                ),
                hs(
                    "hotspot.ch024.afterSave",
                    "救人歸救人",
                    "被救下的雜役坐在石階旁：「謝、謝謝…」「嗯。」艾卡爾特檢查完固定裝置。「反應挺快。」沒有回答。「謝了。」他拍了拍左肩。「不過，救人歸救人，入團的事還是得照規矩來。」「明白。」「今天這裡夠亂了。你們先回去，下午再來也行。」點頭。她走到身旁。「受傷了喵？」「沒有。」她不太放心地看了一會兒，最後還是沒有在眾人面前掀開布料。離開駐地時，她悄悄換到右側，一隻手輕輕拉住披風下緣。「看路喵…」",
                    journal_title="下午再來，仍未入團",
                    journal_body="艾卡爾特道謝，但救人不能代替入團規矩。先回去，下午再來。沒有在眾人面前掀開布料。",
                    requires=["ch024.savedWorker"],
                    sets=["ch024.leftYard"],
                    reveals=["fact.character.rescueNotJoin"],
                ),
            ],
            [
                act(
                    "action.ch024.finish",
                    "先離開駐地",
                    "外院的喧鬧漸漸留在身後。右手仍藏在披風下。下午是否再來，已經答應。",
                    requires=["ch024.leftYard"],
                    sets=["ch024.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH025 = {
    "id": "v1.script.ch025",
    "chapterId": "v1.ch025",
    "startSceneId": "scene.ch025.canalAlley",
    "locations": [
        {"id": "place.ch025.canalAlley", "arcId": "v1.arc.03", "displayName": "水渠邊窄巷", "modernAffiliation": "弗里"},
        {"id": "place.ch025.oldGoods", "arcId": "v1.arc.03", "displayName": "收舊貨攤與拍賣場外", "modernAffiliation": "弗里"},
        {"id": "place.ch025.wolfYard", "arcId": "v1.arc.03", "displayName": "雷狼駐地外院", "modernAffiliation": "弗里"},
    ],
    "items": [MOON, EGG, PACK, CLOTH],
    "records": [
        {
            "id": "record.ch025.dutyBoard",
            "placeId": "place.ch025.wolfYard",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "輪值牌。東坡哨位空格。", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["失蹤者姓名尚未在此寫出"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch025.canalAlley",
            "水渠邊窄巷",
            "place.ch025.canalAlley",
            [
                "她忽然停下腳步，一把拉住左袖。「讓我看。」「沒事。」「從上午起，你的右手一次都沒有從披風底下出來。」",
                "「不是問你有沒有事…是讓我看。」",
            ],
            [
                hs(
                    "hotspot.ch025.showHand",
                    "讓她看右手",
                    "把右手從披風下伸出來，掌心向上。灰布從腕側纏到指根都還完整，指尖那一圈卻只剩幾縷焦捲的線頭。露出來的兩根手指泛著銀白的金屬光澤。她用指背貼了一下指腹。「還是溫的。」「痛嗎？」「現在不痛。」「剛才呢？」「有。一下。」她從背包抽出備用布條，折成雙層，從指根開始一圈一圈壓緊。布條只夠纏兩圈。打完最後一個結，她才抬頭。「下次要先跟本姑娘說喵。」「嗯。」",
                    journal_title="指尖灰布已經焦捲",
                    journal_body="右手兩指仍是銀白金屬。指尖灰布只剩焦捲線頭。她用僅剩的布條重新纏上。",
                    sets=["ch025.shownHand"],
                    erosion="ch25.rewrapFingers",
                    reveals=["fact.character.fingersStillMetal"],
                ),
                hs(
                    "hotspot.ch025.afternoonPlan",
                    "下午再去駐地",
                    "「那個矮冬瓜大叔說，叫我們下午再去喵。」「去。」「他又沒說要收我們喵。」「沒說。」「可是他們今天看起來忙得要命。我們去了，是不是更添麻煩喵？」「是。」「你每次都回答得這麼乾脆喵。」「找隊伍。」「也是。公會走不通，奧瑟爺爺說的就只有這一條。」「可是現在還早，布條也只夠撐到晚上。本姑娘要先買新的。」「好。」「還要棉線、軟皮，要結實的。」她摸向腰間的小袋，只摸到備用針線和一枚拆下的舊銅扣。兩人身上沒有能拿去付錢的吉爾。「……先看看有沒有便宜的喵。」沒有拆穿她。",
                    journal_title="沒有吉爾可買布",
                    journal_body="下午再去雷狼駐地。要買布條與棉線，身上沒有吉爾。腰袋裡只有舊銅扣。",
                    requires=["ch025.shownHand"],
                    sets=["ch025.needCloth"],
                    reveals=["fact.character.noGilForCloth"],
                ),
            ],
            [
                act(
                    "action.ch025.toMarket",
                    "沿水渠往下走",
                    "沿水渠往下走，街面漸漸寬了。賣旅行用品的攤子一家挨著一家。",
                    requires=["ch025.needCloth"],
                    sets=["ch025.wentMarket"],
                    next_scene="scene.ch025.oldGoods",
                )
            ],
        ),
        scene(
            "scene.ch025.oldGoods",
            "舊貨攤與天平門",
            "place.ch025.oldGoods",
            [
                "木牌上寫著「收舊貨」，字被雨水洗得發白。攤邊的籮筐裡，鐵製小物互相壓著。",
                "再往下，街面忽然開闊成一小片廣場。正對面的石造建築門楣上嵌著一桿黃銅天平。",
            ],
            [
                hs(
                    "hotspot.ch025.ironClasp",
                    "舊鐵扣估兩吉爾",
                    "一個老婦人把一枚鐵扣放上攤桌。攤主拿起鐵扣，在掌心掂了一下，用指甲彈了彈邊緣。「舊貨。熔了不值錢，留著扣袋子還行。」「兩吉爾。」老婦人又掏出一枚缺了三齒的小銅輪。攤主看了很久。「缺了三齒。我只給廢銅的價，不騙妳。」她本想指向旁邊的布料，目光卻在秤上停住。摸了摸空空的腰袋，搖頭。「今天沒有喵。」「那就先看。等妳有東西想換成錢，給妳優惠。」舊銅扣沒有出手。",
                    journal_title="鐵扣估價兩吉爾",
                    journal_body="攤主給舊鐵扣估兩吉爾。身上沒有東西要出手。舊銅扣仍留在腰袋。",
                    sets=["ch025.sawClasp"],
                    reveals=["fact.character.claspTwoGil"],
                ),
                hs(
                    "hotspot.ch025.auctionWatch",
                    "門楣上的黃銅天平",
                    "階前聚了十幾個人。門裡傳出一聲短促的槌響。有人將鐵架上一塊木牌翻了面，露出新寫的數字。她回頭看了一眼。「那些數字是價錢喵？」「像價錢。」「進去的東西，會被很多人搶喵？」「看人數，是。」沒有停步。她又回頭看了兩次，才快步跟上。走出廣場前，又聽見第二記槌聲。那些數字仍無法讀成完整的當代文字。",
                    journal_title="天平門內有槌聲",
                    journal_body="廣場石造建築門楣嵌著黃銅天平。木牌上的數字像價錢。沒有進去。",
                    requires=["ch025.sawClasp"],
                    sets=["ch025.sawAuction"],
                    reveals=["fact.character.auctionWatched"],
                ),
            ],
            [
                act(
                    "action.ch025.toYard",
                    "午後回到雷狼駐地",
                    "日影已經縮到屋簷下。回到雷狼駐地時，外院的影子已經斜到了牆根。",
                    requires=["ch025.sawAuction"],
                    sets=["ch025.returnedYard"],
                    next_scene="scene.ch025.wolfYard",
                )
            ],
        ),
        scene(
            "scene.ch025.wolfYard",
            "雷狼駐地外院",
            "place.ch025.wolfYard",
            [
                "倉棚前，一個灰耳朵的女人正和一名團員對點貨箱。她肩上別著一枚銀灰色的狼牙。",
                "艾卡爾特已經在登記側的長桌邊等著，面前攤著一本名冊。",
            ],
            [
                hs(
                    "hotspot.ch025.grayEarAgain",
                    "再遇灰耳女人",
                    "「酒館的灰耳朵姐姐喵！」女人抬眼，朝這邊點了點頭。「怎麼？又想起自己是哪一支了？」「才沒有喵！」她瞧了瞧女人的灰耳，又回頭摸自己的棕色耳尖。「妳在酒館為什麼那樣問本姑娘？」女人說見過耳色差不多、說話卻完全不一樣的獸靈。她的視線掠過腰帶上的刺繡。「上回是看妳的衣服眼熟，想問問來處。可這針路我認不準，不會亂說是哪家的。」她低頭捻著繡線。「那…本姑娘想起來以後，再告訴妳喵。」「好啊。」「先忙我的，艾卡爾特在那邊。」",
                    journal_title="繡紋來處仍認不準",
                    journal_body="再遇灰耳女人。她說腰帶針路認不準，不會亂說是哪一支。想起來以後再告訴她。",
                    sets=["ch025.metGrayEar"],
                    reveals=["fact.character.embroideryUnknown"],
                ),
                hs(
                    "hotspot.ch025.register",
                    "訪客登記姓名",
                    "「還真來了。」他把名冊轉過來。外側那本翻到空白頁，把筆推向兩人。「把名字留下，其他的，另算。」用左手握筆，懸在桌前，許久未動。「寫啊！」「不會。」艾卡爾特拿回筆。「名字？」「希拉達。」隨後轉頭看著她。她擠出一個笑容。「露露納德。」艾卡爾特寫完。「先說清楚，雷狼不是找到駐地就能進。」「也不是我一個人說了算。團裡的規矩，先登記，講明你們加入的理由。再跟著跑一趟短差，看手腳，也看聽不聽令。」「明白。」「要等多久喵？」「看人手。」",
                    journal_title="登記為訪客",
                    journal_body="不會寫當代文字。報出希拉達與露露納德。先登記，再跑短差。此刻仍是訪客。",
                    requires=["ch025.metGrayEar"],
                    sets=["ch025.registered"],
                    reveals=["fact.character.visitorRegistered"],
                ),
                hs(
                    "hotspot.ch025.ginardoAsk",
                    "團長詢問能做什麼",
                    "內院拱門裡走出一個高個子的男人。銀灰短髮，膚色偏深，臉上有幾道細小的舊傷。「團長。」「嗯。」「團、團長喵？」「吉納爾多，叫名字就行。」「艾卡爾特說，你們想找隊伍？」「嗯。」「妳也是？」「本姑娘…」「我們沒錢。」「能做什麼？」「縫補、修皮具、讀一點古代文字喵。」轉向這邊。「你呢？」「沒錢。」「我問的是你能做什麼。」看了一眼倉棚和輪值牌。「搬貨。」他的目光在始終藏著的右臂上停了一瞬。「上午那只箱子，我看過了。」「護角碎了。碎之前，好像亮過一下，紅色的。」艾卡爾特皺起眉。「紅光？」「不知道。」她的耳朵猛地壓平。「紅、紅光？哪有什麼紅光喵！」「那是太陽反光喵！」看著吉納爾多，一動也沒有動。吉納爾多合上文件。「是嗎。」「那大概是我看花了。」",
                    journal_title="吉納爾多提起紅光",
                    journal_body="團長吉納爾多詢問能做什麼。他提起護角碎前好像亮過紅光。這邊說不知道。她說是太陽反光。他說大概看花了。",
                    requires=["ch025.registered"],
                    sets=["ch025.metGinardo"],
                    reveals=["fact.character.ginardoAskedLight"],
                ),
                hs(
                    "hotspot.ch025.dutyBoard",
                    "輪值牌上的空格",
                    "「說正事。這是今天的牌。」桌角壓著一張街口告示的抄件。他把紙翻到背面。「補哨的人從哪裡來？」「團裡。」「護送也是團裡？」「同一批人。」「一班幾個人？」「平時八個。現在剩五個。」「少的三個呢？」「兩個在護送的路上，一個傷了，躺在後院。」艾卡爾特說商隊這個月已經有兩隊回報少了人。「所以貨車要等到傍晚。」「你們也一樣。」「名冊留下。班排開了後，再談。」",
                    journal_title="一班現在剩五人",
                    journal_body="輪值牌上東坡哨位空著。一班平時八人，現在剩五人。名冊留下，班排開了再談。仍未入團。",
                    requires=["ch025.metGinardo"],
                    sets=["ch025.sawBoard"],
                    reveals=["fact.character.stillVisitors"],
                ),
                hs(
                    "hotspot.ch025.missingNews",
                    "哨站回報失蹤",
                    "外院裡有一處忽然安靜了。一名穿守軍皮甲的傳令兵穿過外院，靴上帶著關隘的灰土。他手裡拿著一塊封了蠟的回報牌。「雷狼，哨站的回報。」吉納爾多接過牌子，拇指按破封蠟。視線落到牌面，在某一行停住。艾卡爾特看著他。「怎麼了？」吉納爾多沒有回答。傳令兵嚥了一口唾沫。「又有人失蹤了…這次是雷狼傭兵團的人。」",
                    journal_title="雷狼的人失蹤",
                    journal_body="守軍傳來哨站回報。又有人失蹤，這次是雷狼傭兵團的人。姓名沒有在此寫出。",
                    requires=["ch025.sawBoard"],
                    sets=["ch025.heardMissing"],
                    reveals=["fact.character.wolfMemberMissing"],
                ),
            ],
            [
                act(
                    "action.ch025.finish",
                    "第一大章探索暫告段落",
                    "名冊已經留下。兩人仍是待考察的訪客。哨站的回報停在失蹤二字上。其後的事，還沒有寫到這裡。",
                    requires=["ch025.heardMissing"],
                    sets=["ch025.completed", "section.exploration.complete"],
                    completes=True,
                )
            ],
            records=["record.ch025.dutyBoard"],
        ),
    ],
}


def main() -> None:
    write("ch021.json", CH021)
    write("ch022.json", CH022)
    write("ch023.json", CH023)
    write("ch024.json", CH024)
    write("ch025.json", CH025)


if __name__ == "__main__":
    main()
