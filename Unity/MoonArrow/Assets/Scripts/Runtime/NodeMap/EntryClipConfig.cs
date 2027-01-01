using System;
using System.IO;
using UnityEngine;

namespace MoonArrow.Runtime
{
    [Serializable]
    public sealed class EntryClipConfigData
    {
        public string relativePath = "Prototype/pv-placeholder.mp4";
        public string placeholderLabel = "PV 片段";
        public string note = string.Empty;
    }

    /// <summary>
    /// 進入世界片段路徑可設定。預設讀 StreamingAssets/Prototype/entry-clip.json。
    /// 不把大型 PV 原片放進倉庫。
    /// </summary>
    public static class EntryClipConfig
    {
        public const string ConfigRelativePath = "Prototype/entry-clip.json";

        public static EntryClipConfigData Load()
        {
            var data = new EntryClipConfigData();
            try
            {
                var configPath = Path.Combine(Application.streamingAssetsPath, ConfigRelativePath);
                if (File.Exists(configPath))
                {
                    var json = File.ReadAllText(configPath);
                    var loaded = JsonUtility.FromJson<EntryClipConfigData>(json);
                    if (loaded != null) data = loaded;
                }
            }
            catch (Exception)
            {
                // 讀不到設定時沿用預設佔位片段。
            }

            if (string.IsNullOrEmpty(data.relativePath))
            {
                data.relativePath = "Prototype/pv-placeholder.mp4";
            }

            if (string.IsNullOrEmpty(data.placeholderLabel))
            {
                data.placeholderLabel = "PV 片段";
            }

            return data;
        }

        public static string ResolveClipPath(EntryClipConfigData data)
        {
            var relative = data != null ? data.relativePath : "Prototype/pv-placeholder.mp4";
            if (Path.IsPathRooted(relative) && File.Exists(relative)) return relative;
            return Path.Combine(Application.streamingAssetsPath, relative);
        }
    }
}
