#!/usr/bin/env python3
"""依第一卷總綱原檔產生章節索引與資料包。不編造對白。"""

from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RES = ROOT / "Packages/MoonArrowEngine/Sources/MoonArrowEngine/Resources"

TITLES = [
    "楔子", "甦醒", "鏡中的求救聲", "不知道先生", "藍色果實", "遠方的燈火",
    "侵蝕", "最後的石碑", "天空裡沒有月亮", "巡檢完成", "機械共鳴", "逃亡",
    "暴雨", "登高", "記錄者", "裂痕關", "邊境之門", "無人接替", "火光", "一半",
    "懸賞榜", "裂杯", "缺失的一角", "門檻", "缺口", "雷狼", "記號不是人", "補路",
    "封關", "鐵基獸", "異動", "獵殺", "守關者", "曙光神庭", "方向", "前往神庭",
    "雲上之路", "雲階", "忘卻渡口", "石碑", "失落之城", "月下長廊", "鐘響", "白光",
    "露恩", "傳說", "記錄辨識", "獸靈旅者", "回應", "發現", "第一石柱", "守庭者",
    "權限", "月書", "畫中世界", "不屬於我的記憶", "第一旅者", "空白頁", "死者",
    "覆寫", "衝突", "觀月塔", "線索", "月下古道", "觀測者", "雕像", "報告", "幻覺",
    "塔影", "塔門", "觀測大廳", "第七次觀測", "月之石", "觀測者之眼", "殘像",
    "塔下之城", "柱影", "塔心", "最後觀測", "殘缺的記憶", "月之石計畫", "來源",
    "記錄之外", "出現", "警告", "觀月", "異視", "觀測終端", "最後指令", "殘存者",
    "揭露", "觀測資格", "代價", "爭執", "月見高原", "遠方", "銀白原野", "月女",
    "守望者", "風中的名字", "神殿之前", "第二石柱", "灰燼之羽", "映照",
    "不願看見的人", "分裂", "鳳凰", "月瞳", "遠行者", "月光下", "歸宿", "送行",
    "兩人", "未知解析", "輪迴裂隙", "缺席者", "歸零", "起點", "編號八", "方位",
    "質疑",
]

ARCS = [
    ("v1.arc.01", 1, "序篇", 0, 2, "甦醒・鏡界・兩名失憶者相遇"),
    ("v1.arc.02", 2, "輪迴裂隙篇", 3, 15, "離開輪迴裂隙・認識世界・埋下伏筆・抵達裂痕關"),
    ("v1.arc.03", 3, "裂痕關篇", 16, 35, "世界介紹・勢力登場・種族登場・邊境之門"),
    ("v1.arc.04", 4, "曙光神庭篇", 36, 60, "第一石柱・月書覺醒・歷史衝突"),
    ("v1.arc.05", 5, "觀月塔篇", 61, 95, "觀月塔・記錄者文明・露露身世第一層"),
    ("v1.arc.06", 6, "觀月神殿篇", 96, 115, "第二石柱・月瞳試煉・卷名回收"),
    ("v1.arc.07", 7, "卷末保留", 116, 120, "卷末五章位置保留・內容尚未定稿"),
]

# 總綱核心內容摘錄，只作索引，不作可玩對白。Ch.116-120 留白。
OUTLINE_CORE = {
    0: ["第八石柱甦醒，歷史再次轉動。", "剝奪載體的存在降臨。", "生命跨越極限並付出代價。"],
    1: ["自金色繭體甦醒。", "完全失去過去記憶。", "穿越死亡骨原。", "求救聲引向鏡壁。", "右手食指月蝕化。"],
    2: ["深入鏡壁。", "發現晶柱中的少女。", "救援嘗試失敗。", "月之石解開晶柱。", "兩名失憶者決定同行。"],
    3: ["研究月蝕與鏡片。", "確認慣用左手。", "月蝕首次讀取記憶殘像。", "想起完整姓名。"],
    4: ["離開鏡壁洞窟。", "荒原生態異常加深。", "想起傑西卡之名。", "發現鋼鐵中生長的藍果。"],
    5: ["月蝕短暫緩解飢餓。", "發現月亮位置不變。", "發現巨型機械生命殘骸。"],
    6: ["進入廢棄聚落。", "終端顯示「侵蝕反應：1.1%」。"],
    7: ["清理被黃沙掩埋的碑文。", "讀出第一句未知古文。"],
    8: ["抵達第一文明觀測塔。", "發現編號30101的金屬徽章。", "看見沒有月亮的天空與懸浮神庭。"],
    9: ["首次遭遇人形機械生命。", "巡檢員按下失效的「巡檢完成」按鍵。"],
    10: ["發現隱藏的巡檢待命室。", "右手與待命艙、赤紅核心同步。"],
    11: ["巡檢員因維修流程未完成開始追擊。", "逃出觀測塔。"],
    12: ["破開局部鏡界通道。", "右手新增金屬中指。", "暴雨降臨。"],
    13: ["發現灰白色蛋形物。", "抵達裂痕關下方的高位平台。"],
    14: ["月之石記錄石板上的方向與線條。", "「記錄者」概念首次浮出。"],
    15: ["說出讀取記錄需要「地方」與「東西」。", "抵達裂痕關坍塌巨門。"],
    16: ["穿過坍塌巨門進入外層防區。", "看見更深處高牆上的守關人。"],
    17: ["發現現代維護痕跡與無法讀懂的薄牌。", "確認皆能讀祀月文字，卻不識現代文字。"],
    18: ["初遇拾荒者夫婦。", "確認新世曆1798年。"],
    19: ["機械化右手暴露。", "四人走出裂痕關。"],
    20: ["抵達瓦爾贊南門。", "以灰布遮住機械化的食指與中指。"],
    21: ["南門進入瓦爾贊。", "裂杯酒館落腳。"],
    22: ["查驗月之石。", "月之石可保存陣式結構。"],
    23: ["初訪冒險者公會。", "申請受阻。"],
    24: ["貨車事故中救下雜役。", "暗廊男子事後查驗受損護角。"],
    25: ["訪客登記。", "章末仍是待考察訪客。"],
}


def arc_id_for(index: int) -> str:
    for arc_id, _, _, start, end, _ in ARCS:
        if start <= index <= end:
            return arc_id
    raise ValueError(index)


def chapter_record(index: int) -> dict:
    title = TITLES[index]
    chapter_id = f"v1.ch{index:03d}"
    game_section = "v1.section.exploration" if index <= 25 else None
    outline_core = OUTLINE_CORE.get(index, [])

    if index <= 25:
        outline_status = "正文完成"
    elif index == 26:
        outline_status = "正文完成"
    elif index == 27:
        outline_status = "進行中"
    elif index <= 115:
        outline_status = "綱要規劃"
    else:
        outline_status = ""

    if index <= 5:
        content_status = "draft"
        body_access = "draft"
        playable_state = "playable"
        script_id = f"v1.script.ch{index:03d}"
        source = "月矢：第八石柱 Ch.00～Ch.05 底稿.docx"
        notes = "本輪可玩。文案依底稿改編，正式對外版本仍待指定封存正文。"
    elif 6 <= index <= 10:
        content_status = "draft"
        body_access = "draft"
        playable_state = "playable"
        script_id = f"v1.script.ch{index:03d}"
        source = "月矢：第八石柱 Ch.06～Ch.10 底稿.docx"
        notes = "本輪可玩。文案依底稿改編，正式對外版本仍待指定封存正文。"
    elif 11 <= index <= 15:
        content_status = "draft"
        body_access = "draft"
        playable_state = "playable"
        script_id = f"v1.script.ch{index:03d}"
        source = "月矢：第八石柱 Ch.11～Ch.15 底稿.docx"
        notes = "本輪可玩。文案依底稿改編，正式對外版本仍待指定封存正文。"
    elif 16 <= index <= 20:
        content_status = "draft"
        body_access = "draft"
        playable_state = "playable"
        script_id = f"v1.script.ch{index:03d}"
        source = "月矢：第八石柱 Ch.16～Ch.20 底稿.docx"
        notes = "本輪可玩。文案依底稿改編，正式對外版本仍待指定封存正文。"
    elif 21 <= index <= 25:
        content_status = "draft"
        body_access = "draft"
        playable_state = "playable"
        script_id = f"v1.script.ch{index:03d}"
        source = "月矢：第八石柱 Ch.21～Ch.25 底稿.docx"
        notes = "本輪可玩。文案依底稿改編，正式對外版本仍待指定封存正文。"
    elif index in (26, 27):
        content_status = "draft" if index == 27 else "sealed"
        body_access = "unavailable"
        playable_state = "bodyUnavailable"
        script_id = None
        source = "第一卷_總綱"
        notes = "總綱有進度標記，本輪指定路徑未取得正文。不補正文，不假裝可玩。"
        if index == 26:
            content_status = "draft"
    elif index <= 115:
        content_status = "outline"
        body_access = "outlineOnly"
        playable_state = "outlineSlot"
        script_id = None
        source = "第一卷_總綱"
        notes = "僅綱要槽。不寫成可玩劇本。"
        outline_core = []
    else:
        content_status = "reserved"
        body_access = "reserved"
        playable_state = "reservedSlot"
        script_id = None
        source = "第一卷_總綱"
        notes = "卷末保留，內容尚未定稿。"
        title = title  # 總綱有章名，仍保留；內容留白
        outline_core = []

    beats = []
    if index <= 25:
        beats = [{"id": f"{chapter_id}.beat.start", "summary": title}]

    return {
        "id": chapter_id,
        "volumeId": "v1",
        "index": index,
        "arcId": arc_id_for(index),
        "gameSectionId": game_section,
        "titleFromOutline": title,
        "outlineRecordStatus": outline_status,
        "contentStatus": content_status,
        "bodyAccess": body_access,
        "playableState": playable_state,
        "sourceRef": source,
        "unlockFlags": [],
        "beats": beats,
        "playableScriptPackId": script_id,
        "outlineCore": outline_core,
        "notes": notes,
    }


def write_json(path: Path, payload) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def pack_for(index: int) -> dict:
    chapter_id = f"v1.ch{index:03d}"
    records = []
    items = []
    locations = [
        {
            "id": f"place.ch{index:03d}.indexed",
            "arcId": arc_id_for(index),
            "displayName": TITLES[index],
            "modernAffiliation": None,
        }
    ]
    interactive = False
    status_note = "統一資料包格式範例。正文尚未做成完整互動，狀態誠實標示為尚未可玩。不編造對白。"
    if 2 <= index <= 25:
        interactive = True
        status_note = "本章已另掛可玩劇本。此資料包保留統一格式，供索引、記錄與後續加章使用。"
    if index == 2:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "淡藍色晶石吊墜",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch002.crystalCave",
                "arcId": "v1.arc.01",
                "displayName": "鏡壁後的晶窟",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 5:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch005.giantWreck",
                "arcId": "v1.arc.02",
                "displayName": "巨型機械殘骸",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 6:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch006.plaza",
                "arcId": "v1.arc.02",
                "displayName": "廢棄聚落廣場",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 7:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch007.plaza",
                "arcId": "v1.arc.02",
                "displayName": "最後的石碑",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 8:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.badge30101",
                "playerVisibleName": "編號30101徽章",
                "trueCategory": None,
                "authorOnly": False,
            },
        ]
        locations = [
            {
                "id": "place.ch008.towerApproach",
                "arcId": "v1.arc.02",
                "displayName": "觀測塔前",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 9:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch009.controlRoom",
                "arcId": "v1.arc.02",
                "displayName": "塔頂控制室",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 10:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch010.standby",
                "arcId": "v1.arc.02",
                "displayName": "巡檢待命室",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 11:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch011.standby",
                "arcId": "v1.arc.02",
                "displayName": "巡檢待命室",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 12:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            }
        ]
        locations = [
            {
                "id": "place.ch012.rockRecess",
                "arcId": "v1.arc.02",
                "displayName": "黑岩凹陷",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 13:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.eggShaped",
                "playerVisibleName": "蛋形物",
                "trueCategory": None,
                "authorOnly": False,
            },
        ]
        locations = [
            {
                "id": "place.ch013.oldClimb",
                "arcId": "v1.arc.02",
                "displayName": "斷崖上行舊道",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 14:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.eggShaped",
                "playerVisibleName": "蛋形物",
                "trueCategory": None,
                "authorOnly": False,
            },
        ]
        locations = [
            {
                "id": "place.ch014.pavilion",
                "arcId": "v1.arc.02",
                "displayName": "半塌石亭",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 15:
        items = [
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.eggShaped",
                "playerVisibleName": "蛋形物",
                "trueCategory": None,
                "authorOnly": False,
            },
        ]
        locations = [
            {
                "id": "place.ch015.approach",
                "arcId": "v1.arc.02",
                "displayName": "裂痕關外圍殘牆",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 16:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch016.outerDefense",
                "arcId": "v1.arc.03",
                "displayName": "外層防區狹長空地",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 17:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
            {"id": "item.potteryShards", "playerVisibleName": "五枚陶片", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch017.observeRoom",
                "arcId": "v1.arc.03",
                "displayName": "北側外防觀測石室",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 18:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch018.plaque",
                "arcId": "v1.arc.03",
                "displayName": "石室外薄牌",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 19:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch019.outerGap",
                "arcId": "v1.arc.03",
                "displayName": "裂痕關外牆缺口",
                "modernAffiliation": None,
            }
        ]
        records = [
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
        ]
    if index == 20:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
            {"id": "item.travelPack", "playerVisibleName": "灰褐色背包", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch020.bountyBoard",
                "arcId": "v1.arc.03",
                "displayName": "南門懸賞榜",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    if index == 21:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
            {"id": "item.travelPack", "playerVisibleName": "灰褐色背包", "trueCategory": None, "authorOnly": False},
            {"id": "item.grayCloth", "playerVisibleName": "灰布", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch021.crackedCup",
                "arcId": "v1.arc.03",
                "displayName": "裂杯酒館",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    if index == 22:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch022.workshop",
                "arcId": "v1.arc.03",
                "displayName": "老人工作桌",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    if index == 23:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch023.guildBoard",
                "arcId": "v1.arc.03",
                "displayName": "公會告示木板",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    if index == 24:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
            {"id": "item.grayCloth", "playerVisibleName": "灰布", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch024.dinner",
                "arcId": "v1.arc.03",
                "displayName": "奧瑟維恩住處餐桌",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    if index == 25:
        items = [
            {"id": "item.moonStone", "playerVisibleName": "月之石", "trueCategory": None, "authorOnly": False},
            {"id": "item.eggShaped", "playerVisibleName": "蛋形物", "trueCategory": None, "authorOnly": False},
            {"id": "item.grayCloth", "playerVisibleName": "灰布", "trueCategory": None, "authorOnly": False},
        ]
        locations = [
            {
                "id": "place.ch025.wolfYard",
                "arcId": "v1.arc.03",
                "displayName": "雷狼駐地外院",
                "modernAffiliation": "弗里",
            }
        ]
        records = [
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
        ]
    return {
        "id": f"v1.pack.ch{index:03d}",
        "chapterId": chapter_id,
        "formatVersion": 1,
        "interactive": interactive,
        "statusNote": status_note,
        "locations": locations,
        "items": items,
        "records": records,
        "scenes": [],
        "outlineBeats": [
            {"id": f"{chapter_id}.outline.{i+1}", "summary": line}
            for i, line in enumerate(OUTLINE_CORE.get(index, []))
        ],
    }


def main() -> None:
    assert len(TITLES) == 121, len(TITLES)

    write_json(
        RES / "manifest.json",
        {
            "schemaVersion": 1,
            "engineVersion": "0.1.0",
            "volumeId": "v1",
            "volumeTitle": "第八石柱",
            "packs": [
                {"packId": "v1.core", "version": "0.1.0", "minEngineVersion": "0.1.0"}
            ],
        },
    )

    catalog = {
        "volumeId": "v1",
        "arcs": [
            {
                "id": arc_id,
                "volumeId": "v1",
                "index": idx,
                "title": title,
                "chapterStart": start,
                "chapterEnd": end,
                "outlineFocus": focus,
            }
            for arc_id, idx, title, start, end, focus in ARCS
        ],
        "gameSections": [
            {
                "id": "v1.section.exploration",
                "title": "第一大章",
                "subtitle": "第一節（探索篇）",
                "chapterStart": 0,
                "chapterEnd": 25,
            }
        ],
        "chapters": [chapter_record(i) for i in range(121)],
    }
    write_json(RES / "volumes/v1/catalog.json", catalog)

    for i in range(121):
        write_json(RES / f"volumes/v1/chapters/ch{i:03d}.json", chapter_record(i))

    for i in range(2, 26):
        write_json(RES / f"volumes/v1/packs/ch{i:03d}.json", pack_for(i))

    bible = {
        "facts": [
            {
                "id": "fact.author.eighthPillarIsRift",
                "layer": "author",
                "knownBy": [],
                "revealFlag": None,
                "text": "第八石柱就是輪迴裂隙本身。",
            },
            {
                "id": "fact.author.luluDeceased",
                "layer": "author",
                "knownBy": [],
                "revealFlag": None,
                "text": "露露納德已死，本人不知情。",
            },
            {
                "id": "fact.author.jessicaIsMentor",
                "layer": "author",
                "knownBy": [],
                "revealFlag": None,
                "text": "傑西卡即露露的導師。",
            },
            {
                "id": "fact.author.moonCoreTianYin",
                "layer": "author",
                "knownBy": [],
                "revealFlag": None,
                "text": "第二個月亮核心為天音。",
            },
            {
                "id": "fact.author.eggUnknown",
                "layer": "author",
                "knownBy": [],
                "revealFlag": None,
                "text": "蛋形物物種與來源尚未確認。",
            },
            {
                "id": "fact.player.gameTitle",
                "layer": "player",
                "knownBy": [],
                "revealFlag": None,
                "text": "月矢",
            },
            {
                "id": "fact.character.noMemory",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada"],
                "revealFlag": None,
                "text": "名字、來處、醒來以前的事，全是空白。",
            },
            {
                "id": "fact.character.azureEyes",
                "layer": "character",
                "knownBy": ["char.lulunarde"],
                "revealFlag": "ch02.luluSawEyes",
                "text": "那雙眼睛是蒼藍色。",
            },
            {
                "id": "fact.character.girlInCrystal",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada"],
                "revealFlag": None,
                "text": "晶柱裡困著一名長著棕色貓耳的少女。",
            },
            {
                "id": "fact.character.foundPendant",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada"],
                "revealFlag": None,
                "text": "晶柱底部挖出一枚淡藍色晶石吊墜。",
            },
            {
                "id": "fact.character.moonStoneNamed",
                "layer": "character",
                "knownBy": ["char.lulunarde"],
                "revealFlag": None,
                "text": "她稱那枚吊墜為月之石，並說是導師送給她的。",
            },
            {
                "id": "fact.character.luluName",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada"],
                "revealFlag": None,
                "text": "她自稱露露納德，大家都叫她露露。",
            },
            {
                "id": "fact.character.luluPaleLight",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada"],
                "revealFlag": None,
                "text": "晶體微光能穿過她的髮梢與指尖。她本人毫無察覺。",
            },
            {
                "id": "fact.character.luluSawMetalFinger",
                "layer": "character",
                "knownBy": ["char.lulunarde"],
                "revealFlag": None,
                "text": "她看見右手食指已成金屬。",
            },
            {
                "id": "fact.character.leftHanded",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "左手比右手更順。",
            },
            {
                "id": "fact.character.redTrail",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "甩動右手時，金屬食指拉出一道猩紅軌跡，隨後隱沒。",
            },
            {
                "id": "fact.character.rememberedName",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": "ch03.rememberedName",
                "text": "想起的名字是希拉達・奧克托。其餘仍是空白。",
            },
            {
                "id": "fact.character.luluNoHunger",
                "layer": "character",
                "knownBy": ["char.unknownTraveler", "char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "露露從脫困到現在，一次也沒有提過餓。",
            },
            {
                "id": "fact.character.silentWaste",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "荒原太安靜。沒有蟲子，沒有鳥，也沒有獵食者的動靜。",
            },
            {
                "id": "fact.character.jessicaName",
                "layer": "character",
                "knownBy": ["char.lulunarde", "char.shirada"],
                "revealFlag": None,
                "text": "她想起一個名字：傑西卡。她看不見那張臉，也聽不清聲音。",
            },
            {
                "id": "fact.character.blueFruit",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "齒輪陰影下有一串藍色果實。看不見根系。能不能吃，仍不確定。",
            },
            {
                "id": "fact.character.distantLamp",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "觸碰藍色果實之後，遠方有一盞燈亮了。",
            },
            {
                "id": "fact.character.fruitWithered",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "被觸碰過的藍色果實失去藍光，表皮向內塌陷。",
            },
            {
                "id": "fact.character.moonUnmoved",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "走了很遠，月亮仍停在相同高度。",
            },
            {
                "id": "fact.character.halfEmblem",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "殘骸裡有半截徽記。其餘被鏽蝕吞沒，想不起來。",
            },
            {
                "id": "fact.character.wreckResonance",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "靠近駕駛位後，右手發熱，指示燈亮起一瞬綠光。關係仍不清楚。",
            },
            {
                "id": "fact.character.movingLight",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "廢棄村莊深處，一點燈光正在移動。",
            },
            {
                "id": "fact.character.emptyHomes",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "屋內沒有遺骸。東西停在使用過的位置，使用它們的人沒有留下。",
            },
            {
                "id": "fact.character.erosionDetect",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "終端曾顯示「侵蝕反應：1.1%」。她認得意思，卻不認得那些字。",
            },
            {
                "id": "fact.character.unknownScriptRead",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她念出「當時間再次停止。」她說自己不認得那些字。",
            },
            {
                "id": "fact.character.observeStation",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "碑文寫著奉觀月塔之命建立第一觀測站。觀月塔是什麼，仍不知道。",
            },
            {
                "id": "fact.character.firstPillarNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "碑文寫著第一石柱恢復正常。第一石柱是什麼，仍不知道。",
            },
            {
                "id": "fact.character.badge30101",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "塔前拾得一枚徽章，凹槽裡是30101。含義仍不知道。",
            },
            {
                "id": "fact.character.peopleLived",
                "layer": "character",
                "knownBy": ["char.shirada"],
                "revealFlag": None,
                "text": "觸碰徽章後看見廣場上曾有人。他們真的活過。臉看不清。",
            },
            {
                "id": "fact.character.skyWithoutMoon",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "那時候，天空裡沒有月亮。眼前的孤月仍停在原處。",
            },
            {
                "id": "fact.character.inspectorDuty",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "那道身影在檢查設備、校正鏡面，並按下「巡檢完成」。按鍵沒有回應。",
            },
            {
                "id": "fact.character.redCoreSeen",
                "layer": "character",
                "knownBy": ["char.shirada"],
                "revealFlag": None,
                "text": "它胸口裂口裡有一團赤紅、緩慢搏動的東西。用途仍不知道。",
            },
            {
                "id": "fact.character.standbyRoom",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "中層有隱藏的待命室。巡檢員坐回座艙。它不像在睡覺。",
            },
            {
                "id": "fact.character.mechSync",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "右手、待命艙晶體與胸口赤紅物質依序明滅。它好像不知道該把人當成什麼。",
            },
            {
                "id": "fact.character.partialWake",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "周圍座艙短暫亮起又熄滅。唯有巡檢員胸口那一道仍在搏動。",
            },
            {
                "id": "fact.character.evacuateCall",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "終端說出撤離觀測區。其後只辨出外部關口、身份校正。後半聽不清。",
            },
            {
                "id": "fact.character.inspectorChase",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "巡檢員離開待命艙並追出塔外。它還沒修完。",
            },
            {
                "id": "fact.character.clearPath",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "巡檢員用維修工具清路。如何讓它停止，仍不知道。",
            },
            {
                "id": "fact.character.mirrorCliff",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "村落北方峭壁深處浮出淡淡鏡光。兩側沒有門。",
            },
            {
                "id": "fact.character.middleFingerMetal",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "破開鏡界後，右手中指也已金屬化。短刃尚未現形。",
            },
            {
                "id": "fact.character.closedMirror",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "閉合後的鏡界無法立即再次開啟。原路返回失敗。",
            },
            {
                "id": "fact.character.whiteRockMarks",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "兩根金屬手指扣入黑岩，留下兩道細白裂痕。原因仍不清楚。",
            },
            {
                "id": "fact.character.luluLightPause",
                "layer": "character",
                "knownBy": ["char.shirada"],
                "revealFlag": None,
                "text": "雨水落到月之石時，她身上的淡藍流光短暫停住。她本人沒有察覺。",
            },
            {
                "id": "fact.character.workedStone",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "黑岩凹陷裡有平行切痕與金屬樁。判斷有人修過。誰修的，仍不知道。",
            },
            {
                "id": "fact.character.oldClimbPath",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "岩壁上有人工落腳位與殘階。上面有路。",
            },
            {
                "id": "fact.character.eggFound",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "岩縫裡取出一顆灰白色蛋形物。沒有聲音，也沒有熱度。",
            },
            {
                "id": "fact.character.unreadClimbMarks",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "舊道上有殘缺刻線。她說不出讀法。",
            },
            {
                "id": "fact.character.distantEast",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "東方似有島影、彎月輪廓與極小白影。是不是陸地，不知道。",
            },
            {
                "id": "fact.character.highPlatform",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "抵達高位平台。舊道指向遠方人工黑影。那裡是什麼，尚未確認。",
            },
            {
                "id": "fact.character.mapDrawn",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她在石板上畫出方位。看不清的遠景只留缺口記號。",
            },
            {
                "id": "fact.character.jessicaUnconfirmed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "傑西卡這個名字再次浮現。她認真去想反而想不起來。身分關係仍不清楚。",
            },
            {
                "id": "fact.character.moonStoneRecordsMap",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石以極細銀紋記下石板上的方向與線條。銀紋很快隱去。",
            },
            {
                "id": "fact.character.recordSelective",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她說記錄要挑選。留下來不等於看得懂，不懂也不能亂改。",
            },
            {
                "id": "fact.character.recorderConcept",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她說能把事物留下來、不讓世界忘掉的人，才叫記錄者。她說自己那時只是研究學徒。",
            },
            {
                "id": "fact.character.memoryBreak",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她的回憶停在送交資料之後。送去哪裡，想不起來。",
            },
            {
                "id": "fact.character.recentMarks",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "舊道上有新近扭曲的金屬樁與刮痕。是誰留下的，仍不知道。",
            },
            {
                "id": "fact.character.fogFriction",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "斷崖迷霧下傳來極輕摩擦。霧下是什麼，看不見。",
            },
            {
                "id": "fact.character.repairLayers",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "殘牆有多層修補。不同時代的石料與金屬樁疊在一起。",
            },
            {
                "id": "fact.character.crackPassNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她無意識叫出裂痕關。為什麼叫這個名字，她想不起來。",
            },
            {
                "id": "fact.character.placeAndThing",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她說記錄不是不能看，只是要有地方，還要有東西。後面想不起來。",
            },
            {
                "id": "fact.character.scorchMarks",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "牆基有焦痕與刮痕。是否被燒過，沒有下結論。",
            },
            {
                "id": "fact.character.arrivedCrackPass",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "兩人抵達裂痕關坍塌巨門。門後仍有更深的牆影。",
            },
            {
                "id": "fact.character.defenseHoles",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "外層防區的孔洞與深槽都朝向坍塌巨門。用途仍不清楚。",
            },
            {
                "id": "fact.character.sawTempleAgain",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "內牆缺口外再次看見懸浮神庭。蛋形物沒有反應。",
            },
            {
                "id": "fact.character.memoryRecallName",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她把觸碰古物後看見舊事暫稱為記憶回溯，並說不一定對。",
            },
            {
                "id": "fact.character.innerWallDamage",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "內牆有近期擦痕。金屬樁被整根壓入牆體。",
            },
            {
                "id": "fact.character.possibleBarracks",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "半塌建築裡有成排石床。是否曾是軍營，只能說可能。",
            },
            {
                "id": "fact.character.wallFigure",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "更深處高牆上有一道身影。距離太遠，看不清模樣。",
            },
            {
                "id": "fact.character.blackWall",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "外層修補停在一道黑色牆體之外。黑牆是誰建的，不知道。",
            },
            {
                "id": "fact.character.corridorFigure",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "狹縫後的長廊上有人走過。對方或許察覺了這邊，卻沒有過來。",
            },
            {
                "id": "fact.character.unreadablePlaque",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "低牆上的薄牌兩人都看不懂。字跡不算舊。",
            },
            {
                "id": "fact.character.blackWallSealed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "黑牆上看得到門的輪廓，卻沒有鎖孔與把手。如何進入，不知道。",
            },
            {
                "id": "fact.character.potteryFound",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "雨水沖開灰泥後，暗格裡有五枚陶片。",
            },
            {
                "id": "fact.character.readOldScript",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "兩人都能讀陶片上的祀月文字。認得這些字，卻想不起在哪裡見過。",
            },
            {
                "id": "fact.character.noSuccessor",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "陶片寫著後任未至。若無人接替，勿使記錄留在雨中。",
            },
            {
                "id": "fact.character.twoCalendars",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "石碑與陶片用了不同紀年。中間過了多久，不知道。",
            },
            {
                "id": "fact.character.moonStoneSilverPottery",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石以極細銀紋記下陶片。銀紋隨後沉下。",
            },
            {
                "id": "fact.character.metScavengers",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "在北側外防遇見兩名拾荒者。他們說自己只是來拾荒。",
            },
            {
                "id": "fact.character.newEraYear",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "對方說薄牌是新世通用文字，並念出當代年號。筆畫仍然不認識。",
            },
            {
                "id": "fact.character.oldCalendarUnused",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "對方說陶片上的舊曆早就不用了。牆裡的字能讀，薄牌的字不能讀。",
            },
            {
                "id": "fact.character.plaqueRecorded",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石浮起極細銀紋，把薄牌文字短暫映了一遍。含義仍讀不出。",
            },
            {
                "id": "fact.character.eggStillUnnamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她堅持那顆灰白之物是蛋。對方說像石頭。物種與來源仍不知道。",
            },
            {
                "id": "fact.character.lockeJenny",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "拾荒的兩人名叫洛克與珍妮。",
            },
            {
                "id": "fact.character.fingerExposed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "起身時披風滑開，銀白色食指露了出來。",
            },
            {
                "id": "fact.character.mechanizedWord",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "珍妮把露出的手指稱作機械化。這個詞此前沒有聽過。",
            },
            {
                "id": "fact.character.leftCrackPass",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "四人走出裂痕關外牆缺口。牆垛上的人影沒有再出現。",
            },
            {
                "id": "fact.character.templeLamp",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "關外看見神庭最高處有一格燈亮起。為何亮起，不知道。",
            },
            {
                "id": "fact.character.borderCityRoad",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "最深的車轍通往邊境之城。洛克與珍妮的家不在城裡。",
            },
            {
                "id": "fact.character.hideHandInTown",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "洛克提醒到了有人的地方，別讓人看見那隻手。",
            },
            {
                "id": "fact.character.halfRation",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "把乾糧分成兩半。一半留下，一半交給洛克與珍妮。",
            },
            {
                "id": "fact.character.wagonParts",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "貨車上的金屬殘件，構造和觀測塔裡見過的很像。",
            },
            {
                "id": "fact.character.gilNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "城外攤販說背包要兩吉爾，並稱吉爾是金幣。身上沒有。",
            },
            {
                "id": "fact.character.packByRepair",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她修好護袋與肩帶，換到一只灰褐色背包。蛋形物改放進背包。",
            },
            {
                "id": "fact.character.clothWrapped",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "右手食指與中指已用灰布纏住。風吹開披風時，看起來像受傷的手。",
            },
            {
                "id": "fact.character.manyRaces",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "南門前看見矮人、獸耳守衛與精靈。",
            },
            {
                "id": "fact.character.valzanNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "守衛喊出瓦爾贊南門。城門石牌仍然讀不懂。",
            },
            {
                "id": "fact.character.eastSlopeBounty",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "旁人轉述東坡兩頭機械生命的懸賞合計八百吉爾。榜上文字仍讀不懂。",
            },
            {
                "id": "fact.character.ironBeastPoster",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "舊榜上畫著鐵基獸。旁人說那是上一次百年暴走留下的東西。",
            },
            {
                "id": "fact.character.erosionNotice",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "紅框告示被稱作侵蝕通報。旁人叫孩子別碰。",
            },
            {
                "id": "fact.character.noGuildYet",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "沒有隊伍，也沒有公會登記。只是在旅行。",
            },
            {
                "id": "fact.character.freeGuildAndCup",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "旁人提到弗里公會，並指向掛裂杯木牌的酒館。尚未進城。",
            },
            {
                "id": "fact.character.bountyRecorded",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石對準懸賞榜時浮出極細銀光。榜上文字仍無法閱讀。",
            },
            {
                "id": "fact.character.enteredValzan",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "從南門進入瓦爾贊。無法閱讀的告示可以先記住。",
            },
            {
                "id": "fact.character.unreadCitySigns",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "瓦爾贊主街的招牌一個字也認不出。",
            },
            {
                "id": "fact.character.beastkinBranchUnknown",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "灰耳女人問她是哪一支獸靈。她說不知道。",
            },
            {
                "id": "fact.character.mealPriceFour",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "裂杯雙人餐要四吉爾。身上沒有錢。",
            },
            {
                "id": "fact.character.sewedForMeal",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她以縫補換得兩碗燉肉與一份麵餅。",
            },
            {
                "id": "fact.character.heardRecommendation",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "酒館裡有人說沒有推薦信進不了弗里公會。",
            },
            {
                "id": "fact.character.oldManRecorderTalk",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "裂杯裡的老人說，是不是記錄者留下的，不是看一張告示就能斷定。",
            },
            {
                "id": "fact.character.moonStoneGleamCup",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石從衣襟滑出半截，反光只亮了一瞬。",
            },
            {
                "id": "fact.character.oldManIsElf",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "那位老人是精靈族。他說沒有久到什麼都能親眼見過。",
            },
            {
                "id": "fact.character.eggStillQuiet",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "蛋形物仍固定在背包裡，沒有任何動靜。",
            },
            {
                "id": "fact.character.moonStoneFromMentor",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "她說月之石是導師送的成人禮物。",
            },
            {
                "id": "fact.character.unreadRubbing",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "拓本上的古字她沒見過。殘缺陣圖她看得懂一部分。",
            },
            {
                "id": "fact.character.arrayMicroglow",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "節點轉向後，月之石掠過極細微光，隨即熄滅。",
            },
            {
                "id": "fact.character.arrayKeepsStructure",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "殘卷記載晶石曾保存陣式結構，不為古陣供能。",
            },
            {
                "id": "fact.character.jessicaUnconfirmedStill",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "接近也不能證明殘卷裡的記錄者就是她的導師。",
            },
            {
                "id": "fact.character.jessicaNamedInScroll",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "殘卷記載那位記錄者叫傑西卡。是否即為她的導師，此刻仍不能證明。",
            },
            {
                "id": "fact.character.autherveinNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "老人自報奧瑟維恩。公會的事他幫不上忙。",
            },
            {
                "id": "fact.character.dwarfSawArm",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "路口的矮人看過收攏的右臂，沒有追問。",
            },
            {
                "id": "fact.character.guildNeedsLetter",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "正式接委託需要推薦信或轉籍文件。現在不能受理。",
            },
            {
                "id": "fact.character.jobsCannotSwap",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "大廳裡各職各管一段。開鎖、解封、治療不能互換。",
            },
            {
                "id": "fact.character.guildNoticeUnread",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "公會告示文字仍看不懂。先記下。",
            },
            {
                "id": "fact.character.eckhartNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "矮人自報艾卡爾特。她報露露納德。當時沒有報出這邊的姓名。",
            },
            {
                "id": "fact.character.sightingsDiffer",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "鐵基獸目擊的時間與位置對不上。",
            },
            {
                "id": "fact.character.bountyRangeExpanded",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "新告示換上後，旁人說異常範圍擴到外圍。文字仍讀不懂。",
            },
            {
                "id": "fact.character.templeAtDusk",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "暮色裡仍能遠望曙光神庭的淡金色輪廓。",
            },
            {
                "id": "fact.character.noLetterNoTransfer",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "推薦信與轉籍文件兩樣都沒有。",
            },
            {
                "id": "fact.character.nodeChartRecorded",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "月之石記下節點圖。晶石浮起細微光澤，很快恢復平靜。",
            },
            {
                "id": "fact.character.mentorMemoryGap",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "傑西卡是否就是她的導師，此刻仍不能證明。最後一次見面送去哪裡，她想不起來。",
            },
            {
                "id": "fact.character.thunderWolfNamed",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "雷狼是獨立登記的民間傭兵團。他們不照公會推薦制度收人。",
            },
            {
                "id": "fact.character.escortSixty",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "護送從二十吉爾漲到六十，仍找不著隊伍。",
            },
            {
                "id": "fact.character.eckhartThirdMeet",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "在雷狼駐地第三次遇見艾卡爾特。以左手握手。",
            },
            {
                "id": "fact.character.redLightRescue",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "救人時右手亮起赤紅細光。護角缺了一小塊。不知其原理。",
            },
            {
                "id": "fact.character.rescueNotJoin",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "救人不能代替入團規矩。下午再來。",
            },
            {
                "id": "fact.character.fingersStillMetal",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "右手兩指仍是銀白金屬。指尖灰布已經焦捲。",
            },
            {
                "id": "fact.character.noGilForCloth",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "要買布條，身上沒有吉爾。",
            },
            {
                "id": "fact.character.claspTwoGil",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "舊鐵扣被估兩吉爾。舊銅扣沒有出手。",
            },
            {
                "id": "fact.character.auctionWatched",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "廣場建築門楣嵌著黃銅天平。沒有進去。",
            },
            {
                "id": "fact.character.embroideryUnknown",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "灰耳女人說腰帶針路認不準，不會亂說是哪一支。",
            },
            {
                "id": "fact.character.visitorRegistered",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "在雷狼名冊留下姓名。先登記，再跑短差。",
            },
            {
                "id": "fact.character.ginardoAskedLight",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "吉納爾多提起護角碎前好像亮過紅光。尚未確認那是什麼。",
            },
            {
                "id": "fact.character.stillVisitors",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "名冊留下。班排開了再談。此刻仍是訪客，尚未入團。",
            },
            {
                "id": "fact.character.wolfMemberMissing",
                "layer": "character",
                "knownBy": ["char.shirada", "char.lulunarde"],
                "revealFlag": None,
                "text": "哨站回報又有人失蹤。這次是雷狼傭兵團的人。",
            },
        ],
        "characters": [
            {
                "id": "char.shirada",
                "names": ["希拉達・奧克托", "希拉達"],
                "roleKnown": {
                    "memory": "失憶",
                    "handedness": "左撇子",
                    "eyes": "蒼藍色瞳孔",
                },
                "authorOnly": {
                    "title": "最後的旅者、弒月者；正文早期不直接使用。",
                },
            },
            {
                "id": "char.lulunarde",
                "names": ["露露納德", "露露"],
                "roleKnown": {
                    "appearance": "棕色長髮、翠綠眼、貓耳與尾巴",
                    "item": "攜帶月之石及灰白色蛋形物",
                },
                "authorOnly": {
                    "life": "本人不知道自己已死",
                },
            },
        ],
        "items": [
            {
                "id": "item.eggShaped",
                "playerVisibleName": "蛋形物",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.moonStone",
                "playerVisibleName": "月之石",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.badge30101",
                "playerVisibleName": "編號30101徽章",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.potteryShards",
                "playerVisibleName": "五枚陶片",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.travelPack",
                "playerVisibleName": "灰褐色背包",
                "trueCategory": None,
                "authorOnly": False,
            },
            {
                "id": "item.grayCloth",
                "playerVisibleName": "灰布",
                "trueCategory": None,
                "authorOnly": False,
            },
        ],
    }
    write_json(RES / "bible/bible.json", bible)

    write_json(
        RES / "locale/zh-Hant/ui.json",
        {
            "appTitle": "月矢",
            "newGame": "新遊戲",
            "continueGame": "繼續",
            "chapterOverview": "章節總覽",
            "journal": "記錄本",
            "save": "存檔",
            "load": "讀檔",
        },
    )


if __name__ == "__main__":
    main()
