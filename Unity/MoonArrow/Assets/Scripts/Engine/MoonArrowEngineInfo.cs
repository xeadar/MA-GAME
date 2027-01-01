using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Models;

namespace MoonArrow.Engine
{
    /// <summary>
    /// 月矢引擎入口。章節、存檔、知情與記錄皆由資料包驅動。
    /// </summary>
    public static class MoonArrowEngineInfo
    {
        public const string Version = SaveGame.CurrentEngineVersion;

        public static LoadedContent LoadContentFromDirectory(string resourceRootPath)
        {
            return new FileContentLoader(resourceRootPath).LoadCatalog();
        }
    }
}
