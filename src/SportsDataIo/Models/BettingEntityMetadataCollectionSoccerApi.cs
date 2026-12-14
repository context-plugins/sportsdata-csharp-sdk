using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollectionSoccerApi
{
    /// <summary>
    /// The list of the bet types that can be found within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadataSoccerApi>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types within a Betting Event (e.g. Game Line, Team prop, Player Future, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadataSoccerApi>? BettingMarketTypes { get; init; }

    /// <summary>
    /// The name of the period type of a market (e.g. Regular Season; 1st half; 90 Minutes and Stoppage Time; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadataSoccerApi>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes (e.g. Game, Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadataSoccerApi>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadataSoccerApi>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEntityMetadataCollectionSoccerApi? other)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
