using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record BettingEntityMetadata1
{
    /// <summary>
    /// The ID of the record. Unique only within the same entity type (i.e. BettingMarketType Ids overlap with BettingBetType Ids).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordID")]
    public int? RecordId { get; init; }

    /// <summary>
    /// Denotes the name of the type (e.g. Betting Market Type, Betting Event Type, Betting Period Type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Whether or not this market is currently in use
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
