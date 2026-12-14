using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEntityMetadataCollectionCfbApi
{
    /// <summary>
    /// The list of the bet types that can be found within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingBetTypes { get; init; }

    /// <summary>
    /// A list of the possible Market Types within a Betting Event (e.g. Game Line, Team prop, Player Future, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingMarketTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingPeriodTypes (e.g. Full Game; Regulation; 1st Quarter)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingPeriodTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingEventTypes - Game or Future
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingEventTypes { get; init; }

    /// <summary>
    /// A list of the possible BettingOutcomeTypes (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingOutcomeTypes { get; init; }

    /// <summary>
    /// A list of the combinations of BettingMarketTypeID, BettingBetTypeID, and BettingPeriodTypeID that will be resulted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultedMarketMetaData")]
    public IReadOnlyList<BettingResultingMetadataCfbApi>? ResultedMarketMetaData { get; init; }

    /// <summary>
    /// A list of the possible BettingResultTypes (e.g. Win; Loss; Push; Not Resulted; Incomplete)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingResultTypes")]
    public IReadOnlyList<BettingEntityMetadataCfbApi>? BettingResultTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEntityMetadataCollectionCfbApi? other)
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
