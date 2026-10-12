using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollection1
{
    /// <summary>
    /// The list of the bet types that can be found within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types within a Betting Event (e.g. Game Line, Team prop, Player Future, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingMarketTypes { get; init; }

    /// <summary>
    /// The name of the period type of a market (e.g. Regular Season; 1st half; 90 Minutes and Stoppage Time; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes (e.g. Game, Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadata1>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
