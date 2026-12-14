using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollectionWnbaApi
{
    /// <summary>
    /// The list of the bet types that can be found within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible Market Types within a Betting Event (e.g. Game Line, Team prop, Player Future, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingPeriodTypes (e.g. Full Game, Regulation Time, 1st Half)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes (e.g. Game, Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingOutcomeTypes { get; init; }

    /// <summary>
    /// A list of the combinations of MarketType, BetType, &amp; PeriodType which we willl provide automated resulting for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultedMarketMetaData")]
    public IReadOnlyList<BettingResultingMetadataWnbaApi>? ResultedMarketMetaData { get; init; }

    /// <summary>
    /// A list of the possible BettingResultTypes (e.g. Win; Loss; Push; Not Resulted; Incomplete)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingResultTypes")]
    public IReadOnlyList<BettingEntityMetadataWnbaApi>? BettingResultTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEntityMetadataCollectionWnbaApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BettingBetTypes.ValueEquals(other.BettingBetTypes)
            && BettingMarketTypes.ValueEquals(other.BettingMarketTypes)
            && BettingPeriodTypes.ValueEquals(other.BettingPeriodTypes)
            && BettingEventTypes.ValueEquals(other.BettingEventTypes)
            && BettingOutcomeTypes.ValueEquals(other.BettingOutcomeTypes)
            && ResultedMarketMetaData.ValueEquals(other.ResultedMarketMetaData)
            && BettingResultTypes.ValueEquals(other.BettingResultTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BettingBetTypes);
        hash.AddValue(BettingMarketTypes);
        hash.AddValue(BettingPeriodTypes);
        hash.AddValue(BettingEventTypes);
        hash.AddValue(BettingOutcomeTypes);
        hash.AddValue(ResultedMarketMetaData);
        hash.AddValue(BettingResultTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
