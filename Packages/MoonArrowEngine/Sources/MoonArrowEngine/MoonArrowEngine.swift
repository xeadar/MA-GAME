import Foundation

/// 月矢引擎入口。章節、存檔、知情與記錄皆由資料包驅動。
public enum MoonArrowEngine {
    public static let version = SaveGame.currentEngineVersion

    public static func loadDefaultContent() throws -> LoadedContent {
        try BundleContentLoader(bundle: Bundle.main).loadCatalog()
    }
}
