using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollection3
{
    /// <summary>
    /// The list of the bet types that can be found within a market (e.g. Race Winner; Top 3 Finish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadata2>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types within a betting event (e.g. Race Line; Drive Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadata2>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible period types within a betting event (e.g. Race; Truck Series; Cup Series)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadata2>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadata2>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible betting outcomes types (e.g. Yes; No)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadata2>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
