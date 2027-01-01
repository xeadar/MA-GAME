using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace MoonArrow.Engine.Models
{
    public sealed class JournalEntry
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("chapterId")] public string ChapterId { get; set; } = string.Empty;
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("body")] public string Body { get; set; } = string.Empty;
        [JsonProperty("experienced")] public bool Experienced { get; set; }

        public JournalEntry Clone()
        {
            return new JournalEntry
            {
                Id = Id,
                ChapterId = ChapterId,
                Title = Title,
                Body = Body,
                Experienced = Experienced
            };
        }
    }

    public sealed class ErosionState
    {
        [JsonProperty("metalizedFingers")] public List<string> MetalizedFingers { get; set; } = new List<string>();
        [JsonProperty("wrappedInCloth")] public bool WrappedInCloth { get; set; }
        [JsonProperty("detectedRateText")] public string DetectedRateText { get; set; }
        [JsonProperty("notes")] public List<string> Notes { get; set; } = new List<string>();

        public static ErosionState Opening() => new ErosionState();

        public ErosionState Clone()
        {
            return new ErosionState
            {
                MetalizedFingers = new List<string>(MetalizedFingers ?? new List<string>()),
                WrappedInCloth = WrappedInCloth,
                DetectedRateText = DetectedRateText,
                Notes = new List<string>(Notes ?? new List<string>())
            };
        }
    }

    public sealed class SaveGame
    {
        public const int CurrentSchemaVersion = 1;
        public const string CurrentEngineVersion = "0.1.0";

        [JsonProperty("saveSchemaVersion")] public int SaveSchemaVersion { get; set; }
        [JsonProperty("engineVersion")] public string EngineVersion { get; set; } = string.Empty;
        [JsonProperty("contentPackVersions")] public Dictionary<string, string> ContentPackVersions { get; set; } = new Dictionary<string, string>();
        [JsonProperty("volumeId")] public string VolumeId { get; set; } = string.Empty;
        [JsonProperty("chapterId")] public string ChapterId { get; set; } = string.Empty;
        [JsonProperty("sceneId")] public string SceneId { get; set; } = string.Empty;
        [JsonProperty("beatId")] public string BeatId { get; set; }
        [JsonProperty("flags")] public Dictionary<string, bool> Flags { get; set; } = new Dictionary<string, bool>();
        [JsonProperty("party")] public List<string> Party { get; set; } = new List<string>();
        [JsonProperty("inventory")] public List<string> Inventory { get; set; } = new List<string>();
        [JsonProperty("records")] public List<JournalEntry> Records { get; set; } = new List<JournalEntry>();
        [JsonProperty("experiencedHotspotIds")] public List<string> ExperiencedHotspotIds { get; set; } = new List<string>();
        [JsonProperty("experiencedFactIds")] public List<string> ExperiencedFactIds { get; set; } = new List<string>();
        [JsonProperty("erosionState")] public ErosionState ErosionState { get; set; } = ErosionState.Opening();
        [JsonProperty("weaponFormsUnlocked")] public List<string> WeaponFormsUnlocked { get; set; } = new List<string>();
        [JsonProperty("jobState")] public string JobState { get; set; }
        [JsonProperty("guildState")] public string GuildState { get; set; }
        [JsonProperty("encounterOutcomes")] public Dictionary<string, string> EncounterOutcomes { get; set; } = new Dictionary<string, string>();
        [JsonProperty("completedChapterIds")] public List<string> CompletedChapterIds { get; set; } = new List<string>();
        [JsonProperty("currentPlaceId")] public string CurrentPlaceId { get; set; }
        [JsonProperty("settings")] public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
        [JsonProperty("legacy")] public Dictionary<string, string> Legacy { get; set; } = new Dictionary<string, string>();

        public static SaveGame NewGame()
        {
            return new SaveGame
            {
                SaveSchemaVersion = CurrentSchemaVersion,
                EngineVersion = CurrentEngineVersion,
                ContentPackVersions = new Dictionary<string, string> { ["v1.core"] = "0.1.0" },
                VolumeId = "v1",
                ChapterId = "v1.ch000",
                SceneId = "scene.ch000.wedge",
                BeatId = "v1.ch000.beat.wedge",
                Flags = new Dictionary<string, bool>
                {
                    ["pov.shirada"] = true,
                    ["lulu.present"] = false
                },
                Party = new List<string> { "char.unknownTraveler" },
                Inventory = new List<string>(),
                Records = new List<JournalEntry>(),
                ExperiencedHotspotIds = new List<string>(),
                ExperiencedFactIds = new List<string>(),
                ErosionState = ErosionState.Opening(),
                WeaponFormsUnlocked = new List<string>(),
                JobState = null,
                GuildState = null,
                EncounterOutcomes = new Dictionary<string, string>(),
                CompletedChapterIds = new List<string>(),
                CurrentPlaceId = "place.ch000.wedge",
                Settings = new Dictionary<string, string>(),
                Legacy = new Dictionary<string, string>()
            };
        }

        public SaveGame Clone()
        {
            return new SaveGame
            {
                SaveSchemaVersion = SaveSchemaVersion,
                EngineVersion = EngineVersion,
                ContentPackVersions = new Dictionary<string, string>(ContentPackVersions ?? new Dictionary<string, string>()),
                VolumeId = VolumeId,
                ChapterId = ChapterId,
                SceneId = SceneId,
                BeatId = BeatId,
                Flags = new Dictionary<string, bool>(Flags ?? new Dictionary<string, bool>()),
                Party = new List<string>(Party ?? new List<string>()),
                Inventory = new List<string>(Inventory ?? new List<string>()),
                Records = (Records ?? new List<JournalEntry>()).Select(r => r.Clone()).ToList(),
                ExperiencedHotspotIds = new List<string>(ExperiencedHotspotIds ?? new List<string>()),
                ExperiencedFactIds = new List<string>(ExperiencedFactIds ?? new List<string>()),
                ErosionState = (ErosionState ?? ErosionState.Opening()).Clone(),
                WeaponFormsUnlocked = new List<string>(WeaponFormsUnlocked ?? new List<string>()),
                JobState = JobState,
                GuildState = GuildState,
                EncounterOutcomes = new Dictionary<string, string>(EncounterOutcomes ?? new Dictionary<string, string>()),
                CompletedChapterIds = new List<string>(CompletedChapterIds ?? new List<string>()),
                CurrentPlaceId = CurrentPlaceId,
                Settings = new Dictionary<string, string>(Settings ?? new Dictionary<string, string>()),
                Legacy = new Dictionary<string, string>(Legacy ?? new Dictionary<string, string>())
            };
        }
    }

    /// <summary>
    /// 舊版存檔（schema 0）：章次用整數，尚無知情欄位。
    /// </summary>
    public sealed class SaveGameV0
    {
        [JsonProperty("saveSchemaVersion")] public int SaveSchemaVersion { get; set; }
        [JsonProperty("chapter")] public int Chapter { get; set; }
        [JsonProperty("flags")] public Dictionary<string, bool> Flags { get; set; } = new Dictionary<string, bool>();
        [JsonProperty("inventory")] public List<string> Inventory { get; set; } = new List<string>();
    }
}
