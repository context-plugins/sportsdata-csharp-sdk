using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEvent
{
    /// <summary>
    /// The unique ID assocated with the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventID")]
    public int? BettingEventId { get; init; }

    /// <summary>
    /// The name of the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The NFL season of the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The ID associated with the type of betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypeID")]
    public int? BettingEventTypeId { get; init; }

    /// <summary>
    /// Indicates the type of betting event - Game or Future
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventType")]
    public string? BettingEventType { get; init; }

    /// <summary>
    /// The furthest forward time any book has a market set to close for this betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The date and time when this betting event was created in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The date and time of the last update made to this betting event (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// ScoreID has been superseded by GameID and should not be used in any new integrations. Existing integrations can be updated to use GameID instead, so that they are consistent with all other sports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// A globally unique ID for the game tied to this betting event. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalScoreID")]
    public int? GlobalScoreId { get; init; }

    /// <summary>
    /// The status of the game tied to this betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameStatus")]
    public string? GameStatus { get; init; }

    /// <summary>
    /// The quarter of the game tied to this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarter")]
    public string? Quarter { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeam")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the Home Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeam")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// The unique TeamID of the away team tied to this BettingEvent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamID")]
    public int? AwayTeamId { get; init; }

    /// <summary>
    /// The unique TeamID of the home team tied to this BettingEvent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamID")]
    public int? HomeTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team tied to this BettingEvent This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamID")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team tied to this BettingEvent. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamID")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// Score of the away team tied to this betting event (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// Score of the home team tied to this betting event (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// The total points scored by both teams in the game tied to this event (updated after game ends to allow for resulting bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// Rotation number of away team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayRotationNumber")]
    public int? AwayRotationNumber { get; init; }

    /// <summary>
    /// Rotation number of home team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// The list of betting markets for this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarkets")]
    public IReadOnlyList<BettingMarket>? BettingMarkets { get; init; }

    /// <summary>
    /// The date and time the game starts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameStartTime")]
    public string? GameStartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BettingEventId.ValueEquals(other.BettingEventId)
            && Name.ValueEquals(other.Name)
            && Season.ValueEquals(other.Season)
            && BettingEventTypeId.ValueEquals(other.BettingEventTypeId)
            && BettingEventType.ValueEquals(other.BettingEventType)
            && StartDate.ValueEquals(other.StartDate)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && ScoreId.ValueEquals(other.ScoreId)
            && GlobalScoreId.ValueEquals(other.GlobalScoreId)
            && GameStatus.ValueEquals(other.GameStatus)
            && Quarter.ValueEquals(other.Quarter)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeamId.ValueEquals(other.AwayTeamId)
            && HomeTeamId.ValueEquals(other.HomeTeamId)
            && GlobalAwayTeamId.ValueEquals(other.GlobalAwayTeamId)
            && GlobalHomeTeamId.ValueEquals(other.GlobalHomeTeamId)
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && TotalScore.ValueEquals(other.TotalScore)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && BettingMarkets.ValueEquals(other.BettingMarkets)
            && GameStartTime.ValueEquals(other.GameStartTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BettingEventId);
        hash.AddValue(Name);
        hash.AddValue(Season);
        hash.AddValue(BettingEventTypeId);
        hash.AddValue(BettingEventType);
        hash.AddValue(StartDate);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(ScoreId);
        hash.AddValue(GlobalScoreId);
        hash.AddValue(GameStatus);
        hash.AddValue(Quarter);
        hash.AddValue(AwayTeam);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeamId);
        hash.AddValue(HomeTeamId);
        hash.AddValue(GlobalAwayTeamId);
        hash.AddValue(GlobalHomeTeamId);
        hash.AddValue(AwayTeamScore);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(TotalScore);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(BettingMarkets);
        hash.AddValue(GameStartTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
