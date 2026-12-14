using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketResultCfbApi
{
    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// ID that distinguishes the different types of Market Types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypeID")]
    public int? BettingMarketTypeId { get; init; }

    /// <summary>
    /// The type of Market Type (e.g. Player Prop, Team Prop, Game Prop, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketType")]
    public string? BettingMarketType { get; init; }

    /// <summary>
    /// The ID associated with the name of the bet type within a market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetTypeID")]
    public int? BettingBetTypeId { get; init; }

    /// <summary>
    /// The name of the bet type within a market (e.g. Total Points, Moneyline, Spread, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetType")]
    public string? BettingBetType { get; init; }

    /// <summary>
    /// The BettingPeriodTypeID of this type of market which we can result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypeID")]
    public int? BettingPeriodTypeId { get; init; }

    /// <summary>
    /// The BettingPeriodType of this market (e.g. Full Game; 1st Quarter; Overtime; Regular Season)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodType")]
    public string? BettingPeriodType { get; init; }

    /// <summary>
    /// The generic name of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique ID of the team associated with this betting market result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The key of the team tied to this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamKey")]
    public string? TeamKey { get; init; }

    /// <summary>
    /// The unique ID of the player as assigned by SportsDataIO tied this market result (if applicable). Note: this ID remains with the player their entire collegiate career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The name of the player tied to this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerName")]
    public string? PlayerName { get; init; }

    /// <summary>
    /// The list of outcomes under this market with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeResults")]
    public IReadOnlyList<BettingOutcomeResultCfbApi>? BettingOutcomeResults { get; init; }

    /// <summary>
    /// Indicates whether resulting is supported for this kind of BettingMarket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMarketResultingSupported")]
    public bool? IsMarketResultingSupported { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingMarketResultCfbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BettingMarketId.ValueEquals(other.BettingMarketId)
            && BettingMarketTypeId.ValueEquals(other.BettingMarketTypeId)
            && BettingMarketType.ValueEquals(other.BettingMarketType)
            && BettingBetTypeId.ValueEquals(other.BettingBetTypeId)
            && BettingBetType.ValueEquals(other.BettingBetType)
            && BettingPeriodTypeId.ValueEquals(other.BettingPeriodTypeId)
            && BettingPeriodType.ValueEquals(other.BettingPeriodType)
            && Name.ValueEquals(other.Name)
            && TeamId.ValueEquals(other.TeamId)
            && TeamKey.ValueEquals(other.TeamKey)
            && PlayerId.ValueEquals(other.PlayerId)
            && PlayerName.ValueEquals(other.PlayerName)
            && BettingOutcomeResults.ValueEquals(other.BettingOutcomeResults)
            && IsMarketResultingSupported.ValueEquals(other.IsMarketResultingSupported)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BettingMarketId);
        hash.AddValue(BettingMarketTypeId);
        hash.AddValue(BettingMarketType);
        hash.AddValue(BettingBetTypeId);
        hash.AddValue(BettingBetType);
        hash.AddValue(BettingPeriodTypeId);
        hash.AddValue(BettingPeriodType);
        hash.AddValue(Name);
        hash.AddValue(TeamId);
        hash.AddValue(TeamKey);
        hash.AddValue(PlayerId);
        hash.AddValue(PlayerName);
        hash.AddValue(BettingOutcomeResults);
        hash.AddValue(IsMarketResultingSupported);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
