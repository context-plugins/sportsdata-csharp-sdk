using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketSplitCfbApi
{
    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// The unique ID assocated with the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventID")]
    public int? BettingEventId { get; init; }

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
    /// The unique ID of the team associated with this betting market split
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
    /// The unique ID of the player as assigned by SportsDataIO tied this split (if applicable). Note: this ID remains with the player their entire collegiate career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The full name of the player associated (where applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerName")]
    public string? PlayerName { get; init; }

    /// <summary>
    /// A list of betting splits for a given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingSplits")]
    public IReadOnlyList<BettingSplitCfbApi>? BettingSplits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingMarketSplitCfbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BettingMarketId.ValueEquals(other.BettingMarketId)
            && BettingEventId.ValueEquals(other.BettingEventId)
            && BettingMarketTypeId.ValueEquals(other.BettingMarketTypeId)
            && BettingMarketType.ValueEquals(other.BettingMarketType)
            && BettingBetTypeId.ValueEquals(other.BettingBetTypeId)
            && BettingBetType.ValueEquals(other.BettingBetType)
            && BettingPeriodTypeId.ValueEquals(other.BettingPeriodTypeId)
            && BettingPeriodType.ValueEquals(other.BettingPeriodType)
            && TeamId.ValueEquals(other.TeamId)
            && TeamKey.ValueEquals(other.TeamKey)
            && PlayerId.ValueEquals(other.PlayerId)
            && PlayerName.ValueEquals(other.PlayerName)
            && BettingSplits.ValueEquals(other.BettingSplits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BettingMarketId);
        hash.AddValue(BettingEventId);
        hash.AddValue(BettingMarketTypeId);
        hash.AddValue(BettingMarketType);
        hash.AddValue(BettingBetTypeId);
        hash.AddValue(BettingBetType);
        hash.AddValue(BettingPeriodTypeId);
        hash.AddValue(BettingPeriodType);
        hash.AddValue(TeamId);
        hash.AddValue(TeamKey);
        hash.AddValue(PlayerId);
        hash.AddValue(PlayerName);
        hash.AddValue(BettingSplits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
