using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollection4
{
    /// <summary>
    /// A list of the bet types that can be found within a market (e.g. Total Significant Strikes Landed; To Win by Unanimous Decision; Moneyline)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types that can be found within a market (e.g. Fight Line; Fighter Prop)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the period types that can be found within a market (e.g. Round 1; Round 2; Full Fight)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible betting events
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Under; Over; X+; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
