using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketSoccerApi
{
    /// <summary>
    /// The unique ID of the betting market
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
    /// The unique ID associated with the name of the market type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypeID")]
    public int? BettingMarketTypeId { get; init; }

    /// <summary>
    /// The name of the market type within a betting market (e.g. Player Prop, Team Prop, Game Prop, etc.)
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
    /// The name of the bet type within a market (e.g. Spread, Moneyline, Total Goals, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingBetType")]
    public string? BettingBetType { get; init; }

    /// <summary>
    /// The ID associated with the betting period type which we can result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypeID")]
    public int? BettingPeriodTypeId { get; init; }

    /// <summary>
    /// The name of the period type of a market (e.g. Regular Season; 1st half; 90 Minutes and Stoppage Time; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodType")]
    public string? BettingPeriodType { get; init; }

    /// <summary>
    /// The name of this betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique ID of the team associated with betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team associated with this betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamKey")]
    public string? TeamKey { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID stays with the player their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The player's full name tied to this betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerName")]
    public string? PlayerName { get; init; }

    /// <summary>
    /// The created date of this market (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when the betting market record was last updated (US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The sportsbooks that have had odds in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableSportsbooks")]
    public IReadOnlyList<SportsbookWnbaApi>? AvailableSportsbooks { get; init; }

    /// <summary>
    /// Shows if any bets are currently available for betting in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnyBetsAvailable")]
    public bool? AnyBetsAvailable { get; init; }

    /// <summary>
    /// The list of betting outcomes from each sportsbook in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomes")]
    public IReadOnlyList<BettingOutcomeSoccerApi>? BettingOutcomes { get; init; }

    /// <summary>
    /// The single set of consesnus outcomes of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsensusOutcomes")]
    public IReadOnlyList<ConsensusOutcomeSoccerApi>? ConsensusOutcomes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingMarketSoccerApi? other)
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
            && Name.ValueEquals(other.Name)
            && TeamId.ValueEquals(other.TeamId)
            && TeamKey.ValueEquals(other.TeamKey)
            && PlayerId.ValueEquals(other.PlayerId)
            && PlayerName.ValueEquals(other.PlayerName)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && AvailableSportsbooks.ValueEquals(other.AvailableSportsbooks)
            && AnyBetsAvailable.ValueEquals(other.AnyBetsAvailable)
            && BettingOutcomes.ValueEquals(other.BettingOutcomes)
            && ConsensusOutcomes.ValueEquals(other.ConsensusOutcomes)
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
        hash.AddValue(Name);
        hash.AddValue(TeamId);
        hash.AddValue(TeamKey);
        hash.AddValue(PlayerId);
        hash.AddValue(PlayerName);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(AvailableSportsbooks);
        hash.AddValue(AnyBetsAvailable);
        hash.AddValue(BettingOutcomes);
        hash.AddValue(ConsensusOutcomes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
