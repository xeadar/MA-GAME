#!/usr/bin/env python3
"""產生 Ch.02～Ch.05 可玩劇本。文案依底稿，不補完缺失，不寫入作者層。"""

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


CH002 = {
    "id": "v1.script.ch002",
    "chapterId": "v1.ch002",
    "startSceneId": "scene.ch002.dust",
    "locations": [
        {"id": "place.ch002.crystalCave", "arcId": "v1.arc.01", "displayName": "鏡壁後的晶窟", "modernAffiliation": None},
        {"id": "place.ch002.caveMouth", "arcId": "v1.arc.01", "displayName": "鏡壁洞窟出口", "modernAffiliation": None},
    ],
    "items": [
        {"id": "item.moonStone", "playerVisibleName": "淡藍色晶石吊墜", "trueCategory": None, "authorOnly": False}
    ],
    "records": [
        {
            "id": "record.ch002.moonStone.sample",
            "placeId": "place.ch002.crystalCave",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "月之石…", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["後半句缺失"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch002.dust",
            "崩塌之後",
            "place.ch002.crystalCave",
            [
                "漫天煙塵久久未散。",
                "原本矗立在眼前的那些鏡面，此時已經崩塌了大半。無數銀白色碎片散落滿地，在塵埃中反射著微光。",
                "寒意再度從右手食指處炸開。銀白色關節的縫隙間，幾縷赤紅微光正隨著心跳忽明忽暗。",
            ],
            [
                hs(
                    "hotspot.ch002.finger",
                    "右手食指",
                    "銀白色關節依次收攏，動作沒有半分遲滯。它不像套在手指外側的異物，可那份滲入骨髓的冰冷，又與血肉毫無相似。",
                    journal_title="右手食指",
                    journal_body="崩塌之後，右手食指仍是銀白結構。關節縫隙裡有赤紅微光。",
                    sets=["ch002.checkedFinger"],
                ),
                hs(
                    "hotspot.ch002.cry",
                    "求救聲",
                    "崩塌的鏡壁深處，再度傳來微弱的求救聲。「嗚嗚…救命…！」聲音很輕，帶著被掩埋在碎石之下的沉悶。",
                    journal_title="鏡壁深處的求救聲",
                    journal_body="鏡壁崩塌後，深處再度傳來求救聲。",
                    sets=["ch002.heardCry"],
                ),
            ],
            [
                act(
                    "action.ch002.enterCave",
                    "循聲深入",
                    "循著那縷細微的聲線，一步步向鏡面塌陷後的深處走去。內部裸露出大量半透明的巨大結晶體。淡藍色的微光在晶體內部如水波般緩緩流轉。",
                    requires=["ch002.heardCry"],
                    sets=["ch002.enteredCave"],
                    next_scene="scene.ch002.cave",
                )
            ],
        ),
        scene(
            "scene.ch002.cave",
            "晶窟",
            "place.ch002.crystalCave",
            [
                "越往深處前進，那道呼喊便越發清晰。",
                "「救命啊喵…還有人活著喵…？」",
                "洞窟中央，一根數丈高的巨型晶柱向一側斜立著。淡藍色晶光深處，困著一道嬌小的身影。",
            ],
            [
                hs(
                    "hotspot.ch002.girl",
                    "晶柱中的少女",
                    "那是一名長著棕色貓耳的少女。她幾乎把整張臉貼在內壁上，雙手攏在嘴邊。一條毛茸茸的尾巴正焦躁地拍打著身後的晶面。翠綠色眼眸亮起：「活人…真的有活人啊喵…！太好了…快救我出去…！」",
                    journal_title="晶柱中的少女",
                    journal_body="晶柱裡困著一名長著棕色貓耳的少女。她呼喊求救。姓名此時尚未得知。",
                    sets=["ch002.sawGirl"],
                    reveals=["fact.character.girlInCrystal"],
                ),
                hs(
                    "hotspot.ch002.pillar",
                    "巨型晶柱",
                    "蒼藍的眼眸先從少女身上移向晶柱底部，又沿著晶面一路掃到洞頂。沒有鎖鏈，沒有門，也找不到可以開啟的缺口。",
                    journal_title="晶柱",
                    journal_body="晶柱沒有鎖鏈，沒有門，也找不到可以開啟的缺口。",
                    requires=["ch002.sawGirl"],
                    sets=["ch002.checkedPillar"],
                ),
            ],
            [
                act(
                    "action.ch002.askHow",
                    "詢問怎麼救",
                    "「怎麼救？」少女說：「你問我喵…？被關在裡面的可是我！總之…總之你先把這層水晶打碎。」",
                    requires=["ch002.checkedPillar"],
                    sets=["ch002.askedHow"],
                    next_scene="scene.ch002.rescue",
                )
            ],
            records=["record.ch002.moonStone.sample"],
        ),
        scene(
            "scene.ch002.rescue",
            "救援",
            "place.ch002.crystalCave",
            [
                "走近晶柱，以左手敲過幾處晶面。回聲沉悶而一致，傾斜的底部也看不出接合留下的縫隙。",
            ],
            [
                hs(
                    "hotspot.ch002.pendantHint",
                    "晶柱底部的砂石",
                    "左手掌心已被砂礫磨出數道血痕。幾片鋒利碎晶被推向一旁時，一截沾滿灰土的細鏈忽然纏住了指節。",
                    journal_title="細鏈",
                    journal_body="晶柱底部的砂石裡，露出一截沾滿灰土的細鏈。",
                    requires=["ch002.dugAround"],
                    sets=["ch002.foundChain"],
                    next_scene="scene.ch002.pendant",
                )
            ],
            [
                act(
                    "action.ch002.smash",
                    "以岩石砸向晶柱",
                    "岩石撞上晶面，當場碎裂成數瓣。晶柱連一道白痕都沒有留下。少女小聲嘀咕：「你…你是不是有點笨啊喵…？」「笨是什麼…？」「不知道。」一連幾問，仍是不知道。",
                    hidden=["ch002.triedSmash"],
                    sets=["ch002.triedSmash"],
                ),
                act(
                    "action.ch002.pry",
                    "以碎石撬開底部",
                    "把尖銳碎石卡進底部，試圖撬開傾斜處，碎石邊緣卻先一步崩斷。",
                    requires=["ch002.triedSmash"],
                    hidden=["ch002.triedPry"],
                    sets=["ch002.triedPry"],
                ),
                act(
                    "action.ch002.dig",
                    "挖開周圍砂石",
                    "蹲下身，用左手一點點挖開晶柱周圍的砂石。埋在地下的晶體仍向更深處延伸，看不見底端，也沒有可以切斷的接縫。一停下來，飢餓便重新翻湧。",
                    requires=["ch002.triedPry"],
                    hidden=["ch002.dugAround"],
                    sets=["ch002.dugAround"],
                ),
            ],
            records=["record.ch002.moonStone.sample"],
        ),
        scene(
            "scene.ch002.pendant",
            "淡藍色晶石",
            "place.ch002.crystalCave",
            [
                "捏住鏈條，沿著埋沒的位置繼續清理。細鏈末端很快從砂石間滑出，帶起一枚拇指大小的淡藍色晶石。",
                "微光藏在晶石深處。塵土遮住了表面，卻沒能讓它熄滅。",
            ],
            [
                hs(
                    "hotspot.ch002.pendant",
                    "淡藍色晶石吊墜",
                    "晶石樣式陌生，外圍嵌著鏤空墜台，兩側弧形結構向內合攏。一圈陌生字符密密刻在邊緣，部分紋路已被砂礫磨得發白。淡藍光芒落在擦破的掌心，照出細砂與血痕。吊墜只留下微光，沒有更多可讀內容。",
                    journal_title="淡藍色晶石吊墜",
                    journal_body="晶柱底部挖出一枚淡藍色晶石吊墜。邊緣字符大多看不清。微光仍在。",
                    sets=["ch002.heldPendant"],
                    grants=["item.moonStone"],
                    reveals=["fact.character.foundPendant"],
                )
            ],
            [
                act(
                    "action.ch002.showPendant",
                    "把吊墜舉給少女看",
                    "少女看見吊墜，耳朵猛地豎起：「等一下喵…你手上那個，快給我看看喵…！」直到兩人之間只剩那層透明晶壁，她仍緊緊盯著吊墜。",
                    requires=["ch002.heldPendant"],
                    hidden=["ch002.shownPendant"],
                    sets=["ch002.shownPendant"],
                ),
                act(
                    "action.ch002.openPillar",
                    "將吊墜貼上晶面",
                    "晶石深處的光芒驟然亮起。淡藍漣漪沿著接觸處擴散，流遍整座晶柱。少女說：「月之石…是導師送給我的月之石…！」她本能地摸向空蕩蕩的頸間。晶柱沒有向四周爆裂。最外層的晶殼先沿裂紋大片剝落。失去支撐的少女驚叫著墜了下來。下墜的速度卻在半空中驟然放緩，腳尖碰到地面時，甚至沒有揚起半點灰塵。她似乎沒有察覺方才的異常。",
                    requires=["ch002.shownPendant"],
                    sets=["ch002.luluFreed", "ch02.luluSawEyes", "lulu.present"],
                    next_scene="scene.ch002.freed",
                    reveals=["fact.character.moonStoneNamed", "fact.character.azureEyes"],
                ),
            ],
            records=["record.ch002.moonStone.sample"],
        ),
        scene(
            "scene.ch002.freed",
            "脫困",
            "place.ch002.crystalCave",
            [
                "「出來了…真的自由了…」",
                "她想從記憶裡找出自己究竟被關了多久。每個答案才剛浮現，便又沉進一片無法觸及的空白。",
                "除了剛才突然想起的「導師」與「月之石」，被關進晶柱以前的景象依舊藏在濃霧後方。",
            ],
            [
                hs(
                    "hotspot.ch002.luluSelf",
                    "眼前的少女",
                    "她倏然轉向這邊，大方地拍了拍胸口：「我叫露露納德，大家都叫我露露。你呢？」「不知道。」「想不起來。」她又問家人、來處，得到的仍是空白。最後只剩一個字：「餓。」",
                    journal_title="露露納德",
                    journal_body="少女自稱露露納德，大家都叫她露露。這邊想不起自己的名字、家人與來處。",
                    sets=["ch002.luluNamed", "lulu.present"],
                    reveals=["fact.character.luluName", "fact.character.noMemory"],
                ),
                hs(
                    "hotspot.ch002.azureEyes",
                    "彼此打量",
                    "最令她不自在的，仍是那雙蒼藍色眼睛。目光並未一直盯著她，只先掠過貓耳與尾巴，又看向她空著的雙手、碎裂的晶柱與身後出口。",
                    journal_title="蒼藍的眼睛",
                    journal_body="露露看見那雙蒼藍色眼睛。其餘來歷仍是空白。",
                    requires=["ch002.luluNamed"],
                    sets=["ch02.luluSawEyes"],
                    reveals=["fact.character.azureEyes"],
                ),
                hs(
                    "hotspot.ch002.translucent",
                    "晶體微光",
                    "直到此刻才看清：晶體微光能夠穿過她的髮梢與指尖，在邊緣留下略微透明的質感。還有幾縷更淡的藍色光流藏在皮膚與棕色長髮之間，隨著吊墜的光芒緩慢移動。她本人毫無察覺。",
                    journal_title="淡藍光流",
                    journal_body="晶體微光能穿過她的髮梢與指尖。她本人毫無察覺。原因想不起來。",
                    requires=["ch002.gavePendant"],
                    sets=["ch002.sawTranslucent"],
                    reveals=["fact.character.luluPaleLight"],
                ),
            ],
            [
                act(
                    "action.ch002.givePendant",
                    "把吊墜交給她",
                    "「給妳。」她慌忙伸出右手接住，先用指腹擦去表面的塵土，才將細鏈重新扣回頸間。吊墜恰好落在一道極淡的舊痕上。",
                    requires=["ch002.luluNamed"],
                    hidden=["ch002.gavePendant"],
                    sets=["ch002.gavePendant"],
                    grants=["item.moonStone"],
                ),
                act(
                    "action.ch002.toMouth",
                    "離開洞窟",
                    "「那我們離開這裡喵…？」不多時，已能看到鏡壁洞窟的出口。天幕之上，一輪巨大得近乎詭異的滿月正靜靜地高懸。",
                    requires=["ch002.gavePendant"],
                    sets=["ch002.reachedMouth"],
                    next_scene="scene.ch002.mouth",
                ),
            ],
        ),
        scene(
            "scene.ch002.mouth",
            "洞口",
            "place.ch002.caveMouth",
            [
                "「原來還看得到月亮啊喵…！」",
                "自洞口斜斜灑落的清冷光輝，不偏不倚地落在自然垂落的右手上。冰冷的金屬指骨瞬間折射出一道精芒。",
            ],
            [
                hs(
                    "hotspot.ch002.moon",
                    "天上的滿月",
                    "一輪巨大得近乎詭異的滿月正靜靜地高懸。除此之外，此刻想不起更多。",
                    journal_title="洞口的月亮",
                    journal_body="離開晶窟時，看見天上高懸的滿月。",
                    sets=["ch002.sawMoon"],
                )
            ],
            [
                act(
                    "action.ch002.finish",
                    "讓她看清右手",
                    "她繞到右側，伸出的手指在半空停了一下，最後仍沒忍住，輕輕戳上冰冷的金屬表面。「為什麼你這根手指…穿了一件金屬鎧甲啊喵…？」",
                    sets=["ch002.completed"],
                    completes=True,
                    reveals=["fact.character.luluSawMetalFinger"],
                )
            ],
        ),
    ],
}

CH003 = {
    "id": "v1.script.ch003",
    "chapterId": "v1.ch003",
    "startSceneId": "scene.ch003.edge",
    "locations": [
        {"id": "place.ch003.mirrorEdge", "arcId": "v1.arc.02", "displayName": "破碎的鏡壁邊緣", "modernAffiliation": None}
    ],
    "items": [
        {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False}
    ],
    "records": [],
    "scenes": [
        scene(
            "scene.ch003.edge",
            "鏡壁邊緣",
            "place.ch003.mirrorEdge",
            [
                "破碎的鏡壁邊緣。散落一地的碎片在幽暗中泛著森冷的微光。",
                "「不知道。」",
                "一番揉捏，金屬指骨並未發生任何異樣。",
            ],
            [
                hs(
                    "hotspot.ch003.finger",
                    "金屬食指",
                    "她伸出一根纖細的指尖，在關節處輕輕戳了一下。反饋回來的是徹骨的冰涼。她又捏、又叩，最後抓著那根金屬食指左右晃動。這根手指連一絲顫動都沒有。「喵…！這個到底是什麼東西啊喵！」「之前。這裡…被我用它捅破了。」",
                    journal_title="金屬食指",
                    journal_body="露露反覆觸碰金屬食指。指骨冰涼，沒有異樣反應。這根手指曾用來捅破前方。",
                    sets=["ch003.examinedFinger"],
                ),
                hs(
                    "hotspot.ch003.shards",
                    "鏡面碎片",
                    "「所以…這些亮晶晶的碎片。你也不知道是什麼喵…？」「不知道。」她撿起一片相對完整的結晶，翻來覆去地對著光線端詳。「看起來明明像普通的鏡子，但又完全不是。」",
                    journal_title="鏡面碎片",
                    journal_body="地上的銀白碎片看起來像鏡子，又不完全是。仍不知道它們是什麼。",
                    requires=["ch003.examinedFinger"],
                    sets=["ch003.examinedShards"],
                ),
            ],
            [
                act(
                    "action.ch003.explainChange",
                    "說明手指的變化",
                    "「它原本不是這樣。」抬起左手食指，指向洞口處散落一地的鏡面碎片。「在觸碰到那東西之後…就變成這樣了。」",
                    requires=["ch003.examinedFinger"],
                    sets=["ch003.explainedChange"],
                ),
                act(
                    "action.ch003.lookMoon",
                    "舉起碎片望向月亮",
                    "學著她先前的模樣，將碎片慢慢舉過頭頂，朝著月亮的方向看去。視線穿透結晶，除了冰冷的月光，什麼都沒有發生。手腕一抖，碎片化作一道流光，擊中遠處的岩壁，徹底湮滅成齏粉。",
                    requires=["ch003.examinedShards"],
                    sets=["ch003.lookedMoon"],
                    next_scene="scene.ch003.hands",
                ),
            ],
        ),
        scene(
            "scene.ch003.hands",
            "左右手",
            "place.ch003.mirrorEdge",
            [
                "她指了指低垂在身側的右手。「這裡…你這裡不痛嗎喵…？」「不知道。」",
            ],
            [
                hs(
                    "hotspot.ch003.leftHand",
                    "左手",
                    "她圍著轉了半圈：「你…！該不會是個左撇子吧喵？」目光再次落在左手上時，五指已無聲收攏，虎口先一步繃緊，像是握住了一截並不存在的沉重握柄。「不知道。」",
                    journal_title="左手",
                    journal_body="左手比右手更順。是否左撇，起初仍回答不知道。",
                    sets=["ch003.noticedLeft"],
                )
            ],
            [
                act(
                    "action.ch003.testHands",
                    "分別用右手與左手投擲",
                    "先用金屬食指配合其他手指去撿地上的東西，動作顯得無比笨拙。換回左手後，整套動作行雲流水。「哼…！我就說嘛，你這就是左撇子啊喵…！」點了點頭。",
                    requires=["ch003.noticedLeft"],
                    sets=["ch003.confirmedLeft"],
                    reveals=["fact.character.leftHanded"],
                ),
                act(
                    "action.ch003.tryPull",
                    "試著拔下金屬食指",
                    "她說：「拔啊…！直接用左手抓住右手食指，用力往外拉啊喵…！」依言而行。無論如何使勁，金屬指骨與血肉的連接處穩固得如同生長在岩石中的古樹根鬚。",
                    requires=["ch003.confirmedLeft"],
                    hidden=["ch003.triedPull"],
                    sets=["ch003.triedPull"],
                ),
                act(
                    "action.ch003.shakeHand",
                    "甩動右手",
                    "就在右手在空氣中甩動的剎那，耳邊所有的聲音被強行抽離。腦海深處閃過一幅支離破碎的畫面：深不見底的漆黑裡，無數半透明的黃綠色光帶如河流般奔湧。右手金屬食指內部爆發出赤紅，拉出一道半月形的猩紅軌跡。銀白指骨表面浮現赤紅紋路，忽明忽暗地閃動了三下，隨後重新隱沒。再輕輕甩了甩，那股凝固感並沒有出現。",
                    requires=["ch003.triedPull"],
                    hidden=["ch003.sawRedTrail"],
                    sets=["ch003.sawRedTrail"],
                    reveals=["fact.character.redTrail"],
                ),
                act(
                    "action.ch003.rememberName",
                    "回答自己是誰",
                    "她問：「你到底是什麼怪物，你又是誰啊喵…？」閉上雙眼。腦海裡空蕩蕩的。可就在她說出「你是誰」的瞬間，一個名字毫無徵兆地抵上舌尖。「希拉達。」其後補上完整的音節：「希拉達・奧克托。」除此之外，仍是一片空白。",
                    requires=["ch003.sawRedTrail"],
                    sets=["ch03.rememberedName"],
                    next_scene="scene.ch003.name",
                    reveals=["fact.character.rememberedName"],
                ),
            ],
        ),
        scene(
            "scene.ch003.name",
            "姓名",
            "place.ch003.mirrorEdge",
            [
                "「希拉達・奧克托…？哇…！這名字聽起來好威風喵…！」",
                "那幾個音節傳回來時，並不陌生。除此之外，仍是一片空白。",
                "她總覺得這個名字有些耳熟。可當她試圖追尋那絲熟悉感時，腦海裡卻依舊只剩下一片濃霧。",
            ],
            [
                hs(
                    "hotspot.ch003.hungerAsk",
                    "露露的小腹",
                    "「妳…不餓嗎…？」她下意識地摸了摸自己的小肚子，接著又反覆摸了幾下。「好像…真的是不餓耶喵。」從晶柱中脫困到現在，她一次也沒有提過餓。",
                    journal_title="她不餓",
                    journal_body="露露從脫困到現在，一次也沒有提過餓。她自己也說好像真的不餓。原因仍不知道。",
                    sets=["ch003.noticedNoHunger"],
                    reveals=["fact.character.luluNoHunger"],
                )
            ],
            [
                act(
                    "action.ch003.finish",
                    "聽她說完食物的事",
                    "她認真說起什麼植物能吃，什麼野獸有毒。說到一半，被問到自己餓不餓。她愣愣地站在原地。",
                    requires=["ch003.noticedNoHunger"],
                    sets=["ch003.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}

CH004 = {
    "id": "v1.script.ch004",
    "chapterId": "v1.ch004",
    "startSceneId": "scene.ch004.mouth",
    "locations": [
        {"id": "place.ch004.caveMouth", "arcId": "v1.arc.02", "displayName": "鏡壁洞口", "modernAffiliation": None},
        {"id": "place.ch004.waste", "arcId": "v1.arc.02", "displayName": "荒原", "modernAffiliation": None},
        {"id": "place.ch004.gearShade", "arcId": "v1.arc.02", "displayName": "巨型齒輪陰影", "modernAffiliation": None},
    ],
    "items": [
        {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False}
    ],
    "records": [],
    "scenes": [
        scene(
            "scene.ch004.mouth",
            "洞口夜色",
            "place.ch004.caveMouth",
            [
                "皎潔的月亮高懸天穹。即便如此，荒野依舊籠罩在灰白色的朦朧之中。",
                "她低頭按了按自己的小腹：「完全不餓啊喵。」",
            ],
            [
                hs(
                    "hotspot.ch004.noHunger",
                    "她仍不餓",
                    "「從剛才在晶柱裡醒過來開始，就一直沒有感覺…」衣料下沒有飢餓翻攪，也沒有任何異樣。",
                    journal_title="仍不餓",
                    journal_body="露露說從晶柱裡醒來開始，就一直沒有飢餓的感覺。",
                    sets=["ch004.confirmedNoHunger"],
                )
            ],
            [
                act(
                    "action.ch004.seekFood",
                    "先找吃的",
                    "「不知道先生…我們接下來去哪裡啊喵…？」「不知道。」思考片刻，指了指一個方向：「先找吃的。」她說烹飪是讓肚子不叫的魔法。點頭：「很厲害。」「這不是稱讚啊喵…！」",
                    sets=["ch004.seekingFood"],
                    next_scene="scene.ch004.waste",
                )
            ],
        ),
        scene(
            "scene.ch004.waste",
            "荒原",
            "place.ch004.waste",
            [
                "月光鋪滿大地。兩道腳步聲向荒原北部延伸。",
                "起初，她每隔幾步便會停下來翻找。除了積灰、碎屑與幾根早已空掉的乾莖，什麼都沒有。",
            ],
            [
                hs(
                    "hotspot.ch004.silence",
                    "過於安靜的荒野",
                    "「這周圍是不是太安靜了喵…！」她努力回憶：「以前導師說過，只要有植物就一定有蟲子。有蟲子，就一定有鳥。有鳥，就一定有獵食者。可這裡什麼都沒有啊喵。」先前盤旋在灰白天空下的巨大陰影一閃而過。如果那真是某種生物，那麼，牠吃什麼……？",
                    journal_title="荒野太安靜",
                    journal_body="周圍太安靜。沒有蟲子，沒有鳥，也沒有獵食者的動靜。",
                    sets=["ch004.noticedSilence"],
                    reveals=["fact.character.silentWaste"],
                ),
                hs(
                    "hotspot.ch004.ring",
                    "遠方環狀黑影",
                    "黃沙之中，某種巨大的環狀黑影半埋於地表。即使隔著極遠距離，依舊讓人感到壓迫。更遠的地平線盡頭，大片高低起伏的黑色輪廓沉默地伏在夜幕之下，像山脈，又不像山脈。",
                    journal_title="遠方黑影",
                    journal_body="遠方有半埋的環狀黑影，更遠處有高低起伏的黑色輪廓。看不清那是什麼。",
                    sets=["ch004.sawRing"],
                ),
                hs(
                    "hotspot.ch004.vines",
                    "乾枯藍色藤蔓",
                    "黃沙之中，一抹暗藍色自沙粒縫隙間延伸而出。撥開沙土後，一段段乾枯扭曲的藍色藤蔓顯露出來。藤蔓直接斷裂，碎成細小的藍色粉末。沒有果香，也沒有草木氣息。她說：「我記得藍色果實不是長這樣的。」",
                    journal_title="乾枯藍藤",
                    journal_body="沙裡有乾枯的藍色藤蔓，一碰就碎成粉末。她記得藍色果實不是長這樣。",
                    requires=["ch004.noticedSilence"],
                    sets=["ch004.sawVines"],
                ),
            ],
            [
                act(
                    "action.ch004.recallJessica",
                    "聽她說起藍色果實",
                    "「在我們那裡也有一片很神秘的地方。到處都是藍色果實…老師說過，那些果實裡面蘊含著很豐富的能量。」她又說以前常偷偷去摘。問：「誰罵妳…？」某段模糊畫面掠過：一雙手正替她整理額前散亂的頭髮，手腕以上卻藏在一片白霧裡。良久，她才遲疑地開口：「傑西卡…！」名字出口的瞬間，她整個人僵住了。她聽不清聲音，也看不見那張臉，只有那個名字仍停在舌尖。問：「傑西卡…是誰…？」她低下了頭。其後她說：「反正啊…傑西卡肯定是個很厲害的人喵…！」至於這名字與方才所說的老師是何關係，此刻仍接不上。",
                    requires=["ch004.sawVines"],
                    sets=["ch004.heardJessica"],
                    next_scene="scene.ch004.wreck",
                    reveals=["fact.character.jessicaName"],
                )
            ],
        ),
        scene(
            "scene.ch004.wreck",
            "方形殘骸",
            "place.ch004.waste",
            [
                "再往前，遇見一座半埋在沙丘裡的方形殘骸。外殼裂開數道縫隙，裡面排列著一格格大小相近的空槽。",
            ],
            [
                hs(
                    "hotspot.ch004.emptySlots",
                    "空槽",
                    "最高處只帶回厚厚一層灰。薄板後方仍是空的，連蟲殼與乾草都沒有。最後只找到一小截發黑的繩結，捏了捏，便碎在指間。",
                    journal_title="空槽殘骸",
                    journal_body="方形殘骸裡的空槽什麼都沒有。沒有找到食物。",
                    sets=["ch004.searchedWreck"],
                )
            ],
            [
                act(
                    "action.ch004.keepWalking",
                    "繼續向荒野深處走",
                    "時間在荒蕪中失去了刻度。穿過乾涸的戈壁，又邁過起伏的黃沙。飢餓越來越重。她忽然停下：「藍色。」一抹極淡的藍色，正從某塊半塌陷的機械殘骸底部滲透出來。",
                    requires=["ch004.searchedWreck"],
                    sets=["ch004.sawBlue"],
                    next_scene="scene.ch004.fruit",
                )
            ],
        ),
        scene(
            "scene.ch004.fruit",
            "藍色果實",
            "place.ch004.gearShade",
            [
                "巨型齒輪壓出的陰影裡，一串藍色果實垂在鏽蝕構件之間。",
                "它們飽滿地垂掛在廢鐵邊緣，在冰冷的月光照映下，散發著幽冷而淡藍色的微光。",
            ],
            [
                hs(
                    "hotspot.ch004.fruit",
                    "藍色果實",
                    "沒有草木的清香，只有一股極淡的鐵鏽味。果皮冰冷細膩，敲起來聲音沉悶。她舔了一下，舌尖只剩冰冷與淡淡的鐵鏽味。問能不能吃，她先說應該可以，又說古書寫過這種顏色代表有毒，其後又說那本書後來被證明錯了，最後仍只剩下：「反正…應該…是能吃的喵…吧…？」",
                    journal_title="藍色果實",
                    journal_body="齒輪陰影下有一串藍色果實。沒有果香，只有鐵鏽味。能不能吃，她自己也不確定。",
                    sets=["ch004.examinedFruit"],
                ),
                hs(
                    "hotspot.ch004.noRoot",
                    "果蒂與鋼鐵",
                    "這裡只有這一串藍色果實。四周沒有咬痕，沒有腳印，果串卻完整得一顆都沒少。「這地方…連最基本的食物鏈都不存在。」沒有其他植物，沒有散落的種子，也沒有水。看不見正常植物該有的根系。那串藍色果實與鏽蝕薄板幾乎沒有接合界線。",
                    journal_title="沒有根系",
                    journal_body="果實附近沒有食物鏈，也看不見根系。它靠什麼活著，仍不知道。",
                    requires=["ch004.examinedFruit"],
                    sets=["ch004.checkedRoot"],
                    reveals=["fact.character.blueFruit"],
                ),
            ],
            [
                act(
                    "action.ch004.touchFruit",
                    "伸手觸碰果實",
                    "飢餓逼得視野邊緣逐漸發黑。指尖與果實表面接觸的瞬間，右手食指再次劇烈發熱。一聲低鳴在深處炸響，近在咫尺的她卻沒有任何反應。赤紅紋路沿著銀白指骨亮了數次，便重新沉入關節縫隙。食指與掌骨相接的皮膚下，一道細小暗紅仍在緩慢向上延伸。與此同時，荒原極遠方一盞沉寂已久的古老信號燈，毫無徵兆地亮了。",
                    requires=["ch004.checkedRoot"],
                    sets=["ch004.touchedFruit"],
                    completes=True,
                    erosion="ch04.fruitContact",
                    reveals=["fact.character.distantLamp"],
                )
            ],
        ),
    ],
}

CH005 = {
    "id": "v1.script.ch005",
    "chapterId": "v1.ch005",
    "startSceneId": "scene.ch005.afterFruit",
    "locations": [
        {"id": "place.ch005.gearShade", "arcId": "v1.arc.02", "displayName": "藍色果實殘留處", "modernAffiliation": None},
        {"id": "place.ch005.northWaste", "arcId": "v1.arc.02", "displayName": "向北荒原", "modernAffiliation": None},
        {"id": "place.ch005.giantWreck", "arcId": "v1.arc.02", "displayName": "巨型機械殘骸", "modernAffiliation": None},
        {"id": "place.ch005.village", "arcId": "v1.arc.02", "displayName": "廢棄村莊", "modernAffiliation": None},
    ],
    "items": [
        {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False}
    ],
    "records": [
        {
            "id": "record.ch005.wreckMarks",
            "placeId": "place.ch005.giantWreck",
            "anchorItemId": "item.moonStone",
            "fragments": [
                {"text": "那些刻痕深淺相近……", "missing": False},
                {"text": "", "missing": True},
            ],
            "missingMask": ["看不懂，後半中斷"],
            "characterVisible": True,
        }
    ],
    "scenes": [
        scene(
            "scene.ch005.afterFruit",
            "果實之後",
            "place.ch005.gearShade",
            [
                "天空依舊是那片幽暗和月華。",
                "指尖的灼熱感開始逐漸消退。直到右手恢復冰冷，目光才一點點聚回那根金屬食指。",
                "赤紅紋路已經黯下，食指與掌骨相接的位置卻仍留著一道細痕。",
            ],
            [
                hs(
                    "hotspot.ch005.withered",
                    "乾癟的果串",
                    "在被觸碰過後，那串果實已失去藍光，表皮向內塌陷，只剩幾顆皺縮的暗藍硬殼。她問剛才那是什麼。回答：「不知道。」又補上一句：「但，沒那麼餓了。」",
                    journal_title="果實癟了",
                    journal_body="觸碰之後，藍色果實失去藍光並塌陷。飢餓稍緩。原因仍不知道。",
                    sets=["ch005.sawWithered"],
                    reveals=["fact.character.fruitWithered"],
                ),
                hs(
                    "hotspot.ch005.redRing",
                    "指骨上的赤紋",
                    "她說果實被碰到就癟了，手上卻多了一圈紅紋，就像裡面的東西全被這根亮骨頭吸走了。問：「確定？」她說：「不確定喵……」又警告若再碰一次，整隻手都可能變成金屬。沒有再去碰。",
                    journal_title="殘留赤紋",
                    journal_body="食指與掌骨相接處留著一圈更深的紋路。她推測與果實有關，但她自己也不確定。",
                    requires=["ch005.sawWithered"],
                    sets=["ch005.sawRedRing"],
                ),
            ],
            [
                act(
                    "action.ch005.goNorth",
                    "繼續找",
                    "「有效果。繼續找。」向既定的方向走去。她小跑著跟上。",
                    requires=["ch005.sawRedRing"],
                    sets=["ch005.wentNorth"],
                    next_scene="scene.ch005.moon",
                )
            ],
        ),
        scene(
            "scene.ch005.moon",
            "不移的月亮",
            "place.ch005.northWaste",
            [
                "一路向北。夜愈發深沉。荒野無邊無際。",
                "她不時指向陰影與殘骸，得到的回答大多只有一句「不知道」。",
            ],
            [
                hs(
                    "hotspot.ch005.moon",
                    "天上的月亮",
                    "她抬起頭：「不對喵。」從離開藍色果實到現在，那輪月亮始終保持著相同的高度，看不出半分偏移。「導師說了。月亮它是會移動的喵…！」這邊接道：「時間…沒有流動…？」兩人一同抬頭。那輪月亮沒有給出任何答案。",
                    journal_title="月亮沒有移動",
                    journal_body="走了很遠，月亮仍停在相同高度。她記得導師說過月亮會移動。眼前所見究竟錯在哪裡，找不到記憶可以證明。",
                    sets=["ch005.noticedMoon"],
                    reveals=["fact.character.moonUnmoved"],
                )
            ],
            [
                act(
                    "action.ch005.shadowTest",
                    "用鐵桿與影子核對",
                    "她從沙裡拔出一截細長鐵桿，斜插在地面，用指尖在影子末端畫出一道小弧，又壓進三顆碎石。兩人繞著附近殘骸走了一圈。她數到兩百才折返。鐵桿仍斜在原處，影子的尖端也還停在三顆碎石之間。她小聲說：「如果導師看到這個，一定會嚇死的喵…！」",
                    requires=["ch005.noticedMoon"],
                    sets=["ch005.testedShadow"],
                    next_scene="scene.ch005.giant",
                )
            ],
        ),
        scene(
            "scene.ch005.giant",
            "巨型殘骸",
            "place.ch005.giantWreck",
            [
                "那片陰影起初像一道截斷夜空的山脊。靠近之後，輪廓間逐漸顯出層層齒輪、斷裂鋼架與向外翻開的裝甲。",
                "黃沙已埋住它近半。從外側看不出任何仍在運作的跡象。",
            ],
            [
                hs(
                    "hotspot.ch005.marks",
                    "殘破刻痕",
                    "鏽蝕儀表旁有一段殘破的刻痕。深淺相近，彼此保持著近似間距，其中幾道還反覆出現。不像裂紋。但她看不懂。目光移過其中幾道刻痕時，手指停了下來。那種排列像是在哪裡見過，腦中卻沒有浮出任何相連的畫面。",
                    journal_title="看不懂的刻痕",
                    journal_body="巨械上有殘破刻痕。她看不懂。排列像見過，卻想不起相連的畫面。",
                    sets=["ch005.sawMarks"],
                ),
                hs(
                    "hotspot.ch005.emblem",
                    "半截徽記",
                    "鋼板縫隙中有半截徽記。像是某種展翼的飛鳥，又好似燃燒的火焰，剩下的部分早已被鏽蝕吞沒。她說：「明明知道。卻想不起來的感覺…！」腦海裡掠過同樣展翼的輪廓，還沒看清，畫面便散了。",
                    journal_title="半截徽記",
                    journal_body="殘骸裡有半截徽記，像展翼的飛鳥，又像火焰。其餘被鏽蝕吞沒。想不起來。",
                    requires=["ch005.climbed"],
                    sets=["ch005.sawEmblem"],
                    reveals=["fact.character.halfEmblem"],
                ),
                hs(
                    "hotspot.ch005.greenLight",
                    "凹陷的指示燈",
                    "巨械胸腔深處一塊外殼凹陷的指示燈，曾亮起幽綠的光芒。綠光只維持了數息，便重新熄滅。深處的振動也隨之停下。指示燈外殼仍對著這邊，裡面沒有留下半點綠光。",
                    journal_title="一瞬綠光",
                    journal_body="靠近駕駛位後，指示燈亮起幽綠光芒，數息後熄滅。腦中沒有能與它相連的畫面。",
                    requires=["ch005.resonated"],
                    sets=["ch005.sawGreen"],
                ),
            ],
            [
                act(
                    "action.ch005.climb",
                    "跟著她向上爬",
                    "她踩著生鏽的齒輪邊緣向上爬。每往上挪一步，便跟著移動一步，左手始終抬在她身後下方。鋼板忽然向內一沉，她向空腔裡翻落。左手猛地探出，扣住她的前臂，將她拉回穩固的橫梁。「別踩中間。」",
                    hidden=["ch005.climbed"],
                    sets=["ch005.climbed"],
                ),
                act(
                    "action.ch005.approachCockpit",
                    "靠近駕駛位",
                    "靠近駕駛位時，右手毫無徵兆地再次發熱，灼燒感比之前更明顯。赤紅紋路沿著銀白關節接連亮起。掌骨下方那圈赤紋又向手腕推進了少許。幾次呼吸後，指骨表面的紅光逐次熄滅，那圈赤紋卻留在皮膚深處。隨即一聲輕響，某個沉睡的零件亮了一下。",
                    requires=["ch005.climbed"],
                    hidden=["ch005.resonated"],
                    sets=["ch005.resonated"],
                    erosion="ch05.mechResonance",
                    reveals=["fact.character.wreckResonance"],
                ),
                act(
                    "action.ch005.leaveWreck",
                    "滑回地面離開",
                    "將手指重新收回袖口，順著殘骸傾斜的鋼板滑回地面。走出很遠後，她說剛才那東西亮起來的時候，右手也在發光，所以一定有關係。點頭：「嗯。」",
                    requires=["ch005.resonated"],
                    sets=["ch005.leftWreck"],
                    next_scene="scene.ch005.village",
                ),
            ],
            records=["record.ch005.wreckMarks"],
        ),
        scene(
            "scene.ch005.village",
            "廢棄村莊",
            "place.ch005.village",
            [
                "離開巨械後不久，黃沙間開始露出一排被磨平的黑石。兩排黑石之間沒有雜亂殘骸，像曾經有人反覆從這裡經過。",
                "越過一個高高的沙丘後，看見一座村莊。整齊的石牆橫在廢鐵與黃沙之間。",
            ],
            [
                hs(
                    "hotspot.ch005.emptyVillage",
                    "村口石碑與街道",
                    "村口沒有守衛，也沒有腳印。黃沙灌滿街道，幾扇腐朽木門斜掛在門框上。風穿過破窗，整座村莊只剩那一道嗚咽般的聲音。",
                    journal_title="廢棄村莊",
                    journal_body="村口沒有守衛，也沒有腳印。街道被黃沙灌滿。",
                    sets=["ch005.enteredVillage"],
                ),
                hs(
                    "hotspot.ch005.movingLight",
                    "深處的燈光",
                    "她抓住衣角，顫抖著指向街道盡頭最黑暗的角落。村莊最深處，一棟半塌的石屋窗口，有一點微弱燈光。與剛才冰冷的機械信號燈截然不同。燈光正在移動。",
                    journal_title="移動的燈光",
                    journal_body="死寂村莊深處，一點燈光正在移動。那不是剛才的機械信號燈。",
                    requires=["ch005.enteredVillage"],
                    sets=["ch005.sawMovingLight"],
                    reveals=["fact.character.movingLight"],
                ),
            ],
            [
                act(
                    "action.ch005.finish",
                    "停在村中看那點光",
                    "黑暗被撕開了一個小小的缺口。這座沉睡已久的村莊裡，燈光正在移動。",
                    requires=["ch005.sawMovingLight"],
                    sets=["ch005.completed"],
                    completes=True,
                )
            ],
        ),
    ],
}


def main() -> None:
    write("ch002.json", CH002)
    write("ch003.json", CH003)
    write("ch004.json", CH004)
    write("ch005.json", CH005)
    print("wrote ch002-ch005 scripts")


if __name__ == "__main__":
    main()
