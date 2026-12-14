using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketGolfApi
{
    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// The unique ID associated with the betting market within the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventID")]
    public int? BettingEventId { get; init; }

    /// <summary>
    /// The ID that distinguishes the different types of Market Types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypeID")]
    public int? BettingMarketTypeId { get; init; }

    /// <summary>
    /// The name of the market type within a market (e.g. Golfer Prop, Tournament Prop, etc.)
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
    /// The name of the bet type within a market (e.g. Tournament Winner, Best Score, etc.)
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
    /// The name of the period type of this market (e.g. Round 1, Tournament, etc.)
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
    /// The unique ID of the golfer tied to this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The name of the golfer tied to this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerName")]
    public string? PlayerName { get; init; }

    /// <summary>
    /// The timestamp of when this betting market was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The last updated date of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The sportsbooks that have had odds in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableSportsbooks")]
    public IReadOnlyList<SportsbookGolfApi>? AvailableSportsbooks { get; init; }

    /// <summary>
    /// Shows if any bets are currently available for betting in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnyBetsAvailable")]
    public bool? AnyBetsAvailable { get; init; }

    /// <summary>
    /// A list of the possible betting outcomes from each sportsbook in this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomes")]
    public IReadOnlyList<BettingOutcomeGolfApi>? BettingOutcomes { get; init; }

    /// <summary>
    /// The single set of consensus outcomes of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsensusOutcomes")]
    public IReadOnlyList<ConsensusOutcomeGolfApi>? ConsensusOutcomes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingMarketGolfApi? other)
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
