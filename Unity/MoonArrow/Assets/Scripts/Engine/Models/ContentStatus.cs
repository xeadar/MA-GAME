using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MoonArrow.Engine.Models
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ContentStatus
    {
        [EnumMember(Value = "sealed")] Sealed,
        [EnumMember(Value = "draft")] Draft,
        [EnumMember(Value = "outline")] Outline,
        [EnumMember(Value = "reserved")] Reserved
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BodyAccess
    {
        [EnumMember(Value = "draft")] Draft,
        [EnumMember(Value = "unavailable")] Unavailable,
        [EnumMember(Value = "outlineOnly")] OutlineOnly,
        [EnumMember(Value = "reserved")] Reserved
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PlayableState
    {
        [EnumMember(Value = "playable")] Playable,
        [EnumMember(Value = "indexedNotInteractive")] IndexedNotInteractive,
        [EnumMember(Value = "bodyUnavailable")] BodyUnavailable,
        [EnumMember(Value = "outlineSlot")] OutlineSlot,
        [EnumMember(Value = "reservedSlot")] ReservedSlot
    }
}
