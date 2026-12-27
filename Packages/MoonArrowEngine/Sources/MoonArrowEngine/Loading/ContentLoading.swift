import Foundation

public enum ContentLoadingError: Error, Equatable, LocalizedError {
    case missingResource(String)
    case duplicateChapterId(String)
    case chapterCountMismatch(expected: Int, actual: Int)
    case outlineChapterHasPlayableScript(String)
    case playableChapterMissingScript(String)

    public var errorDescription: String? {
        switch self {
        case .missingResource(let path):
            return "找不到資源：\(path)"
        case .duplicateChapterId(let id):
            return "章節 ID 重複：\(id)"
        case .chapterCountMismatch(let expected, let actual):
            return "章節數量不符：預期 \(expected)，實際 \(actual)"
        case .outlineChapterHasPlayableScript(let id):
            return "綱要或保留章不得帶可玩劇本：\(id)"
        case .playableChapterMissingScript(let id):
            return "可玩章缺少劇本包：\(id)"
        }
    }
}

public protocol ContentPackLoading: Sendable {
    func loadCatalog() throws -> LoadedContent
}

public struct LoadedContent: Sendable {
    public var manifest: ContentManifest
    public var catalog: VolumeCatalog
    public var bible: BiblePack
    public var scripts: [String: ScriptPack]
    public var dataPacks: [String: ChapterDataPack]

    public func chapter(id: String) -> ChapterRecord? {
        catalog.chapters.first { $0.id == id }
    }

    public func script(for chapter: ChapterRecord) -> ScriptPack? {
        guard let packId = chapter.playableScriptPackId else { return nil }
        return scripts[packId]
    }
}

public struct BundleContentLoader: ContentPackLoading {
    public var resourceRootURL: URL

    public init(resourceRootURL: URL) {
        self.resourceRootURL = resourceRootURL
    }

    public init(bundle: Bundle? = nil, resourceRoot: String = "Resources") {
        self.resourceRootURL = Self.resolveRoot(bundle: bundle, resourceRoot: resourceRoot)
    }

    public func loadCatalog() throws -> LoadedContent {
        let manifest: ContentManifest = try decode("manifest.json")
        let catalog: VolumeCatalog = try decode("volumes/v1/catalog.json")
        let bible: BiblePack = try decode("bible/bible.json")

        var seen = Set<String>()
        for chapter in catalog.chapters {
            if seen.contains(chapter.id) {
                throw ContentLoadingError.duplicateChapterId(chapter.id)
            }
            seen.insert(chapter.id)
        }

        if catalog.chapters.count != 121 {
            throw ContentLoadingError.chapterCountMismatch(expected: 121, actual: catalog.chapters.count)
        }

        var scripts: [String: ScriptPack] = [:]
        var dataPacks: [String: ChapterDataPack] = [:]

        for chapter in catalog.chapters {
            switch chapter.contentStatus {
            case .outline, .reserved:
                if chapter.playableScriptPackId != nil || chapter.isPlayable {
                    throw ContentLoadingError.outlineChapterHasPlayableScript(chapter.id)
                }
            case .sealed, .draft:
                break
            }

            if chapter.isPlayable {
                guard let packId = chapter.playableScriptPackId else {
                    throw ContentLoadingError.playableChapterMissingScript(chapter.id)
                }
                let file = String(format: "volumes/v1/scripts/ch%03d.json", chapter.index)
                let script: ScriptPack = try decode(file)
                scripts[packId] = script
            }

            if chapter.index >= 2 && chapter.index <= 25 {
                let file = String(format: "volumes/v1/packs/ch%03d.json", chapter.index)
                let pack: ChapterDataPack = try decode(file)
                dataPacks[pack.id] = pack
            }
        }

        return LoadedContent(
            manifest: manifest,
            catalog: catalog,
            bible: bible,
            scripts: scripts,
            dataPacks: dataPacks
        )
    }

    private func decode<T: Decodable>(_ relativePath: String) throws -> T {
        let url = resourceRootURL.appendingPathComponent(relativePath)
        guard FileManager.default.fileExists(atPath: url.path) else {
            throw ContentLoadingError.missingResource(url.path)
        }
        let data = try Data(contentsOf: url)
        return try JSONDecoder().decode(T.self, from: data)
    }

    public static func resolveRoot(bundle: Bundle?, resourceRoot: String) -> URL {
        var candidates: [URL] = []
        if let env = ProcessInfo.processInfo.environment["MOONARROW_RESOURCES"], !env.isEmpty {
            candidates.append(URL(fileURLWithPath: env, isDirectory: true))
        }
        let bundles = [bundle, Bundle.main].compactMap { $0 } + Bundle.allBundles + Bundle.allFrameworks
        for item in bundles {
            if let url = item.resourceURL?.appendingPathComponent(resourceRoot, isDirectory: true) {
                candidates.append(url)
            }
            if let url = item.url(forResource: resourceRoot, withExtension: nil) {
                candidates.append(url)
            }
            if let url = item.resourceURL {
                candidates.append(url)
            }
        }
        candidates.append(contentsOf: sourceTreeCandidates(resourceRoot: resourceRoot))
        candidates.append(contentsOf: sourceTreeCandidates(resourceRoot: "GameData"))
        for item in bundles {
            if let url = item.resourceURL?.appendingPathComponent("GameData", isDirectory: true) {
                candidates.append(url)
            }
            if let url = item.url(forResource: "GameData", withExtension: nil) {
                candidates.append(url)
            }
        }
        for url in candidates {
            let manifest = url.appendingPathComponent("manifest.json")
            if FileManager.default.fileExists(atPath: manifest.path) {
                return url
            }
        }
        return URL(fileURLWithPath: resourceRoot, isDirectory: true)
    }

    private static func sourceTreeCandidates(resourceRoot: String) -> [URL] {
        var urls: [URL] = []
        let cwd = URL(fileURLWithPath: FileManager.default.currentDirectoryPath, isDirectory: true)
        urls.append(cwd.appendingPathComponent("Sources/MoonArrowEngine/\(resourceRoot)", isDirectory: true))
        urls.append(cwd.appendingPathComponent("Packages/MoonArrowEngine/Sources/MoonArrowEngine/\(resourceRoot)", isDirectory: true))
        urls.append(cwd.appendingPathComponent(resourceRoot, isDirectory: true))

        var cursor = URL(fileURLWithPath: #filePath)
        for _ in 0..<8 {
            cursor.deleteLastPathComponent()
            urls.append(cursor.appendingPathComponent("Sources/MoonArrowEngine/\(resourceRoot)", isDirectory: true))
            urls.append(cursor.appendingPathComponent(resourceRoot, isDirectory: true))
        }
        return urls
    }
}

public enum ChapterID {
    public static func v1(_ index: Int) -> String {
        String(format: "v1.ch%03d", index)
    }
}
