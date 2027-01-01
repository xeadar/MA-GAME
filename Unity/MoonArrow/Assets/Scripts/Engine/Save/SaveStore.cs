using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MoonArrow.Engine.Loading;
using MoonArrow.Engine.Models;
using Newtonsoft.Json;

namespace MoonArrow.Engine.Save
{
    public interface ISaveMigrator
    {
        SaveGame Migrate(byte[] data);
        SaveGame Migrate(string json);
    }

    public enum SaveErrorCode
    {
        UnsupportedSchema,
        DecodingFailed
    }

    public sealed class SaveException : Exception
    {
        public SaveErrorCode Code { get; }
        public int? SchemaVersion { get; }

        public SaveException(SaveErrorCode code, string message, int? schemaVersion = null)
            : base(message)
        {
            Code = code;
            SchemaVersion = schemaVersion;
        }
    }

    public sealed class SaveMigrator : ISaveMigrator
    {
        private sealed class VersionProbe
        {
            [JsonProperty("saveSchemaVersion")] public int? SaveSchemaVersion { get; set; }
            [JsonProperty("chapter")] public int? Chapter { get; set; }
        }

        public SaveGame Migrate(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                throw new SaveException(SaveErrorCode.DecodingFailed, "存檔無法讀取。");
            }
            return Migrate(Encoding.UTF8.GetString(data));
        }

        public SaveGame Migrate(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new SaveException(SaveErrorCode.DecodingFailed, "存檔無法讀取。");
            }

            json = json.TrimStart('\uFEFF');

            VersionProbe probe;
            try
            {
                probe = JsonConvert.DeserializeObject<VersionProbe>(json);
            }
            catch (Exception ex)
            {
                throw new SaveException(SaveErrorCode.DecodingFailed, $"存檔無法讀取：{ex.Message}");
            }

            if (probe == null)
            {
                throw new SaveException(SaveErrorCode.DecodingFailed, "存檔無法讀取。");
            }

            var version = probe.SaveSchemaVersion ?? 0;
            switch (version)
            {
                case 0:
                {
                    var v0 = JsonConvert.DeserializeObject<SaveGameV0>(json);
                    if (v0 == null)
                    {
                        throw new SaveException(SaveErrorCode.DecodingFailed, "存檔無法讀取。");
                    }
                    return MigrateV0(v0);
                }
                case 1:
                {
                    var v1 = JsonConvert.DeserializeObject<SaveGame>(json);
                    if (v1 == null)
                    {
                        throw new SaveException(SaveErrorCode.DecodingFailed, "存檔無法讀取。");
                    }
                    EnsureDefaults(v1);
                    return v1;
                }
                default:
                    throw new SaveException(
                        SaveErrorCode.UnsupportedSchema,
                        $"不支援的存檔版本：{version}",
                        version);
            }
        }

        public SaveGame MigrateV0(SaveGameV0 v0)
        {
            var save = SaveGame.NewGame();
            save.ChapterId = ChapterId.V1(v0.Chapter);
            save.Flags = new Dictionary<string, bool>(v0.Flags ?? new Dictionary<string, bool>());
            save.Inventory = new List<string>(v0.Inventory ?? new List<string>());
            save.Legacy["migratedFrom"] = "0";
            save.Legacy["v0.chapter"] = v0.Chapter.ToString();
            ChapterProgress.ApplyDefaultEntry(save);
            return save;
        }

        private static void EnsureDefaults(SaveGame save)
        {
            save.ContentPackVersions ??= new Dictionary<string, string>();
            save.Flags ??= new Dictionary<string, bool>();
            save.Party ??= new List<string>();
            save.Inventory ??= new List<string>();
            save.Records ??= new List<JournalEntry>();
            save.ExperiencedHotspotIds ??= new List<string>();
            save.ExperiencedFactIds ??= new List<string>();
            save.ErosionState ??= ErosionState.Opening();
            save.ErosionState.MetalizedFingers ??= new List<string>();
            save.ErosionState.Notes ??= new List<string>();
            save.WeaponFormsUnlocked ??= new List<string>();
            save.EncounterOutcomes ??= new Dictionary<string, string>();
            save.CompletedChapterIds ??= new List<string>();
            save.Settings ??= new Dictionary<string, string>();
            save.Legacy ??= new Dictionary<string, string>();
        }
    }

    /// <summary>
    /// 章節進度入口。遷移或還原時，場景與地點必須屬於目前章節。
    /// </summary>
    public static class ChapterProgress
    {
        private static readonly Dictionary<string, (string SceneId, string PlaceId, string BeatId)> DefaultEntries =
            new Dictionary<string, (string, string, string)>
            {
                ["v1.ch000"] = ("scene.ch000.wedge", "place.ch000.wedge", "v1.ch000.beat.wedge"),
                ["v1.ch001"] = ("scene.ch001.cocoon", "place.ch001.void", "v1.ch001.beat.start"),
                ["v1.ch002"] = ("scene.ch002.dust", "place.ch002.crystalCave", "v1.ch002.beat.start"),
                ["v1.ch003"] = ("scene.ch003.edge", "place.ch003.mirrorEdge", "v1.ch003.beat.start"),
                ["v1.ch004"] = ("scene.ch004.mouth", "place.ch004.caveMouth", "v1.ch004.beat.start"),
                ["v1.ch005"] = ("scene.ch005.afterFruit", "place.ch005.gearShade", "v1.ch005.beat.start"),
                ["v1.ch006"] = ("scene.ch006.villageStart", "place.ch006.village", "v1.ch006.beat.start"),
                ["v1.ch007"] = ("scene.ch007.plaza", "place.ch007.plaza", "v1.ch007.beat.start"),
                ["v1.ch008"] = ("scene.ch008.towerApproach", "place.ch008.towerApproach", "v1.ch008.beat.start"),
                ["v1.ch009"] = ("scene.ch009.rooftop", "place.ch009.rooftop", "v1.ch009.beat.start"),
                ["v1.ch010"] = ("scene.ch010.controlAfter", "place.ch010.controlRoom", "v1.ch010.beat.start"),
                ["v1.ch011"] = ("scene.ch011.standbyBreak", "place.ch011.standby", "v1.ch011.beat.start"),
                ["v1.ch012"] = ("scene.ch012.breakMirror", "place.ch012.mirrorCliff", "v1.ch012.beat.start"),
                ["v1.ch013"] = ("scene.ch013.recessMorning", "place.ch013.rockRecess", "v1.ch013.beat.start"),
                ["v1.ch014"] = ("scene.ch014.platformDawn", "place.ch014.highPlatform", "v1.ch014.beat.start"),
                ["v1.ch015"] = ("scene.ch015.leavePavilion", "place.ch015.oldRoad", "v1.ch015.beat.start"),
                ["v1.ch016"] = ("scene.ch016.collapsedGate", "place.ch016.collapsedGate", "v1.ch016.beat.start"),
                ["v1.ch017"] = ("scene.ch017.followFigure", "place.ch017.wallFoot", "v1.ch017.beat.start"),
                ["v1.ch018"] = ("scene.ch018.meetScavengers", "place.ch018.observeRoom", "v1.ch018.beat.start"),
                ["v1.ch019"] = ("scene.ch019.handSeen", "place.ch019.observeRoom", "v1.ch019.beat.start"),
                ["v1.ch020"] = ("scene.ch020.cityRoad", "place.ch020.cityRoad", "v1.ch020.beat.start"),
                ["v1.ch021"] = ("scene.ch021.southGate", "place.ch021.southGate", "v1.ch021.beat.start"),
                ["v1.ch022"] = ("scene.ch022.afterCup", "place.ch022.crackedCup", "v1.ch022.beat.start"),
                ["v1.ch023"] = ("scene.ch023.morningHouse", "place.ch023.morningHouse", "v1.ch023.beat.start"),
                ["v1.ch024"] = ("scene.ch024.leaveGuild", "place.ch024.valzanStreet", "v1.ch024.beat.start"),
                ["v1.ch025"] = ("scene.ch025.canalAlley", "place.ch025.canalAlley", "v1.ch025.beat.start")
            };

        public static void ApplyDefaultEntry(SaveGame save)
        {
            if (DefaultEntries.TryGetValue(save.ChapterId ?? string.Empty, out var entry))
            {
                save.SceneId = entry.SceneId;
                save.CurrentPlaceId = entry.PlaceId;
                save.BeatId = entry.BeatId;
                return;
            }

            if ((save.SceneId?.StartsWith("scene.ch000") ?? false)
                || (save.CurrentPlaceId?.StartsWith("place.ch000") ?? false))
            {
                save.SceneId = string.Empty;
                save.CurrentPlaceId = null;
                save.BeatId = null;
            }
        }

        public static void Normalize(SaveGame save, LoadedContent content)
        {
            if (save.CompletedChapterIds.Contains(save.ChapterId))
            {
                var nextId = NextPlayableChapterId(save.ChapterId, content);
                if (!string.IsNullOrEmpty(nextId))
                {
                    save.ChapterId = nextId;
                    ApplyDefaultEntry(save);
                }
            }

            var chapter = content.GetChapter(save.ChapterId);
            if (chapter == null) return;
            var script = content.GetScript(chapter);
            if (script == null) return;

            var sceneExists = script.Scenes.Any(s => s.Id == save.SceneId);
            if (!sceneExists)
            {
                save.SceneId = script.StartSceneId;
            }

            var currentScene = script.Scenes.FirstOrDefault(s => s.Id == save.SceneId);
            if (currentScene != null)
            {
                save.CurrentPlaceId = currentScene.LocationId;
            }

            SyncParty(save);
        }

        public static string NextPlayableChapterId(string chapterId, LoadedContent content)
        {
            var chapter = content.GetChapter(chapterId);
            if (chapter == null) return null;
            var next = content.Catalog.Chapters.FirstOrDefault(c => c.Index == chapter.Index + 1);
            return next != null && next.IsPlayable ? next.Id : null;
        }

        public static void SyncParty(SaveGame save)
        {
            if (save.Flags.TryGetValue("ch03.rememberedName", out var remembered) && remembered)
            {
                save.Party.RemoveAll(id => id == "char.unknownTraveler");
                if (!save.Party.Contains("char.shirada"))
                {
                    save.Party.Insert(0, "char.shirada");
                }
            }

            if (save.Flags.TryGetValue("lulu.present", out var lulu) && lulu && !save.Party.Contains("char.lulunarde"))
            {
                save.Party.Add("char.lulunarde");
            }
        }
    }

    public sealed class FileSaveStore
    {
        public string DirectoryPath { get; }
        public SaveMigrator Migrator { get; }
        public string SlotName { get; }

        public FileSaveStore(string directoryPath, SaveMigrator migrator = null, string slotName = "slot1.json")
        {
            DirectoryPath = directoryPath;
            Migrator = migrator ?? new SaveMigrator();
            SlotName = slotName;
        }

        public string FilePath => Path.Combine(DirectoryPath, SlotName);

        public bool HasSave() => File.Exists(FilePath);

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public void Save(SaveGame game)
        {
            Directory.CreateDirectory(DirectoryPath);
            var json = JsonConvert.SerializeObject(game, Formatting.Indented);
            var tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, json, Utf8NoBom);
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
            File.Move(tempPath, FilePath);
        }

        public SaveGame Load()
        {
            var bytes = File.ReadAllBytes(FilePath);
            return Migrator.Migrate(bytes);
        }
    }
}
