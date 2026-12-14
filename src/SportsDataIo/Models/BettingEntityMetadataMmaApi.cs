using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataMmaApi
{
    /// <summary>
    /// The ID of the record. Unique only within the same entity type (i.e. BettingMarketType IDs have commonality with BettingBetType IDs)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordId")]
    public int? RecordId { get; init; }

    /// <summary>
    /// Denotes the name of the type  (e.g. Betting Market Type, Betting Event Type, Betting Period Type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Whether or not this market is currently is use
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
