using System.Collections.Generic;
using Newtonsoft.Json;

namespace MoonArrow.Engine.Models
{
    public sealed class ContentManifest
    {
        [JsonProperty("schemaVersion")] public int SchemaVersion { get; set; }
        [JsonProperty("engineVersion")] public string EngineVersion { get; set; } = string.Empty;
        [JsonProperty("volumeId")] public string VolumeId { get; set; } = string.Empty;
        [JsonProperty("volumeTitle")] public string VolumeTitle { get; set; } = string.Empty;
        [JsonProperty("packs")] public List<PackRef> Packs { get; set; } = new List<PackRef>();
    }

    public sealed class PackRef
    {
        [JsonProperty("packId")] public string PackId { get; set; } = string.Empty;
        [JsonProperty("version")] public string Version { get; set; } = string.Empty;
        [JsonProperty("minEngineVersion")] public string MinEngineVersion { get; set; } = string.Empty;
    }

    public sealed class ArcRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("volumeId")] public string VolumeId { get; set; } = string.Empty;
        [JsonProperty("index")] public int Index { get; set; }
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("chapterStart")] public int ChapterStart { get; set; }
        [JsonProperty("chapterEnd")] public int ChapterEnd { get; set; }
        [JsonProperty("outlineFocus")] public string OutlineFocus { get; set; } = string.Empty;
    }

    public sealed class GameSectionRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("subtitle")] public string Subtitle { get; set; } = string.Empty;
        [JsonProperty("chapterStart")] public int ChapterStart { get; set; }
        [JsonProperty("chapterEnd")] public int ChapterEnd { get; set; }
    }

    public sealed class ChapterBeat
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("summary")] public string Summary { get; set; } = string.Empty;
    }

    public sealed class ChapterRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("volumeId")] public string VolumeId { get; set; } = string.Empty;
        [JsonProperty("index")] public int Index { get; set; }
        [JsonProperty("arcId")] public string ArcId { get; set; } = string.Empty;
        [JsonProperty("gameSectionId")] public string GameSectionId { get; set; }
        [JsonProperty("titleFromOutline")] public string TitleFromOutline { get; set; } = string.Empty;
        [JsonProperty("outlineRecordStatus")] public string OutlineRecordStatus { get; set; } = string.Empty;
        [JsonProperty("contentStatus")] public ContentStatus ContentStatus { get; set; }
        [JsonProperty("bodyAccess")] public BodyAccess BodyAccess { get; set; }
        [JsonProperty("playableState")] public PlayableState PlayableState { get; set; }
        [JsonProperty("sourceRef")] public string SourceRef { get; set; } = string.Empty;
        [JsonProperty("unlockFlags")] public List<string> UnlockFlags { get; set; } = new List<string>();
        [JsonProperty("beats")] public List<ChapterBeat> Beats { get; set; } = new List<ChapterBeat>();
        [JsonProperty("playableScriptPackId")] public string PlayableScriptPackId { get; set; }
        [JsonProperty("outlineCore")] public List<string> OutlineCore { get; set; } = new List<string>();
        [JsonProperty("notes")] public string Notes { get; set; }

        [JsonIgnore]
        public bool IsPlayable => PlayableState == PlayableState.Playable && !string.IsNullOrEmpty(PlayableScriptPackId);
    }

    public sealed class VolumeCatalog
    {
        [JsonProperty("volumeId")] public string VolumeId { get; set; } = string.Empty;
        [JsonProperty("arcs")] public List<ArcRecord> Arcs { get; set; } = new List<ArcRecord>();
        [JsonProperty("gameSections")] public List<GameSectionRecord> GameSections { get; set; } = new List<GameSectionRecord>();
        [JsonProperty("chapters")] public List<ChapterRecord> Chapters { get; set; } = new List<ChapterRecord>();
    }

    public sealed class LocationRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("arcId")] public string ArcId { get; set; } = string.Empty;
        [JsonProperty("displayName")] public string DisplayName { get; set; } = string.Empty;
        [JsonProperty("modernAffiliation")] public string ModernAffiliation { get; set; }
    }

    public sealed class ItemRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("playerVisibleName")] public string PlayerVisibleName { get; set; } = string.Empty;
        [JsonProperty("trueCategory")] public string TrueCategory { get; set; }
        [JsonProperty("authorOnly")] public bool AuthorOnly { get; set; }
    }

    public sealed class RecordFragment
    {
        [JsonProperty("text")] public string Text { get; set; } = string.Empty;
        [JsonProperty("missing")] public bool Missing { get; set; }

        public RecordFragment() { }

        public RecordFragment(string text, bool missing)
        {
            Text = text ?? string.Empty;
            Missing = missing;
        }
    }

    public sealed class RecordDefinition
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("placeId")] public string PlaceId { get; set; } = string.Empty;
        [JsonProperty("anchorItemId")] public string AnchorItemId { get; set; } = string.Empty;
        [JsonProperty("fragments")] public List<RecordFragment> Fragments { get; set; } = new List<RecordFragment>();
        [JsonProperty("missingMask")] public List<string> MissingMask { get; set; } = new List<string>();
        [JsonProperty("characterVisible")] public bool CharacterVisible { get; set; }
    }

    public sealed class HotspotDefinition
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("name")] public string Name { get; set; } = string.Empty;
        [JsonProperty("inspectText")] public string InspectText { get; set; } = string.Empty;
        [JsonProperty("journalTitle")] public string JournalTitle { get; set; }
        [JsonProperty("journalBody")] public string JournalBody { get; set; }
        [JsonProperty("requiresFlags")] public List<string> RequiresFlags { get; set; } = new List<string>();
        [JsonProperty("hiddenIfFlags")] public List<string> HiddenIfFlags { get; set; } = new List<string>();
        [JsonProperty("setsFlags")] public List<string> SetsFlags { get; set; } = new List<string>();
        [JsonProperty("grantsItems")] public List<string> GrantsItems { get; set; } = new List<string>();
        [JsonProperty("nextSceneId")] public string NextSceneId { get; set; }
        [JsonProperty("erosionEvent")] public string ErosionEvent { get; set; }
        [JsonProperty("requiresItem")] public string RequiresItem { get; set; }
        [JsonProperty("revealsFactIds")] public List<string> RevealsFactIds { get; set; } = new List<string>();
    }

    public sealed class SceneAction
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("resultText")] public string ResultText { get; set; } = string.Empty;
        [JsonProperty("requiresFlags")] public List<string> RequiresFlags { get; set; } = new List<string>();
        [JsonProperty("hiddenIfFlags")] public List<string> HiddenIfFlags { get; set; } = new List<string>();
        [JsonProperty("setsFlags")] public List<string> SetsFlags { get; set; } = new List<string>();
        [JsonProperty("nextSceneId")] public string NextSceneId { get; set; }
        [JsonProperty("completesChapter")] public bool CompletesChapter { get; set; }
        [JsonProperty("erosionEvent")] public string ErosionEvent { get; set; }
        [JsonProperty("grantsItems")] public List<string> GrantsItems { get; set; } = new List<string>();
        [JsonProperty("revealsFactIds")] public List<string> RevealsFactIds { get; set; } = new List<string>();
    }

    public sealed class SceneDefinition
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("title")] public string Title { get; set; } = string.Empty;
        [JsonProperty("locationId")] public string LocationId { get; set; } = string.Empty;
        [JsonProperty("narration")] public List<string> Narration { get; set; } = new List<string>();
        [JsonProperty("hotspots")] public List<HotspotDefinition> Hotspots { get; set; } = new List<HotspotDefinition>();
        [JsonProperty("actions")] public List<SceneAction> Actions { get; set; } = new List<SceneAction>();
        [JsonProperty("recordIds")] public List<string> RecordIds { get; set; } = new List<string>();
    }

    public sealed class ScriptPack
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("chapterId")] public string ChapterId { get; set; } = string.Empty;
        [JsonProperty("startSceneId")] public string StartSceneId { get; set; } = string.Empty;
        [JsonProperty("locations")] public List<LocationRecord> Locations { get; set; } = new List<LocationRecord>();
        [JsonProperty("items")] public List<ItemRecord> Items { get; set; } = new List<ItemRecord>();
        [JsonProperty("records")] public List<RecordDefinition> Records { get; set; } = new List<RecordDefinition>();
        [JsonProperty("scenes")] public List<SceneDefinition> Scenes { get; set; } = new List<SceneDefinition>();
    }

    public sealed class ChapterDataPack
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("chapterId")] public string ChapterId { get; set; } = string.Empty;
        [JsonProperty("formatVersion")] public int FormatVersion { get; set; }
        [JsonProperty("interactive")] public bool Interactive { get; set; }
        [JsonProperty("statusNote")] public string StatusNote { get; set; } = string.Empty;
        [JsonProperty("locations")] public List<LocationRecord> Locations { get; set; } = new List<LocationRecord>();
        [JsonProperty("items")] public List<ItemRecord> Items { get; set; } = new List<ItemRecord>();
        [JsonProperty("records")] public List<RecordDefinition> Records { get; set; } = new List<RecordDefinition>();
        [JsonProperty("scenes")] public List<SceneDefinition> Scenes { get; set; } = new List<SceneDefinition>();
        [JsonProperty("outlineBeats")] public List<ChapterBeat> OutlineBeats { get; set; } = new List<ChapterBeat>();
    }

    public sealed class BiblePack
    {
        [JsonProperty("facts")] public List<Fact> Facts { get; set; } = new List<Fact>();
        [JsonProperty("characters")] public List<CharacterRecord> Characters { get; set; } = new List<CharacterRecord>();
        [JsonProperty("items")] public List<ItemRecord> Items { get; set; } = new List<ItemRecord>();
    }

    public sealed class CharacterRecord
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("names")] public List<string> Names { get; set; } = new List<string>();
        [JsonProperty("roleKnown")] public Dictionary<string, string> RoleKnown { get; set; } = new Dictionary<string, string>();
        [JsonProperty("authorOnly")] public Dictionary<string, string> AuthorOnly { get; set; } = new Dictionary<string, string>();
    }
}
