using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoonArrow.Engine.Models;
using Newtonsoft.Json;

namespace MoonArrow.Engine.Loading
{
    public enum ContentLoadingErrorCode
    {
        MissingResource,
        DuplicateChapterId,
        ChapterCountMismatch,
        OutlineChapterHasPlayableScript,
        PlayableChapterMissingScript
    }

    public sealed class ContentLoadingException : Exception
    {
        public ContentLoadingErrorCode Code { get; }

        public ContentLoadingException(ContentLoadingErrorCode code, string message)
            : base(message)
        {
            Code = code;
        }
    }

    public interface IContentPackLoader
    {
        LoadedContent LoadCatalog();
    }

    public sealed class LoadedContent
    {
        public ContentManifest Manifest { get; set; }
        public VolumeCatalog Catalog { get; set; }
        public BiblePack Bible { get; set; }
        public Dictionary<string, string> LocaleUi { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, ChapterRecord> ChapterFiles { get; set; } = new Dictionary<string, ChapterRecord>();
        public Dictionary<string, ScriptPack> Scripts { get; set; } = new Dictionary<string, ScriptPack>();
        public Dictionary<string, ChapterDataPack> DataPacks { get; set; } = new Dictionary<string, ChapterDataPack>();

        public ChapterRecord GetChapter(string id)
        {
            return Catalog?.Chapters?.FirstOrDefault(c => c.Id == id);
        }

        public ScriptPack GetScript(ChapterRecord chapter)
        {
            if (chapter == null || string.IsNullOrEmpty(chapter.PlayableScriptPackId))
            {
                return null;
            }
            return Scripts.TryGetValue(chapter.PlayableScriptPackId, out var script) ? script : null;
        }
    }

    public sealed class FileContentLoader : IContentPackLoader
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Include,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        public string ResourceRootPath { get; }

        public FileContentLoader(string resourceRootPath = null)
        {
            ResourceRootPath = string.IsNullOrEmpty(resourceRootPath)
                ? ResolveDefaultRoot()
                : resourceRootPath;
        }

        public LoadedContent LoadCatalog()
        {
            var manifest = Decode<ContentManifest>("manifest.json");
            var catalog = Decode<VolumeCatalog>("volumes/v1/catalog.json");
            var bible = Decode<BiblePack>("bible/bible.json");

            var localeUi = new Dictionary<string, string>();
            var localePath = Path.Combine(ResourceRootPath, "locale/zh-Hant/ui.json");
            if (File.Exists(localePath))
            {
                localeUi = Decode<Dictionary<string, string>>("locale/zh-Hant/ui.json")
                    ?? new Dictionary<string, string>();
            }

            var seen = new HashSet<string>();
            foreach (var chapter in catalog.Chapters)
            {
                if (!seen.Add(chapter.Id))
                {
                    throw new ContentLoadingException(
                        ContentLoadingErrorCode.DuplicateChapterId,
                        $"章節 ID 重複：{chapter.Id}");
                }
            }

            if (catalog.Chapters.Count != 121)
            {
                throw new ContentLoadingException(
                    ContentLoadingErrorCode.ChapterCountMismatch,
                    $"章節數量不符：預期 121，實際 {catalog.Chapters.Count}");
            }

            var scripts = new Dictionary<string, ScriptPack>();
            var dataPacks = new Dictionary<string, ChapterDataPack>();

            foreach (var chapter in catalog.Chapters)
            {
                if (chapter.ContentStatus == ContentStatus.Outline || chapter.ContentStatus == ContentStatus.Reserved)
                {
                    if (!string.IsNullOrEmpty(chapter.PlayableScriptPackId) || chapter.IsPlayable)
                    {
                        throw new ContentLoadingException(
                            ContentLoadingErrorCode.OutlineChapterHasPlayableScript,
                            $"綱要或保留章不得帶可玩劇本：{chapter.Id}");
                    }
                }

                if (chapter.IsPlayable)
                {
                    if (string.IsNullOrEmpty(chapter.PlayableScriptPackId))
                    {
                        throw new ContentLoadingException(
                            ContentLoadingErrorCode.PlayableChapterMissingScript,
                            $"可玩章缺少劇本包：{chapter.Id}");
                    }
                    var file = $"volumes/v1/scripts/ch{chapter.Index:000}.json";
                    var script = Decode<ScriptPack>(file);
                    scripts[chapter.PlayableScriptPackId] = script;
                }

                if (chapter.Index >= 2 && chapter.Index <= 25)
                {
                    var file = $"volumes/v1/packs/ch{chapter.Index:000}.json";
                    var pack = Decode<ChapterDataPack>(file);
                    dataPacks[pack.Id] = pack;
                }
            }

            return new LoadedContent
            {
                Manifest = manifest,
                Catalog = catalog,
                Bible = bible,
                LocaleUi = localeUi,
                Scripts = scripts,
                DataPacks = dataPacks
            };
        }

        public Dictionary<string, ChapterRecord> LoadAllChapterFiles()
        {
            var result = new Dictionary<string, ChapterRecord>();
            for (var index = 0; index <= 120; index++)
            {
                var file = $"volumes/v1/chapters/ch{index:000}.json";
                var record = Decode<ChapterRecord>(file);
                result[record.Id] = record;
            }
            return result;
        }

        private T Decode<T>(string relativePath)
        {
            var fullPath = Path.Combine(ResourceRootPath, relativePath);
            if (!File.Exists(fullPath))
            {
                throw new ContentLoadingException(
                    ContentLoadingErrorCode.MissingResource,
                    $"找不到資源：{fullPath}");
            }
            var json = File.ReadAllText(fullPath);
            var value = JsonConvert.DeserializeObject<T>(json, SerializerSettings);
            if (value == null)
            {
                throw new ContentLoadingException(
                    ContentLoadingErrorCode.MissingResource,
                    $"資源解析為空：{fullPath}");
            }
            return value;
        }

        public static string ResolveDefaultRoot()
        {
            var candidates = new List<string>();
            var env = Environment.GetEnvironmentVariable("MOONARROW_RESOURCES");
            if (!string.IsNullOrEmpty(env))
            {
                candidates.Add(env);
            }

            var cwd = Directory.GetCurrentDirectory();
            AddWalkCandidates(candidates, cwd);

            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(baseDir))
            {
                AddWalkCandidates(candidates, baseDir);
            }

            foreach (var dir in candidates)
            {
                if (!string.IsNullOrEmpty(dir) && File.Exists(Path.Combine(dir, "manifest.json")))
                {
                    return dir;
                }
            }

            return Path.Combine(cwd, "Assets", "StreamingAssets", "GameData");
        }

        private static void AddWalkCandidates(List<string> candidates, string startDir)
        {
            var cursor = startDir;
            for (var i = 0; i < 8 && !string.IsNullOrEmpty(cursor); i++)
            {
                candidates.Add(Path.Combine(cursor, "Assets", "StreamingAssets", "GameData"));
                candidates.Add(Path.Combine(cursor, "StreamingAssets", "GameData"));
                candidates.Add(Path.Combine(cursor, "GameData"));
                candidates.Add(Path.Combine(cursor, "Unity", "MoonArrow", "Assets", "StreamingAssets", "GameData"));
                cursor = Directory.GetParent(cursor)?.FullName;
            }
        }
    }

    public static class ChapterId
    {
        public static string V1(int index) => $"v1.ch{index:000}";
    }
}
