using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollection2
{
    /// <summary>
    /// The list of the bet types that can be found within a market (e.g. Best Score; Tournament Winner; Top 10 Finish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types within a betting event (e.g. Tournament Prop; Matchup Prop; Group Prop)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible period types within a betting event (e.g. Round 1, Through Round 2; Tournament)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible betting outcomes types (e.g. Yes; No)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
