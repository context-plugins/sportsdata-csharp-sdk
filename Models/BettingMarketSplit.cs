using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingMarketSplit
{
    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// The unique ID of the betting event associated with this split
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventID")]
    public int? BettingEventId { get; init; }

    /// <summary>
    /// The unique ID associated with the market type of the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketTypeID")]
    public int? BettingMarketTypeId { get; init; }

    /// <summary>
    /// The name of the market type within a market (e.g. Player Prop, Team Prop, Game Prop, etc.)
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
    /// The BettingPeriodTypeID of this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodTypeID")]
    public int? BettingPeriodTypeId { get; init; }

    /// <summary>
    /// The BettingPeriodType of this market (e.g. Full Game; 1st Period; Overtime; Regular Season)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingPeriodType")]
    public string? BettingPeriodType { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO tied this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key]  of the team tied to this market (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamKey")]
    public string? TeamKey { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO tied to this betting market split. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The full name of the player associated with this market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerName")]
    public string? PlayerName { get; init; }

    /// <summary>
    /// A list of betting splits for the BettingMarket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingSplits")]
    public IReadOnlyList<BettingSplit>? BettingSplits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
