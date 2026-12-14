using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketCfbApi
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
    /// The generic name of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique ID of the team associated with this betting market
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
    /// The unique ID of the player as assigned by SportsDataIO tied this market (if applicable). Note: this ID remains with the player their entire collegiate career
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
    /// The created date of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The last updated timestamp of this market (US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The sportsbooks that have published odds within this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableSportsbooks")]
    public IReadOnlyList<SportsbookCfbApi>? AvailableSportsbooks { get; init; }

    /// <summary>
    /// A field that returns "True" if there are any available bets to make within the market in question. If there are no bets available to make, the field returns "False"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnyBetsAvailable")]
    public bool? AnyBetsAvailable { get; init; }

    /// <summary>
    /// The list of betting outcomes from each sportsbook in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomes")]
    public IReadOnlyList<BettingOutcomeCfbApi>? BettingOutcomes { get; init; }

    /// <summary>
    /// The single set of consesnus outcomes of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsensusOutcomes")]
    public IReadOnlyList<ConsensusOutcomeCfbApi>? ConsensusOutcomes { get; init; }

    /// <summary>
    /// Indicates if the BettingOutcomes have been moved to the archives
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsArchived")]
    public bool? IsArchived { get; init; }

    /// <summary>
    /// If IsArchived is true, this returns the URL that can be used to retrieve the archived BettingOutcomes. An API Key and Sportsbook Grouping will be required to retrieve this information. If IsArchived is false, this returns an emtpy string
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchiveLocation")]
    public string? ArchiveLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingMarketCfbApi? other)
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
            && IsArchived.ValueEquals(other.IsArchived)
            && ArchiveLocation.ValueEquals(other.ArchiveLocation)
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
        hash.AddValue(IsArchived);
        hash.AddValue(ArchiveLocation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
