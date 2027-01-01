using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MoonArrow.Engine.Combat
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum EncounterMode
    {
        [EnumMember(Value = "observe")] Observe,
        [EnumMember(Value = "avoid")] Avoid,
        [EnumMember(Value = "coreStop")] CoreStop,
        [EnumMember(Value = "partyClash")] PartyClash,
        [EnumMember(Value = "trialRecord")] TrialRecord
    }

    public sealed class EncounterRequest
    {
        [JsonProperty("encounterId")] public string EncounterId { get; set; } = string.Empty;
        [JsonProperty("mode")] public EncounterMode Mode { get; set; }
        [JsonProperty("participants")] public List<string> Participants { get; set; } = new List<string>();
        [JsonProperty("dutyId")] public string DutyId { get; set; }
        [JsonProperty("combatProfileId")] public string CombatProfileId { get; set; }
    }

    public sealed class EncounterOutcome
    {
        [JsonProperty("encounterId")] public string EncounterId { get; set; } = string.Empty;
        [JsonProperty("resolved")] public bool Resolved { get; set; }
        [JsonProperty("summary")] public string Summary { get; set; } = string.Empty;
    }

    /// <summary>
    /// 戰鬥擴充位。後期接入實作，不改存檔主結構。
    /// </summary>
    public interface ICombatModule
    {
        EncounterOutcome Resolve(EncounterRequest request);
    }

    /// <summary>
    /// 第一期空實作：只回傳未接入說明，不假裝已有戰鬥。
    /// </summary>
    public sealed class ReservedCombatModule : ICombatModule
    {
        public EncounterOutcome Resolve(EncounterRequest request)
        {
            return new EncounterOutcome
            {
                EncounterId = request?.EncounterId ?? string.Empty,
                Resolved = false,
                Summary = "戰鬥擴充位尚未接入。"
            };
        }
    }
}
