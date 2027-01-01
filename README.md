# 月矢

《月矢》敘事探索遊戲（Unity 6 URP / iOS）。本分支建立 Unity 6 (`6000.7.1f1`) 基礎架構、純 C# 核心引擎移植與 Ch.01〈甦醒〉骨原到鏡牆 3D 灰盒垂直切片（P1）。

## 目錄結構

- `Unity/MoonArrow/`：Unity `6000.7.1f1` URP 專案（iOS 目標）。
  - `Assets/Scripts/Engine/`：純 C# `MoonArrow.Engine` 核心引擎（與 `MonoBehaviour` 解耦）。
  - `Assets/Scripts/Runtime/`：Ch.01 灰盒垂直切片執行期控制與繁體中文 HUD。
  - `Assets/Scenes/Ch01_Greybox.unity`：骨原到鏡牆 3D 灰盒起點場景。
  - `Assets/StreamingAssets/GameData/`：與根目錄 `GameData/` 位元組一致之 175 份正典 JSON。
  - `Assets/Tests/EditMode/`：Unity EditMode 測試（涵蓋原 11 組 65 項規格＋全 175 份 JSON 與 Ch.01 驗證，共 67 項）。
- `GameData/`：保留未改動之 175 份正典 JSON（`manifest.json`、`bible.json`、`ui.json`、`catalog.json`、Ch.00～120 章節檔、Ch.02～25 資料包、Ch.00～25 劇本）。
- `Tools/`：Python 3 JSON 產生腳本（已對應 `GameData/` 路徑）。
- `legacy/ios-swiftui/`：原 SwiftUI App 與 Swift Package 封存。
- `docs/`：總藍圖（`moon-arrow-master-plan.md`）與塔主決策紀錄（`moon-arrow-decisions.md`）。

## 測試與建置（Unity 6000.7.1f1）

- 執行 Unity EditMode 測試：
  ```bash
  /Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity \
    -batchmode -projectPath Unity/MoonArrow \
    -runTests -testPlatform EditMode \
    -testResults /tmp/unity_editmode_results.xml
  ```
- 備註：因應雲端 macOS iOS 模擬器音訊輸出限制，`Unity/MoonArrow/ProjectSettings/AudioManager.asset` 已設 `m_DisableAudio: 1`；正式遊戲音訊將於實機階段驗證。

設定以原檔為準。查不到的內容留白，不編造。
