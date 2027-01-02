# 《月矢》（MA-GAME）專案工程交接文件

- **文件用途**：工程與專案現況交接文件（非遊戲劇本或設定補遺）
- **整理基準日期**：2027-01-01（UTC+9）
- **基準倉庫與分支**：[`xeadar/MA-GAME`](https://github.com/xeadar/MA-GAME)，基於 `main` 分支提交 `e6ff29d`（Merge PR #7）
- **專案擁有者與協作**：專案擁有者為塔主（`siTa2K`），日常需求與驗收透過 Grok Bot 主助理「吹吹」轉達與統籌；回報、文件與遊戲內文案預設使用標準書面繁體中文。
- **查證與標註原則**：
  - 本文件所有技術細節均以本倉庫 `main`（`e6ff29d`）原始碼／JSON／Git 歷史、GitHub PR #1～#8 紀錄，以及 Project store（`/cursor/stores/bc-01a2a212-994a-71cf-907f-bcfed8ac4860/`）既有文件實地核對。
  - 來自協調紀錄但倉庫與 Project store 無獨立檔案可複查的項目，一律明確標註來源；任何未直接查證或尚未定案之細節，均標註「未確認」或「留白」，不作推測或補寫。
  - 涉及《月矢》世界觀與角色設定時嚴守原檔原則，不編造未定稿劇情。

---

## 目錄

1. [一、已完成里程碑與交付內容](#一已完成里程碑與交付內容)
2. [二、重要的設計決定與原因](#二重要的設計決定與原因)
3. [三、踩過的坑、失敗過的做法與解決方式](#三踩過的坑失敗過的做法與解決方式)
4. [四、目前 JSON 內容、ID 系統、Python 工具與 Swift 核心結構說明](#四目前-json-內容id-系統python-工具與-swift-核心結構說明)
5. [五、尚未完成項目與已知問題](#五尚未完成項目與已知問題)

---

## 一、已完成里程碑與交付內容

### 1.1 前置階段：倉庫清空、Drive 唯讀盤點與總藍圖

1. **倉庫遷移與清空（PR #1）**
   - 倉庫原名為 `xeadar/H3-Kaggle-Bridge`（見 [PR #1](https://github.com/xeadar/MA-GAME/pull/1) 本文記載與先前提交紀錄），經塔主確認後由 PR #1 清空原有 `H3-Kaggle-Bridge` 檔案（含原 `.github/`、`control/`、`results/`、`.gitignore` 與原 `README.md`），僅留繁體中文 `README.md` 作為 MA 專案新起點，倉庫本體後續改名為 `xeadar/MA-GAME`。
2. **Google Drive 唯讀盤點與開工分析（2026-12-23）**
   - 依塔主指示全程唯讀 Google Drive `Moon Arrow` 根目錄（Drive ID：`10OF_-vd0NcKfjv6qwJ9j8Wc5lFoWVH8S`），完成以下盤點（詳見 Project store `docs/moon-arrow-analysis.md`）：
     - `General Outline and Setting`（`1m27X_jQmIuvTUoZUKcXnepTxcIU-Q-Ho`）：十份 Google 試算表全數讀畢（`第一卷_總綱`、`角色設定`、`文明系統`、`職業系統`、`神兵系統`、`機械系統`、`石柱系統`、`符文月亮`、`醒層系統`、`系統追查`）。
     - `Archive the working papers`（`1modCRAxrkl0gf1OIBlQ9AXyaz_eItaVJ`）：五份 `.docx` 底稿全文讀畢，涵蓋 Ch.00～Ch.25（每五章一檔，最後修改日期 2026-10-11 或 2026-10-18）。
     - `Images, Audio, and Video`：依塔主指示刻意跳過，全程未列出、未讀取。
3. **整體遊戲規劃總藍圖與塔主五項定案（2026-12-23）**
   - 產出總藍圖 `docs/moon-arrow-master-plan.md`（Project store 先產出提案版，倉庫版於 PR #2 依塔主定案回填第 5 節）與決策紀錄 `docs/moon-arrow-decisions.md`。

> **重要編號釐清**：`docs/moon-arrow-master-plan.md` 第 4 節原本以全卷 120 章規劃 **Milestone 1～10**（例如原藍圖 M5 為戰鬥落地、M6 為曙光神庭篇）。實際工程執行（`docs/moon-arrow-decisions.md` 與 PR #2～#7）則是將「第一大章／第一節（探索篇）Ch.00～Ch.25」拆為 **Milestone 1～6** 逐段交付。交接後續排程時請勿混淆兩套編號。

### 1.2 工程交付一覽（PR #1～#7）

所有時間皆已換算為 UTC+9。測試數以各 PR 實測紀錄與本倉庫現行程式碼核對。

| 里程碑 / 階段 | PR | 分支 | Head Commit | 合併 Commit（`main`） | 合併時間（UTC+9） | `swift test` 通過數 | 自動審查狀態（`chatgpt-codex-connector[bot]`） | 核心交付內容 |
|---|---|---|---|---|---|---|---|---|
| 倉庫清空 | [#1](https://github.com/xeadar/MA-GAME/pull/1) | `cursor/empty-repo-for-ma-5bad` | `ffd090d` | `dcab88e` | 2026-12-23 19:10:31 | — | 完成，無發現 | 移除 `H3-Kaggle-Bridge` 全數舊檔，建立新起點 `README.md` |
| Milestone 1 | [#2](https://github.com/xeadar/MA-GAME/pull/2) | `cursor/moon-arrow-milestone-1-0f14` | `c389c1c` → 修正 `088a046` | `bbf2dbc` | 2026-12-27 16:10:17 | 21 | 完成，提出 3 筆發現（1 P1、2 P2），已於 `088a046` 修正 | 長線引擎骨架 `MoonArrowEngine`、SwiftUI App `MoonArrow`（XcodeGen + `.xcodeproj`）、121 章索引與七大篇章、`v1.ch000`～`v1.ch001` 可玩開場、Ch.02～Ch.25 統一資料包、存檔遷移與知情邊界、倉庫 `docs/` 文件 |
| Milestone 2 | [#3](https://github.com/xeadar/MA-GAME/pull/3) | `cursor/moon-arrow-milestone-2-890c` | `4b3ebdb` | `eeb1be4` | 2026-12-27 16:20:46 | 29 | 失敗（用量上限） | `v1.ch002`〈鏡中的求救聲〉～`v1.ch005`〈遠方的燈火〉可玩探索，串通 Ch.00→Ch.05；露露脫困同行、Ch.03 想起姓名後切換視角、晶窟／巨械記錄讀取、藍色果實與巨械侵蝕事件、Ch.01 完成舊檔自動進 Ch.02 |
| Milestone 3 | [#4](https://github.com/xeadar/MA-GAME/pull/4) | `cursor/moon-arrow-milestone-3-2352` | `1beb406` | `12804aa` | 2026-12-27 16:41:21 | 37 | 失敗（用量上限） | `v1.ch006`〈侵蝕〉～`v1.ch010`〈機械共鳴〉可玩探索，串通 Ch.00→Ch.10；1.1% 侵蝕終端檢測、碑文古文、30101 徽章與無月天空、人形巡檢員職責遭遇、待命室共鳴、Ch.05 完成舊檔自動進 Ch.06 |
| Milestone 4 | [#5](https://github.com/xeadar/MA-GAME/pull/5) | `cursor/moon-arrow-milestone-4-5837` | `b712598` | `ebc6c56` | 2026-12-27 17:03:51 | 46 | 失敗（用量上限） | `v1.ch011`〈逃亡〉～`v1.ch015`〈裂痕關〉可玩探索，串通 Ch.00→Ch.15；巡檢追擊與破鏡界、右手中指金屬化、發現灰白色蛋形物、石亭記錄者概念、「地方＋東西」規則揭示與錯場中斷、抵達裂痕關坍塌巨門、Ch.10 完成舊檔自動進 Ch.11 |
| Milestone 5 | [#6](https://github.com/xeadar/MA-GAME/pull/6) | `cursor/moon-arrow-milestone-5-2757` | `882ccfd` | `20bab9f` | 2026-12-27 17:26:38 | 55 | 合併時進行中；合併後 72 秒（17:27:50）更新為完成，無發現 | `v1.ch016`〈邊境之門〉～`v1.ch020`〈懸賞榜〉可玩探索，串通 Ch.00→Ch.20；裂痕關外防、五枚祀月陶片（避開 1998 數字）、拾荒者洛克與珍妮、右手暴露與灰布纏裹、瓦爾贊南門與懸賞榜／文字斷層、Ch.15 完成舊檔自動進 Ch.16 |
| Milestone 6 | [#7](https://github.com/xeadar/MA-GAME/pull/7) | `cursor/moon-arrow-milestone-6-5879` | `dbcbcf5` | `e6ff29d` | 2026-12-27 17:48:40 | 65 | 完成（17:40:25），無發現 | `v1.ch021`〈裂杯〉～`v1.ch025`〈雷狼〉可玩探索，串通 Ch.00→Ch.25；瓦爾贊市區與裂杯酒館、奧瑟維恩查驗月之石、公會門檻與艾卡爾特三遇、貨車救人赤紅細光、雷狼訪客登記與失蹤通報、Ch.25 第一大章收尾畫面與存檔保留、Ch.20 完成舊檔自動進 Ch.21 |

- **模擬器實測與截圖佐證**：PR #2～#7 均在 PR 紀錄與 Project store `media/moon-arrow-m1/`、`media/moon-arrow-m1-review-fixes/`、`media/moon-arrow-m2/`～`media/moon-arrow-m6/` 留存 iPhone 27.2 模擬器實機操作截圖；`internal/` 留有 `moon-arrow-m1-implementation.md` 與 `moon-arrow-m6-implementation.md`（M2～M5 無獨立 `internal/` 紀錄檔）。
- **未合併 PR 備註**：GitHub 上另有一筆已關閉、未合併的 [PR #8](https://github.com/xeadar/MA-GAME/pull/8)（`Add mobile web preview for 《月矢》 Ch.00–Ch.25`，建立於 2026-12-27 18:24:20 UTC+9，分支 `cursor/web-preview-ch00-ch25-c89f`，Codex 審查回報有發現；關閉原因未確認，未進 `main`）。

### 1.3 獨立環境與 Unity 6.7 P0 驗證（未改動倉庫）

> **來源註明**：以下資訊來自專案協調紀錄（另開會話執行，未提交進 `xeadar/MA-GAME`，本倉庫與 Project store 無對應紀錄檔可供獨立複查，細節均以協調紀錄所載為限，其餘未提及細節標記為「未確認」）。

- **雲端 macOS 機驗證**：已確認環境為 macOS 26.6.2 (`arm64`)、Xcode 27.2（`/Applications/Xcode.app` 指向 `Xcode-27.2.app`），具備 iOS 26.5／27.2 模擬器。
- **塔主自託管 MacBook Pro**：macOS 15.7.7（Intel `x86_64`），僅安裝 Command Line Tools，無 Xcode 與 iOS 模擬器。
- **Unity 6.7 (`6000.7.1f1`) 空白 URP iOS P0 測試**（於 `/tmp/unity-p0-ios` 暫存目錄執行，未入庫）：
  - 成功匯出 Xcode 專案並以 `xcodebuild` 建置。
  - 於 iPhone 27.2 模擬器啟動約 13 秒後，在 FMOD／AURemoteIO 音訊初始化崩潰（雲端 Mac 模擬器無法初始化音訊輸出）。
  - 於 `ProjectSettings/AudioManager.asset` 設定 `m_DisableAudio: 1` 後，模擬器可穩定運行超過 5 分鐘並正常渲染場景。
  - 針對已存 macOS 環境 `bc609e53-feb9-11f1-88af-d6c969ff3bb3`，僅提出 `baseInstall` 建議設定（Unity Hub 4.0.4、Unity CLI 1.4.0、Editor `6000.7.1f1` + iOS 模組、固定 Xcode 27.2），**尚未儲存或啟用**；且 Unity 授權登入無法跨環境建置持久化，正式遊戲音訊在雲端模擬器上仍未驗證。

---

## 二、重要的設計決定與原因

### 2.1 塔主五項定案（2026-12-23）與未決項

載於 `docs/moon-arrow-decisions.md` 與 `docs/moon-arrow-master-plan.md` 第 5 節：

1. **玩法比重**：前期以敘事探索為主，故事鋪開後戰鬥才具分量。原因在於原著前段核心樂趣是同行、觀察、記錄中斷、侵蝕代價與知情差，而非立即導入數值升級或大型動作系統。
2. **戰鬥擴充位**：於長線引擎先行保留明確介面，後期接入。原因在於總綱 Ch.27（機械合圍）、Ch.29（第一次大型戰鬥、各職業出手）已明確規劃戰鬥節點，若前期不留介面，後期接入將被迫改動存檔與場景主結構。
3. **視角與知情邊界**：固定以希拉達為主視角，露露提供感知輔助；對玩家嚴格隱藏作者層真相，守住失憶與知情邊界。Ch.03 想起姓名以前，介面不得以「希拉達」自稱（目前顯示「視角：無名旅者」）。
4. **改編尺度**：忠實依《月矢》原著章回改編，嚴守 Google Drive 原檔，不編造未定稿內容；查不到或尚未定稿處一律留白。
5. **第一批可玩範圍**：Ch.00～Ch.25 全段構成遊戲「第一大章／第一節（探索篇）」，但引擎自第一天起即按第一卷 120 章、七大篇章與未來加章建置，將「內容投放進度」與「引擎系統上限」解耦。

**仍待裁定項目**（見 `docs/moon-arrow-decisions.md`）：
- 原總藍圖第 6 項：「第一卷是否走到現代瓦爾贊才算對外可玩」尚未另案拍板。
- 正式對外發佈究竟採用現行底稿，或採用總綱標示已完成之後續封存正文版本，尚待指定（目前可玩 26 章 `contentStatus` 均標為 `draft`）。

### 2.2 120 章、七大篇章的長線資料驅動設計

- **穩定章節 ID**：第一卷採 `v1.ch000`～`v1.ch120`（共 121 章，涵蓋 Ch.00 楔子至 Ch.120），後續卷次預留 `v2.ch001` 起，不重編舊編號。
- **七大篇章結構**（對應 `volumes/v1/catalog.json` 與總綱 `MA-V1-001`）：
  - `v1.arc.01` 序篇（Ch.00～02）
  - `v1.arc.02` 輪迴裂隙篇（Ch.03～15）
  - `v1.arc.03` 裂痕關篇（Ch.16～35）
  - `v1.arc.04` 曙光神庭篇（Ch.36～60）
  - `v1.arc.05` 觀月塔篇（Ch.61～95）
  - `v1.arc.06` 觀月神殿篇（Ch.96～115）
  - `v1.arc.07` 卷末保留（Ch.116～120，內容未定稿）
- **三維誠實狀態模型**（`Models/ContentStatus.swift`）：
  - `ContentStatus`：`sealed` / `draft` / `outline` / `reserved`
  - `BodyAccess`：`draft` / `unavailable` / `outlineOnly` / `reserved`
  - `PlayableState`：`playable` / `indexedNotInteractive` / `bodyUnavailable` / `outlineSlot` / `reservedSlot`
  - 載入器 `BundleContentLoader` 在執行期強制校驗：`outline` 或 `reserved` 章節若帶有 `playableScriptPackId` 或 `isPlayable == true` 會直接拋出 `ContentLoadingError.outlineChapterHasPlayableScript`。缺章（如 Ch.26／Ch.27）於介面誠實標示「正文未接入」，絕不生成替代對白。
- **模組分層解鎖藍圖（L0～L8）**：總藍圖將十份設定表收束為 L0（知情與敘事核）至 L8（醒層），所有後期系統（職業轉職、神兵月書／月瞳／裂月槍／月蝕完整體／月矢、八柱試煉、符文月亮後段、醒層假醒）均由旗標控制解鎖，而不綁定寫死章號。

### 2.3 作者層／角色層／玩家層知情邊界

- `KnowledgeLayer` 分為三層：`author`、`character`、`player`。
- **隔離機制**：
  - `bible.json` 允許預先收錄 `layer: "author"` 的真相條目（現存 5 筆：`fact.author.eighthPillarIsRift`、`fact.author.luluDeceased`、`fact.author.jessicaIsMentor`、`fact.author.moonCoreTianYin`、`fact.author.eggUnknown`），但 `KnowledgeBoundary` 與 `GameSession.revealFacts` / `experiencedFactIdsForCodex` 一律強制排除所有 `author` 層條目，永不進入記錄本或圖鑑「當下可知」。
  - `character` 層事實必須同時滿足「角色已親歷（經熱點／行動的 `revealsFactIds` 寫入 `experiencedFactIds` 或回推已親歷記錄）」且「`revealFlag`（若有）成立」才會顯示。
  - 記錄本 `JournalView` 只呈現 `experienced == true` 的已親歷記錄，避免全知圖鑑劇透原著。
- **同行與稱謂邊界**：
  - 希拉達於 Ch.03 觸發 `ch03.rememberedName` 前，`viewpointLabel` 為「視角：無名旅者」，隊伍為 `char.unknownTraveler`；想起姓名後 `ChapterProgress.syncParty` 才將隊伍替換為 `char.shirada`。
  - 露露於 Ch.02 晶柱脫困觸發 `lulu.present` 後才加入 `save.party`（`char.lulunarde`）。

### 2.4 「地方＋東西」讀取規則與記錄鐵律

- 依石柱與醒層原檔鐵律「**不創造、不修改、不補完**」，缺失內容只表現為空白、斷句、失聲、模糊、想不起或中斷。
- `PlaceAnchorReader.read(...)` 強制檢查三條件：
  1. `placeMatched`：`currentPlaceId == definition.placeId`（必須身處對應場域）
  2. `anchorHeld`：`inventory.contains(definition.anchorItemId)`（必須持有對應錨點物件，如 `item.moonStone` 或 `item.badge30101`）
  3. `moonStoneOK`：`moonStonePresent || inventory.contains("item.moonStone")`（必須具備記錄媒介月之石）
- **結果表現**：
  - 條件滿足：回傳 `.recorded`，保留原檔殘句，凡 `fragment.missing == true` 且空字串者以 `……` 顯示，不補全原句。
  - 條件不足：回傳 `.interrupted`，僅保留首句殘片加 `……`，並依缺失類型給出明確中斷原因（缺媒介、缺場域、缺錨點、兩者皆缺）。

### 2.5 原著設定紅線與原檔／輔助索引衝突裁定

盤點過程中發現多項輔助索引（`03-moon-arrow.md`）或早期底稿用詞與 Drive 現行設定表衝突，專案一律採「**Drive 原檔優先**」裁定（詳見 `docs/moon-arrow-analysis.md` 與 `docs/moon-arrow-decisions.md`）：

| 議題 | 索引／底稿舊寫法 | Drive 現行原檔／遊戲裁定 | 遊戲內驗證方式 |
|---|---|---|---|
| 希拉達瞳色 | 索引寫「淺藍瞳」 | 角色設定與系統追查 A01 為「蒼藍色」 | 劇本與 `bible.json` 一律作蒼藍 |
| 第二個月亮核心名稱 | 索引寫「天引（TianYin）」 | 神兵與符文月亮原檔一律作「天音」；且屬作者層真相 | 單元測試明文禁止玩家可見文本出現「天引」或「天音」 |
| 正文進度與 Ch.27 章名 | 索引寫 Ch.27 計畫標題《暴走前兆》 | 第一卷總綱原檔為 Ch.27《補路》（進行中）、Ch.28《封關》 | `catalog.json` 依總綱原檔採《補路》與《封關》 |
| 石柱系統檔案來源 | 系統追查 F07 指向舊 `.xlsx` | 以 2026-12-15 建立的原生試算表為準 | 規劃文件以原生試算表為準 |
| 灰白色攜帶物稱呼 | Ch.13 底稿露露曾稱「龍蛋」 | 系統、設定層、圖鑑與記錄本只稱「蛋形物」，不實錘為龍蛋 | 單元測試驗證玩家可見輸出不含「龍蛋」，`item.eggShaped` 顯示名為「蛋形物」 |
| 月之石反應 | 禁止寫「發熱」（Ch.04 底稿發熱對象為右手食指，非月之石） | 月之石反應只許銀紋／微光／反光，嚴禁「發熱」 | 單元測試逐句掃描含「月之石」之文本不得含「發熱」 |
| 祀月曆 1998 與露露身世 | 作者層定案（露露於祀月曆 1998 死亡、傑西卡＝導師） | 對玩家嚴格隱藏；Ch.17 陶片文案不寫入「1998」數字，只寫另一種曆法與兩種紀年；新世曆年號只寫「當代年號」 | 單元測試掃描 Ch.00～Ch.25 玩家可見文本不得含「已死」、「1998」、「傑西卡即」、「祀月曆」 |

### 2.6 預留協定介面設計

引擎已抽出可替換協定，確保後期接入戰鬥、音訊與 2D／3D 演出時不改動存檔主結構與 `GameSession` 核心：

| 引擎現行協定名稱（Swift） | 現行預設實作 | 總藍圖原提案名 | 備註 |
|---|---|---|---|
| `CombatModuleProtocol` | `ReservedCombatModule` | `CombatResolving` | 定義 5 種 `EncounterMode`（`observe` / `avoid` / `coreStop` / `partyClash` / `trialRecord`），預設回傳 `resolved: false`「戰鬥擴充位尚未接入。」 |
| `AudioPresentationProtocol` | `SilentAudioPresentation` | `AudioServing` | 提供 `playCue(_:)` 與 `stopAll()`，因影音夾未讀先採靜音空實作 |
| `ScenePresentationProtocol` | `TextScenePresenter` | `ScenePresenting` | 定義 `ScenePresentationKind`（`text` / `sprite2D` / `scene3D`），缺資源時回退文字 |
| `ContentPackLoading` | `BundleContentLoader` | `ContentPackLoading` | 負責載入 `manifest.json`、目錄、正典、劇本與資料包 |
| `SaveMigrating` | `SaveMigrator` | `SaveMigrating` | 負責舊版存檔探測與升級至現行 schema |

> 註：總藍圖原列的 `MediaServing` 尚未於 `MoonArrowEngine` 建立對應 Swift 協定。

### 2.7 存檔結構與版本遷移設計

- **只存狀態、不嵌劇本**：`SaveGame`（`currentSchemaVersion = 1`、`currentEngineVersion = "0.1.0"`）僅保存章節／場景／節拍 ID、旗標、隊伍、道具、親歷記錄、親歷熱點與事實 ID、侵蝕狀態、已解鎖神兵形態、預留的 `jobState` / `guildState` / `encounterOutcomes`、`completedChapterIds`、`settings` 與 `legacy` 字典。
- **向下相容與遷移鏈**：
  - `SaveMigrator.migrate(data:)` 先嘗試以現行 schema v1 解碼；失敗則以 `VersionProbe` 探測 `saveSchemaVersion`（缺省視為 0），將 `SaveGameV0`（整數 `chapter`、無知情欄位）遷移為 v1，並將舊值記於 `legacy["migratedFrom"] = "0"`、`legacy["v0.chapter"]`，同時呼叫 `ChapterProgress.applyDefaultEntry` 落到該章有效入口。不支援的未來版本則拋出 `SaveError.unsupportedSchema(version)`。
  - `SaveGame.init(from:)` 對後期增補的 `experiencedFactIds` 採 `decodeIfPresent ?? []`，確保 v1 早期存檔仍可無痛讀取。
- **跨里程碑舊檔平滑接續**：`GameSession.restore(_:)` 會呼叫 `ChapterProgress.normalize(&save, content:)`，若玩家存檔停在「已完成章節」且下一章在新版已開放為 `isPlayable`（例如完成 Ch.05 的舊檔在新版讀入），會自動推進至下一章入口並校正場景與隊伍，確保每次加章均不毀舊檔。

---

## 三、踩過的坑、失敗過的做法與解決方式

### 3.1 PR #2（Milestone 1）自動審查揭露的 3 筆實作缺陷與修法

PR #2 初版提交（`c389c1c`）經 `chatgpt-codex-connector[bot]` 審查抓出 3 項實質缺陷，於修正提交 `088a046` 全數修復並追加回歸測試：

1. **【P1】記錄讀取示範污染玩家主 Session 與正式存檔槽**
   - **問題**：原 `AppModel.attemptSampleRead` 直接對玩家 live `session` 呼叫 `restore(modifiedPlace(...))` 覆寫地點與道具（例如「無月之石」示範會清空整個背包，「成功樣本」會把 Ch.02 地點與月之石塞進開場存檔），隨後又呼叫 `persistIfPossible()` 寫入正式存檔槽 `slot1.json`，從標題頁進來甚至會覆蓋舊進度。
   - **解法**：新增純函式結構 `RecordReadSample.evaluate(content:recordId:placeId:inventory:)`，僅依傳入的場域與道具透過 `PlaceAnchorReader` 獨立判定，完全不觸碰 `session` 與 `FileSaveStore`，並新增 `PlaceAnchorReadTests.sampleReadDoesNotMutatePlayerSessionOrSaveSlot`。
2. **【P2】schema-0 舊存檔遷移只改章號，場景與地點殘留 Ch.00 導致卡死**
   - **問題**：`SaveMigrator.migrateV0` 以 `SaveGame.newGame()` 為底，只把 `chapterId` 改為 `v1.ch001`，但 `sceneId` 與 `currentPlaceId` 仍殘留 `scene.ch000.wedge`／`place.ch000.wedge`；`GameSession.restore` 也未校正，導致讀檔後 `currentScene()` 找不到場景，畫面無熱點與行動而無法推進。
   - **解法**：抽出 `ChapterProgress.applyDefaultEntry(to:)` 於遷移時同步寫入對應章節的合法起始場景與地點，並於 `GameSession.restore` 執行 `ChapterProgress.normalize(&save, content:)` 校正不屬於當前章節的場景；於 `SaveMigrationTests` 補上「還原遷移檔後實際操作推進至骨原」與「修復錯置場景」測試。
3. **【P2】圖鑑親歷比對命名空間不一致，角色層事實永遠無法顯示**
   - **問題**：`GameSession.visibleCodexFacts()` 原本將 `save.records.map(\.id)`（`journal.*`）與 `save.experiencedHotspotIds`（`hotspot.*`）傳給 `KnowledgeBoundary.visibleFacts(...)`，但 `bible.json` 內事實 ID 皆為 `fact.*`，命名空間完全對不上，導致調查 `hotspot.ch001.hands` 後記錄本有紀錄，圖鑑「當下可知」卻始終不顯示 `fact.character.noMemory`。
   - **解法**：在 `HotspotDefinition` 與 `SceneAction` 新增 `revealsFactIds: [String]`（並實作自訂 `init(from:)` 預設為 `[]` 以相容既有 JSON），於 `SaveGame` 新增 `experiencedFactIds: [String]`，並在 `GameSession` 實作 `revealFacts(_:)` 與 `experiencedFactIdsForCodex()`（同時相容舊存檔從已親歷熱點／記錄反推 `revealsFactIds`，且仍剔除作者層 ID）；補上 `KnowledgeBoundaryTests.inspectingHandsRevealsCharacterMemoryFact`。

### 3.2 原著底稿與設定表衝突、Ch.13「蛋形物」旁白核對

- **Ch.13 發現當下旁白與稱呼節奏**：
  - 依協調紀錄並經實地核對本倉庫 `Resources/volumes/v1/scripts/ch013.json`：
    - `hotspot.ch013.findEgg`（熱點名「岩縫裡的灰白物」）的 `inspectText` 沿用底稿寫法，發現當下稱「一顆灰白色的東西」；`hotspot.ch013.pullEgg` 亦寫「那顆灰白色東西」，希拉達連稱兩次「石頭」之後，於 `action.ch013.startClimb` 起改稱「蛋形物」。
    - 同時間，記錄本（`journalTitle`／`journalBody`）、`bible.json`（`item.eggShaped` 的 `playerVisibleName` 與 `fact.character.eggFound`）與設定層均稱「蛋形物」，玩家可見資源完全未出現「龍蛋」。
  - **後續注意**：若塔主要求發現當下的旁白（`inspectText`）也改為直接稱「蛋形物」而不沿用底稿原句，須另開修正 PR（目前尚未提出修正）。
- **Ch.17 陶片紀年避開「1998」**：Ch.17 底稿原讓角色讀出年份，但為嚴守「不向玩家洩露作者層祀月曆 1998」紅線，可玩劇本刻意不寫該數字，僅以「另一種曆法與兩種紀年」呈現（見 `docs/moon-arrow-decisions.md` 與 `Milestone5BoundaryAndSaveTests`）。
- **Ch.04 食指「發熱」與月之石禁寫「發熱」的區隔**：Ch.04 觸碰藍色果實後「右手食指劇烈發熱」屬於侵蝕反應（`ErosionTracker`），對象並非月之石；為免混淆，測試採「篩選包含『月之石』之語句不得含『發熱』」精準守住紅線。

### 3.3 自動審查配額與非同步時序問題

- 倉庫掛載了 `chatgpt-codex-connector[bot]`，但無 GitHub Actions CI。
- **PR #3、#4、#5**（2026-12-27 16:19～17:03 UTC+9）：連續開出三個 PR 時均觸發 Codex 帳號用量上限（`You have reached your Codex usage limits for code reviews`），自動審查失敗未產出建議。
- **PR #6**（2026-12-27 17:26:38 UTC+9 合併）：合併當下自動審查仍顯示進行中，實際於合併後 72 秒（17:27:50 UTC+9）才更新為完成且無發現。
- **PR #7**（2026-12-27 17:48:40 UTC+9 合併）：自動審查在合併前完成（17:40:25 UTC+9）且無發現。
- **實務啟示**：後續密集交付 PR 時，不可單純依賴 Codex bot 作為唯一品保關卡，仍需靠本機 `swift test`、`xcodebuild` 與模擬器實測，或補建 GitHub Actions CI。

### 3.4 Unity 6.7 iOS 模擬器 FMOD／AURemoteIO 音訊崩潰（協調紀錄）

- **坑**：在雲端 macOS 機上以 Unity `6000.7.1f1` 匯出空白 URP iOS 專案並於 iPhone 27.2 模擬器執行時，啟動約 13 秒即在 FMOD／AURemoteIO 音訊初始化崩潰，原因是雲端 Mac 模擬器環境無法初始化音訊輸出裝置。
- **暫時解法**：在 `ProjectSettings/AudioManager.asset` 將 `m_DisableAudio` 設為 `1`，可避開音訊初始化並穩定渲染運行超過 5 分鐘。
- **遺留限制**：該方案僅能驗證渲染與基本執行，正式遊戲音訊仍無法在雲端模擬器上驗證；且此測試僅存在於 `/tmp/unity-p0-ios`，未進入本倉庫。

### 3.5 跨機器開發環境差異（協調紀錄與本機設定）

- **雲端機 vs 自託管機**：雲端 macOS VM 為 Apple Silicon (`arm64`)、macOS 26.6.2、Xcode 27.2 與 iOS 26.5／27.2 模擬器；塔主自託管 MacBook Pro 為 Intel `x86_64`、macOS 15.7.7，僅裝 Command Line Tools，**無 Xcode 與 iOS 模擬器**，因此所有 Xcode／iOS 模擬器建置與驗證均須在雲端 macOS 環境執行。
- **Unity 環境提案與授權限制**：已針對雲端環境 `bc609e53-feb9-11f1-88af-d6c969ff3bb3` 提出 `baseInstall` 設定建議，但尚未儲存啟用，且 Unity 授權登入無法跨環境建置持久化。

### 3.6 資源封裝與 SwiftPM／Xcode 專案整合的實務細節

- **SwiftPM 與 Xcode App 資源路徑分離**：`Packages/MoonArrowEngine/Package.swift` 明確寫 `exclude: ["Resources"]`（未透過 SwiftPM `.copy` 打包進 `Bundle.module`），改由 `MoonArrow/project.yml` 的 `postCompileScripts`（「Copy GameData」）在建置 App 時將 `Packages/MoonArrowEngine/Sources/MoonArrowEngine/Resources/.` 複製到 `$APP/GameData/`。
- **對應解法**：`BundleContentLoader.resolveRoot` 設計了多層探測順序：環境變數 `MOONARROW_RESOURCES` → 各 `Bundle` 下 `Resources`／根目錄 → 原始碼目錄樹（支援 `swift test` 直接從工作目錄或 `#filePath` 往上 8 層找到 `Resources`）→ 各 `Bundle` 下 `GameData`。若未來將資源移出或打包方式調整，需同步檢查此解析邏輯。

---

## 四、目前 JSON 內容、ID 系統、Python 工具與 Swift 核心結構說明

### 4.1 倉庫實際目錄樹

```text
xeadar/MA-GAME/
├── .gitignore
├── README.md
├── docs/
│   ├── moon-arrow-decisions.md          # 塔主五項定案、設定硬規則、Milestone 1–6 對應與待裁定項
│   └── moon-arrow-master-plan.md        # 全卷 120 章長線總藍圖（已回填第 5 節定案）
├── App/MoonArrow/                       # iOS SwiftUI App 層
│   ├── MoonArrowApp.swift               # @main App 入口
│   ├── AppModel.swift                   # @Observable 狀態容器、存檔整合、路由與章節切換
│   ├── RootView.swift                   # 6 個主要畫面（Title / Overview / Detail / Play / Journal / RecordLab）
│   └── Assets.xcassets/                 # AccentColor 與 AppIcon.png（※目前於 project.yml 中被排除）
├── MoonArrow/
│   ├── project.yml                      # XcodeGen 定義（iOS 18.0、Swift 6.0、Copy GameData 腳本）
│   └── MoonArrow.xcodeproj/             # 已生成之 Xcode 專案檔與 MoonArrow.xcscheme
├── Packages/MoonArrowEngine/            # 核心規則 Swift Package（iOS 18+ / macOS 15+、Swift 6.0）
│   ├── Package.swift
│   ├── Sources/MoonArrowEngine/
│   │   ├── MoonArrowEngine.swift
│   │   ├── Audio/AudioPresentationProtocol.swift
│   │   ├── Combat/CombatModuleProtocol.swift
│   │   ├── Erosion/ErosionTracker.swift
│   │   ├── Knowledge/KnowledgeBoundary.swift
│   │   ├── Loading/ContentLoading.swift
│   │   ├── Models/
│   │   │   ├── ChapterModels.swift
│   │   │   ├── ContentStatus.swift
│   │   │   ├── KnowledgeLayer.swift
│   │   │   └── SaveGame.swift
│   │   ├── Narrative/GameSession.swift
│   │   ├── Record/
│   │   │   ├── PlaceAnchorReader.swift
│   │   │   └── RecordReadSample.swift
│   │   ├── Save/SaveStore.swift
│   │   ├── Scene/ScenePresentationProtocol.swift
│   │   └── Resources/                   # 共 175 份 JSON 資料檔
│   │       ├── manifest.json
│   │       ├── bible/bible.json
│   │       ├── locale/zh-Hant/ui.json
│   │       └── volumes/v1/
│   │           ├── catalog.json
│   │           ├── chapters/ch000.json … ch120.json   (121 檔)
│   │           ├── packs/ch002.json … ch025.json      (24 檔)
│   │           └── scripts/ch000.json … ch025.json    (26 檔)
│   └── Tests/MoonArrowEngineTests/      # 11 支測試檔，合計 65 項 Swift Testing 單元測試
└── Tools/                               # 6 支 Python 3 JSON 產生腳本
    ├── generate_chapter_data.py
    ├── generate_m2_scripts.py
    ├── generate_m3_scripts.py
    ├── generate_m4_scripts.py
    ├── generate_m5_scripts.py
    └── generate_m6_scripts.py
```

### 4.2 JSON 內容總量與 Schema 結構

`Packages/MoonArrowEngine/Sources/MoonArrowEngine/Resources/` 下目前共 **175 份 JSON 檔**，實測盤點數據如下：

| 路徑 | 檔案數 | 對應 Swift 型別 | 執行期載入 | 內容摘要與主要欄位 |
|---|---:|---|---|---|
| `manifest.json` | 1 | `ContentManifest` | 是 | `schemaVersion: 1`、`engineVersion: "0.1.0"`、`volumeId: "v1"`、`volumeTitle: "第八石柱"`、`packs: [{packId: "v1.core", version: "0.1.0", minEngineVersion: "0.1.0"}]` |
| `bible/bible.json` | 1 | `BiblePack` | 是 | `facts` 共 **149** 條（`author`: 5、`player`: 1、`character`: 143，全部 143 條角色層事實均已被 `scripts` 的 `revealsFactIds` 對應）；`characters` 共 **2** 筆（`char.shirada`、`char.lulunarde`）；`items` 共 **6** 筆（`item.eggShaped`、`item.moonStone`、`item.badge30101`、`item.potteryShards`、`item.travelPack`、`item.grayCloth`） |
| `volumes/v1/catalog.json` | 1 | `VolumeCatalog` | 是 | 含 7 個 `ArcRecord`、1 個 `GameSectionRecord`（`v1.section.exploration`，Ch.00～Ch.25）與 **121** 筆 `ChapterRecord`（`playableState`: `playable` 26、`bodyUnavailable` 2、`outlineSlot` 88、`reservedSlot` 5；`contentStatus`: `draft` 28、`outline` 88、`reserved` 5） |
| `volumes/v1/chapters/ch000.json`～`ch120.json` | 121 | `ChapterRecord` | **否**（目前僅供單章檔留存） | 單章拆檔，欄位與 `catalog.json` 內 `chapters[]` 一致（`id`, `volumeId`, `index`, `arcId`, `gameSectionId`, `titleFromOutline`, `outlineRecordStatus`, `contentStatus`, `bodyAccess`, `playableState`, `sourceRef`, `unlockFlags`, `beats`, `playableScriptPackId`, `outlineCore`, `notes`） |
| `volumes/v1/packs/ch002.json`～`ch025.json` | 24 | `ChapterDataPack` | 是（Ch.02～Ch.25） | 統一資料包（`formatVersion: 1`，24 檔目前皆 `interactive: true`），欄位含 `id`, `chapterId`, `formatVersion`, `interactive`, `statusNote`, `locations`, `items`, `records`, `scenes`（目前為 `[]`）, `outlineBeats` |
| `volumes/v1/scripts/ch000.json`～`ch025.json` | 26 | `ScriptPack` | 是（所有 `isPlayable` 章節） | 合計 **86** 個場景（`SceneDefinition`）、**288** 個熱點（`HotspotDefinition`）、**98** 個行動（`SceneAction`）、**22** 筆記錄定義（`RecordDefinition`）、**74** 個獨立地點 ID、**7** 個獨立道具 ID（含未進 `bible.json` 的 `item.rationBox`）、**388** 個寫入旗標、**272** 個條件旗標、**17** 個侵蝕事件 |
| `locale/zh-Hant/ui.json` | 1 | 未定義對應載入 | **否** | 含 7 個基本 UI 鍵值（`appTitle`、`newGame`、`continueGame`、`chapterOverview`、`journal`、`save`、`load`），目前 `RootView.swift` 仍直接寫死字串 |

**關鍵內嵌結構欄位（`ChapterModels.swift`）**：
- `SceneDefinition`：`id`, `title`, `locationId`, `narration: [String]`, `hotspots: [HotspotDefinition]`, `actions: [SceneAction]`, `recordIds: [String]`（缺省 `[]`）。
- `HotspotDefinition`：`id`, `name`, `inspectText`, `journalTitle?`, `journalBody?`, `requiresFlags`, `hiddenIfFlags`, `setsFlags`, `grantsItems`, `nextSceneId?`, `erosionEvent?`, `requiresItem?`, `revealsFactIds`（缺省 `[]`）。
- `SceneAction`：`id`, `title`, `resultText`, `requiresFlags`, `hiddenIfFlags`, `setsFlags`, `nextSceneId?`, `completesChapter`（缺省 `false`）, `erosionEvent?`, `grantsItems`（缺省 `[]`）, `revealsFactIds`（缺省 `[]`）。
- `RecordDefinition`：`id`, `placeId`, `anchorItemId`, `fragments: [{text, missing}]`, `missingMask: [String]`, `characterVisible: Bool`。

### 4.3 ID 命名規範系統

以下皆直接核對自現行 JSON 與 Swift 程式碼：

| 實體類型 | 命名格式 | 實際範例 |
|---|---|---|
| 卷 ID | `v<卷號>` | `v1`（未來 `v2`） |
| 篇章 ID | `v1.arc.<兩位數>` | `v1.arc.01`～`v1.arc.07` |
| 遊戲分節 ID | `v1.section.<名稱>` | `v1.section.exploration` |
| 章節 ID | `v1.ch<三位數>` | `v1.ch000`～`v1.ch120`（`ChapterID.v1(_:)` 產生） |
| 劇本包 ID | `v1.script.ch<三位數>` | `v1.script.ch000`～`v1.script.ch025` |
| 統一資料包 ID | `v1.pack.ch<三位數>` | `v1.pack.ch002`～`v1.pack.ch025` |
| 章節節拍 ID | `v1.ch<三位數>.beat.<名>` / `v1.ch<三位數>.outline.<號>` | `v1.ch000.beat.wedge`、`v1.ch001.beat.start`、`v1.ch002.outline.1` |
| 場景 ID | `scene.ch<三位數>.<camelCase>` | `scene.ch000.wedge`、`scene.ch013.recessMorning` |
| 地點 ID | `place.ch<三位數>.<camelCase>` | `place.ch002.crystalCave`、`place.ch021.crackedCup` |
| 熱點 ID | `hotspot.ch<三位數>.<camelCase>` | `hotspot.ch001.hands`、`hotspot.ch013.findEgg` |
| 行動 ID | `action.ch<三位數>.<camelCase>` | `action.ch001.touchMirror`、`action.ch025.finish` |
| 地方＋東西記錄 ID | `record.ch<三位數>.<camelCase>` | `record.ch002.moonStone.sample`、`record.ch008.badge30101`、`record.ch025.dutyBoard` |
| 事實 ID（`bible.json`） | `fact.<layer>.<camelCase>` | `fact.author.luluDeceased`、`fact.player.gameTitle`、`fact.character.noMemory` |
| 角色 ID | `char.<camelCase>` | `char.unknownTraveler`、`char.shirada`、`char.lulunarde` |
| 道具 ID | `item.<camelCase>` | `item.moonStone`、`item.eggShaped`、`item.badge30101`、`item.potteryShards`、`item.travelPack`、`item.grayCloth`、`item.rationBox` |
| 系統與劇情旗標 | `ch<二或三位數>.<camelCase>` / 領域前綴 | `pov.shirada`、`lulu.present`、`ch03.rememberedName`、`ch000.completed`～`ch025.completed`、`weapon.form.moonEclipse.fragment`、`section.exploration.complete` |
| 侵蝕事件 ID | `ch<兩位數>.<camelCase>` | `ch01.indexFingerMetalized`、`ch06.detect.1.1`、`ch12.middleFingerMetalized`、`ch24.redLight`（共 17 種） |
| 記錄本條目 ID | `journal.<hotspotId>` / `journal.action.<actionId>` / `journal.read.<recordId>[.interrupted]` | `journal.hotspot.ch000.eighthPillar`、`journal.read.record.ch002.moonStone.sample` |

> **小異同提醒**：早段部分旗標採兩位章號（如 `ch02.luluSawEyes`、`ch03.rememberedName`），而章節完成旗標與中後段熱點旗標採三位章號（如 `ch000.completed`、`ch013.foundEgg`）。後續擴章建議統一使用三位章號，且既有旗標不可任意更名以免破壞舊存檔（必要時依總藍圖建立 alias 表）。

### 4.4 Python 工具說明（`Tools/`）

全部 6 支腳本均使用 Python 3 標準函式庫（無第三方依賴），以 `Path(__file__).resolve().parents[1]` 定位倉庫根目錄並直接覆寫目標 JSON：

| 腳本路徑 | 行數 | 產生目標檔案 | 職責 | 執行方式 |
|---|---:|---|---|---|
| `Tools/generate_chapter_data.py` | 2,049 | `manifest.json`、`volumes/v1/catalog.json`、`volumes/v1/chapters/ch000.json`～`ch120.json`、`volumes/v1/packs/ch002.json`～`ch025.json`、`bible/bible.json`、`locale/zh-Hant/ui.json` | 依第一卷總綱與設定表產生全卷索引、資料包、正典與語系檔 | `python3 Tools/generate_chapter_data.py` |
| `Tools/generate_m2_scripts.py` | 898 | `volumes/v1/scripts/ch002.json`～`ch005.json` | 產生 Milestone 2 可玩劇本 | `python3 Tools/generate_m2_scripts.py` |
| `Tools/generate_m3_scripts.py` | 972 | `volumes/v1/scripts/ch006.json`～`ch010.json` | 產生 Milestone 3 可玩劇本 | `python3 Tools/generate_m3_scripts.py` |
| `Tools/generate_m4_scripts.py` | 1,198 | `volumes/v1/scripts/ch011.json`～`ch015.json` | 產生 Milestone 4 可玩劇本 | `python3 Tools/generate_m4_scripts.py` |
| `Tools/generate_m5_scripts.py` | 1,261 | `volumes/v1/scripts/ch016.json`～`ch020.json` | 產生 Milestone 5 可玩劇本 | `python3 Tools/generate_m5_scripts.py` |
| `Tools/generate_m6_scripts.py` | 1,207 | `volumes/v1/scripts/ch021.json`～`ch025.json` | 產生 Milestone 6 可玩劇本 | `python3 Tools/generate_m6_scripts.py` |

- **注意事項**：
  - `scripts/ch000.json` 與 `scripts/ch001.json` **沒有**對應 Python 產生器，為手動維護的 JSON 檔（例如 `088a046` 直接手改 `ch001.json` 補上 `revealsFactIds`）。
  - 五支 `generate_m*_scripts.py` 內部重複定義了 `hs()`、`act()`、`scene()`、`write()` 等輔助函式，尚未抽成共用模組。
  - `Tools/` 目前沒有獨立的紅線／JSON 校驗腳本，校驗邏輯全數寫在 Swift 單元測試中。

### 4.5 Swift 核心套件（`MoonArrowEngine`）與 SwiftUI App 架構

#### A. 核心套件 `Packages/MoonArrowEngine`
- **工具鏈與平台**：`swift-tools-version: 6.0`，支援 `.iOS(.v18)`、`.macOS(.v15)`，無任何外部 SPM 相依套件；`.target(name: "MoonArrowEngine", exclude: ["Resources"])`。
- **模組清單（共 15 支原始碼檔）**：
  - **入口**：`MoonArrowEngine.swift`（版本號與 `loadDefaultContent()`）。
  - **Models**（4 檔）：`ContentStatus.swift`（三組狀態 enum）、`KnowledgeLayer.swift`（`KnowledgeLayer`、`Fact`）、`ChapterModels.swift`（全部內容與劇本資料模型及向後相容 `Codable`）、`SaveGame.swift`（`JournalEntry`、`ErosionState`、`SaveGame` v1、`SaveGameV0`）。
  - **Loading**：`ContentLoading.swift`（`ContentPackLoading`、`LoadedContent`、`BundleContentLoader`、`ChapterID`）。
  - **Narrative**：`GameSession.swift`（狀態機核心：`startNewGame`、`restore`、`snapshot`、`inspect`、`perform`、`attemptRecordRead`、`visibleCodexFacts`、`chapterOverview`、Ch.25 完結狀態判定）。
  - **Knowledge**：`KnowledgeBoundary.swift`（`isVisibleToPlayer`、`visibleFacts`、`visibleJournal`、`leaksAuthorText`）。
  - **Record**（2 檔）：`PlaceAnchorReader.swift`（三重條件驗證與中斷規則）、`RecordReadSample.swift`（無副作用記錄讀取示範）。
  - **Erosion**：`ErosionTracker.swift`（17 項侵蝕事件狀態轉移與玩家可見摘要）。
  - **Save**：`SaveStore.swift`（`SaveMigrating`、`SaveMigrator`、`ChapterProgress` 入口表／正規化／隊伍同步、`FileSaveStore` 單槽原子寫入 `slot1.json`）。
  - **預留協定**（3 檔）：`Combat/CombatModuleProtocol.swift`、`Audio/AudioPresentationProtocol.swift`、`Scene/ScenePresentationProtocol.swift`。

#### B. SwiftUI App 層（`App/MoonArrow/` 與 `MoonArrow/`）
- **專案設定（`MoonArrow/project.yml`）**：
  - Bundle ID：`com.magame.MoonArrow`；顯示名：`月矢`；版本：`0.1.0` (build `1`)；裝置：`iPhone & iPad`（`TARGETED_DEVICE_FAMILY: "1,2"`）；目前僅設定直向（`UIInterfaceOrientationPortrait`）；部署目標 iOS 18.0；Swift 6.0。
  - 透過 `postCompileScripts`（「Copy GameData」）複製資源進 `$APP/GameData/`。
  - 重新生成專案檔指令：`cd MoonArrow && xcodegen generate`（目前倉庫已提交 `MoonArrow/MoonArrow.xcodeproj`）。
- **App 程式碼（3 檔）**：
  - `MoonArrowApp.swift`：建立 `@State private var model = AppModel()` 並注入環境。
  - `AppModel.swift`：`@Observable` 單一狀態模型，管理 6 個路由（`title`、`overview`、`play`、`journal`、`chapterDetail(String)`、`recordLab`）、存檔路徑 `Documents/MoonArrowSaves/slot1.json`、每次 `startNewGame` / `inspect` / `perform` / `attemptRecordRead` 自動存檔，以及由章節總覽跳轉至已解鎖章節的邏輯。
  - `RootView.swift`：包含 `TitleView`、`ChapterOverviewView`、`ChapterDetailView`、`PlayView`（含視角、同行、旁白、侵蝕摘要、Ch.25 完結區塊、調查熱點、行動、地方＋東西讀取）、`JournalView`（「已親歷記錄」與「當下可知」兩區）與 `RecordLabView`（3 組獨立示範按鈕）。

### 4.6 單元測試清單（實測全數通過）

在 `Packages/MoonArrowEngine` 執行 `swift test`，本文件整理當日實測結果為 **11 個 Test Suite、65 項測試全數通過**（耗時約 0.58 秒）：

| 測試檔 | 測試數 | 涵蓋重點 |
|---|---:|---|
| `ChapterLoadingTests.swift` | 4 | 121 章與 7 篇章載入、穩定 ID、第一大章 Ch.00～25 可玩清單、Ch.26～27 正文未接入、Ch.28+ 綱要／保留槽、劇本與資料包掛載 |
| `ChapterContinuityTests.swift` | 6 | 內含完整走關輔助 `PlaythroughSupport`（Ch.00～Ch.25）；驗證 Ch.00→05、00→10、00→15、00→20、00→25 連續通關、第一大章完結畫面、露露僅於脫困後入隊 |
| `KnowledgeBoundaryTests.swift` | 5 | 作者層永不進圖鑑與記錄本、記錄本只顯示已親歷、無名旅者開場不見「希拉達」與「龍蛋」、角色層雙重閘門、調查雙手解鎖 `fact.character.noMemory` |
| `PlaceAnchorReadTests.swift` | 5 | 地方＋東西成功保留缺失符號、缺場域中斷、缺錨點中斷、統一資料包格式、`RecordReadSample` 不污染主 Session 與存檔槽 |
| `PlaythroughAndErosionTests.swift` | 2 | 開場通關右手食指金屬化與旗標設定、`ReservedCombatModule` 回傳未接入 |
| `SaveMigrationTests.swift` | 5 | schema v1 存取往返、schema 0→1 遷移、遷移後 Ch.01 還原可實際續玩、修復錯置場景、拒絕未知未來 schema（如 v99） |
| `Milestone2BoundaryAndSaveTests.swift` | 7 | Ch.02～05 知情邊界與月之石無發熱、親歷解鎖、實玩讀取與錯場中斷、跨章存讀檔、Ch.01／Ch.05 完成舊檔自動銜接、schema 0 相容 |
| `Milestone3BoundaryAndSaveTests.swift` | 6 | Ch.06～10 載入、知情邊界、親歷解鎖、終端與 30101 徽章讀取、Ch.08 存讀檔保留徽章與 1.1% 檢測、戰鬥預留 |
| `Milestone4BoundaryAndSaveTests.swift` | 8 | Ch.11～15 載入（含 `item.eggShaped` 正名）、知情邊界、親歷解鎖、Ch.11／14 讀取與 Ch.15 錯場中斷、Ch.13 存讀檔保留蛋形物與中指金屬化、Ch.10 舊檔進 Ch.11、schema 0、戰鬥預留 |
| `Milestone5BoundaryAndSaveTests.swift` | 8 | Ch.16～20 載入、知情邊界（含不含「1998」「祀月曆」）、親歷解鎖、Ch.16／17／18 讀取與錯場中斷、Ch.17 存讀檔保留陶片與割裂痛、Ch.15 舊檔進 Ch.16、schema 0、戰鬥預留 |
| `Milestone6BoundaryAndSaveTests.swift` | 9 | Ch.21～25 載入、知情邊界（含 Ch.21～25 月之石只寫反光／微光）、親歷解鎖、Ch.21／22 讀取與錯場中斷、Ch.22 存讀檔、Ch.20 舊檔進 Ch.21、Ch.25 完結存讀檔保留與收尾畫面、schema 0、戰鬥預留 |

---

## 五、尚未完成項目與已知問題

### 5.1 內容與原著待補事項

1. **Ch.26 起原著正文尚未匯入**：總綱標示 Ch.26〈記號不是人〉為「正文完成」、Ch.27〈補路〉為「進行中」，但指定 Drive 底稿夾僅到 Ch.25，目前兩章於遊戲中為 `bodyUnavailable`（「正文未接入」）。
2. **Ch.28～Ch.115 僅為綱要槽、Ch.116～Ch.120 為卷末保留槽**：均不可玩；後續卷次規劃與醒層假醒卷次在原檔中亦為暫緩／未定。
3. **正式對外正文版本未指定**：目前 Ch.00～Ch.25 劇本係依 2026-10 底稿改編，全數標示為 `contentStatus: "draft"`；未來是否以封存正文覆蓋底稿仍待塔主指定。
4. **Ch.13 發現當下旁白稱呼待確認**：現行 `ch013.json` 沿用底稿（「灰白色的東西」→「石頭」→「蛋形物」），記錄本與正典已稱「蛋形物」且無「龍蛋」；是否需要改寫發現當下旁白使之直接稱「蛋形物」，尚待塔主決定（目前未開修正）。
5. **原總藍圖第 6 項未另案拍板**：第一卷對外可玩門檻是否以進現代瓦爾贊為界，尚無正式紀錄。
6. **影音素材未盤點**：Google Drive `Images, Audio, and Video` 資料夾依塔主指示尚未開放檢視，遊戲目前無美術圖、OST、音效或 PV 資產清單。

### 5.2 尚未實作的遊戲系統與演出層

- **戰鬥系統**：僅有 `CombatModuleProtocol` 與 `ReservedCombatModule` 空殼，Ch.27／Ch.29 起預計接入的 `coreStop`、`partyClash` 與六職戰術尚未實作。
- **音訊與媒體系統**：僅有 `SilentAudioPresentation` 空實作，尚無 `AVAudioPlayer` 接線，亦尚未建立藍圖所述的 `MediaServing`。
- **2D／3D 場景演出**：目前僅有 `TextScenePresenter` 與純 SwiftUI 文字按鈕介面，尚未實作場景圖、熱區、SpriteKit 2D 或 3D 演出；App 亦僅鎖定直向（`UIInterfaceOrientationPortrait`）。
- **後期設定系統玩法**：職業與公會（M06）、神兵月書／月瞳／裂月槍／月蝕完整體／月矢（M07）、石柱記錄試煉（M08）、符文月亮後段（M09）、醒層高階混融與假醒（M10）均尚未落地。
- **多存檔槽與設定介面**：目前 `FileSaveStore` 僅預設使用單一存檔槽 `slot1.json`，UI 亦未提供存檔槽管理或設定頁。

### 5.3 程式碼盤點發現的已知技術缺口與不一致

以下均自 `main`（`e6ff29d`）原始碼實地查證：

1. **部分邏輯仍為第一大章硬編碼，擴充至 Ch.26+ 與第二卷前須資料化**：
   - `BundleContentLoader.loadCatalog()` 硬編碼檢查 `catalog.chapters.count != 121`，且 `packs/ch%03d.json` 僅載入 `2...25`。
   - `ErosionTracker.apply(event:to:)` 以 `switch` 硬編碼 17 個侵蝕事件字串，未由 JSON 驅動。
   - `ChapterProgress.applyDefaultEntry(to:)` 以 `switch` 硬編碼 `v1.ch000`～`v1.ch025` 的起始場景／地點／節拍（雖 `normalize` 會回退至 `script.startSceneId`，但新增章節仍需注意同步或改為純資料查詢）。
2. **`KnowledgeBoundary.visibleFacts` 與 `isVisibleToPlayer` 條件不完全一致**：`isVisibleToPlayer` 會檢查 `knownBy`（含 `lulu.present` 感知輔助），而 `GameSession.visibleCodexFacts()` 實際呼叫的 `visibleFacts` 僅檢查 `layer`、`revealFlag` 與 `experiencedFactIds`，未再檢查 `knownBy`。
3. **已生成但執行期未讀取的資源檔**：`Resources/volumes/v1/chapters/ch000.json`～`ch120.json`（121 檔）與 `Resources/locale/zh-Hant/ui.json` 皆由 `generate_chapter_data.py` 產生並複製進 `$APP/GameData/`，但目前 Swift 程式碼未讀取這兩類檔案（章節目錄改讀 `catalog.json`，UI 文案直接寫死於 `RootView.swift`）。
4. **`Assets.xcassets` 被 XcodeGen 排除**：`App/MoonArrow/Assets.xcassets/`（含 `AppIcon.png` 與 `AccentColor`）在 `MoonArrow/project.yml` 中列於 `excludes`，生成之 `MoonArrow.xcodeproj` 並未將其納入 App target。
5. **`bible.json` 與劇本／設定表的小幅落差**：
   - 劇本（Ch.08、Ch.19、Ch.20）授予或引用了 `item.rationBox`（黑色包裝乾糧），但 `bible.json` 的 `items` 僅收錄 6 件道具，未包含 `item.rationBox`。
   - Drive `角色設定` 已建檔五名角色，但 `bible.json` 的 `characters` 目前僅收錄 `char.shirada` 與 `char.lulunarde`，尚未補入吉納爾多、奧瑟維恩、艾卡爾特。
6. **Xcode Scheme 未掛載測試目標**：`MoonArrow/project.yml` 設 `scheme.testTargets: []`，目前測試須於 `Packages/MoonArrowEngine` 內以 `swift test` 執行（尚無 UI Test target）。
7. **獨立校驗工具未建置**：總藍圖 3.2 節規劃於 `Tools/` 提供獨立 JSON 校驗工具，目前尚未實作，所有校驗皆附著於 `MoonArrowEngineTests`。
8. **兩份 `moon-arrow-master-plan.md` 輕微不同步**：倉庫 `docs/moon-arrow-master-plan.md` 已於 PR #2 更新第 5 節為塔主定案，Project store 的 `/cursor/stores/bc-01a2a212-994a-71cf-907f-bcfed8ac4860/docs/moon-arrow-master-plan.md` 仍保留定案前提案版文字。

### 5.4 CI、工具鏈與跨引擎待決問題

- **無 GitHub Actions CI**：經查詢 `xeadar/MA-GAME` 的 GitHub Actions workflows 總數為 0，倉庫內亦無 `.github/` 目錄；目前沒有自動在 PR 跑 `swift test` 或 `xcodebuild` 的 CI 管線。
- **Codex 自動審查受配額限制**：如 3.3 節所述，短時間內連續開 PR 容易撞上配額上限而跳過審查。
- **Unity 路線尚未拍板與啟用（協調紀錄）**：
  - 現行可玩原型為原生 SwiftUI + `MoonArrowEngine`，並未在倉庫建立 Unity 專案。
  - 若未來改走或並行 Unity 6.7 (`6000.7.1f1`)，雲端 macOS 環境 `bc609e53-feb9-11f1-88af-d6c969ff3bb3` 的 `baseInstall` 提案仍待儲存與啟用，Unity 授權無法跨環境建置持久化，且雲端 iOS 模擬器因 FMOD／AURemoteIO 無法初始化音訊輸出，正式遊戲音訊仍須另覓支援音訊裝置之實機或環境驗證。
- **自託管機器限制（協調紀錄）**：塔主自託管 Intel MacBook Pro（macOS 15.7.7）缺乏 Xcode 與 iOS 模擬器，本地無法直接執行 iOS 建置與實機模擬器驗收。
