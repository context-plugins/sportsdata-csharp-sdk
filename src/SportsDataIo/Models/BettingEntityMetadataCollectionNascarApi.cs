using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollectionNascarApi
{
    /// <summary>
    /// The list of the bet types that can be found within a market (e.g. Race Winner; Top 3 Finish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadataNascarApi>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible market types within a betting event (e.g. Race Line; Drive Future)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadataNascarApi>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible period types within a betting event (e.g. Race; Truck Series; Cup Series)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadataNascarApi>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadataNascarApi>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible betting outcomes types (e.g. Yes; No)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadataNascarApi>? BettingOutcomeTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEntityMetadataCollectionNascarApi? other)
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
