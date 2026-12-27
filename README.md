# 月矢

《月矢》iOS 敘事探索遊戲。本倉庫目前交付 Milestone 2：第一大章 Ch.00～Ch.05 完整可玩探索。

## 現況

- 平台：iOS（SwiftUI），核心規則放在 Swift Package `MoonArrowEngine`。
- 目標建置：macOS、Xcode 27.2、iOS 模擬器。
- 第一大章／第一節（探索篇）：Ch.00～Ch.25。
- 本輪可玩：Ch.00〈楔子〉至 Ch.05〈遠方的燈火〉。可調查、寫入記錄本、以地方＋東西讀取、存檔與讀檔。
- Ch.06～Ch.25：已掛統一資料包與章節索引，互動尚未接入。總覽會誠實標示，不提供替代對白。
- Ch.26、Ch.27：正文未接入。
- Ch.28 以後：只留綱要槽或卷末保留槽。

引擎從一開始就按第一卷 120 章、七大篇章與後續加章建置。章節 ID 形如 `v1.ch000`。

## 建置

需要 XcodeGen 時：

```bash
cd MoonArrow
xcodegen generate
```

以 Xcode 開啟 `MoonArrow/MoonArrow.xcodeproj`，選 iOS 模擬器執行。

核心引擎測試：

```bash
cd Packages/MoonArrowEngine
swift test
```

## 文件

- [總藍圖](docs/moon-arrow-master-plan.md)
- [決策紀錄](docs/moon-arrow-decisions.md)

設定以原檔為準。查不到的內容留白，不編造。
