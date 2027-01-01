using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MoonArrow.Engine.Models
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum KnowledgeLayer
    {
        [EnumMember(Value = "author")] Author,
        [EnumMember(Value = "character")] Character,
        [EnumMember(Value = "player")] Player
    }

    public sealed class Fact
    {
        [JsonProperty("id")] public string Id { get; set; } = string.Empty;
        [JsonProperty("layer")] public KnowledgeLayer Layer { get; set; }
        [JsonProperty("knownBy")] public List<string> KnownBy { get; set; } = new List<string>();
        [JsonProperty("revealFlag")] public string RevealFlag { get; set; }
        [JsonProperty("text")] public string Text { get; set; } = string.Empty;

        public Fact() { }

        public Fact(
            string id,
            KnowledgeLayer layer,
            List<string> knownBy = null,
            string revealFlag = null,
            string text = "")
        {
            Id = id ?? string.Empty;
            Layer = layer;
            KnownBy = knownBy ?? new List<string>();
            RevealFlag = revealFlag;
            Text = text ?? string.Empty;
        }
    }
}
