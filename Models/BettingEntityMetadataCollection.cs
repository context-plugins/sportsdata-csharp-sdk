using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record BettingEntityMetadataCollection
{
    /// <summary>
    /// The list of the bet types that can be found within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible Market Types within a Betting Event (e.g. Game Line, Team prop, Player Future, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingPeriodTypes (e.g. Full Game, Regulation Time, 1st Half)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes (e.g. Game; Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingOutcomeTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingResultTypes (e.g. Win; Loss; Push; Not Resulted; Incomplete)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingResultTypes")]
    public IReadOnlyList<BettingEntityMetadata>? BettingResultTypes { get; init; }

    /// <summary>
    /// A list of the combinations of BettingMarketTypeID, BettingBetTypeID, and BettingPeriodTypeID that will be resulted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultedMarketMetaData")]
    public IReadOnlyList<BettingResultingMetadata>? ResultedMarketMetaData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
