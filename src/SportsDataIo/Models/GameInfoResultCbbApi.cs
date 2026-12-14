using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameInfoResultCbbApi
{
    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The season that the game occurs in. Note: season is a single year that the majority of the season occurs in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The day that the game is scheduled to be played in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Final, F/OT, Suspended, Postponed, Delayed, Canceled, Forfeit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The unique ID of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamID")]
    public int? AwayTeamId { get; init; }

    /// <summary>
    /// The unique ID of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamID")]
    public int? HomeTeamId { get; init; }

    /// <summary>
    /// The full name of the away team (school &amp; mascot). Ex: Tulane Green Wave, Memphis Tigers, Arizona State Sun Devils)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamName")]
    public string? AwayTeamName { get; init; }

    /// <summary>
    /// The full name of the home team (school &amp; mascot). Ex: Tulane Green Wave, Memphis Tigers, Arizona State Sun Devils)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamName")]
    public string? HomeTeamName { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamID")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamID")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// List of Pregame GameOdds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PregameOdds")]
    public IReadOnlyList<GameOddResultCbbApi>? PregameOdds { get; init; }

    /// <summary>
    /// Total number of points the home team scored in this game (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// Total number of points the away team scored in the game (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// The total amount of points scored in the game by both teams. Updated after the game ends to allow for resulting bets
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// I	Rotation number of home team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// Rotation number of away team for this game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayRotationNumber")]
    public int? AwayRotationNumber { get; init; }

    /// <summary>
    /// A list of Alternate Market Pregame GameOdds from different sportsbooks with results of the bets
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternateMarketPregameOdds")]
    public IReadOnlyList<GameOddResultCbbApi>? AlternateMarketPregameOdds { get; init; }

    /// <summary>
    /// The current period of the game (Possible Values: 1; 2; Half; OT; NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public string? Period { get; init; }

    /// <summary>
    /// Number of minutes remaining in the half (from 0 to 20). Note: if game is scheduled or final this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// Number of seconds remaining in the half (from 0 to 59). Note: if game is scheduled or final this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

    /// <summary>
    /// The details of the periods (halves &amp; overtime) for this game. Note: the scores are for that half/period only, not total score of game at that point
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<PeriodCbbApi>? Periods { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out. Note: it is recommend for bet resulting to use IsClosed = True rather than simply Final game status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    /// <summary>
    /// Shows a list of live odds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiveOdds")]
    public IReadOnlyList<GameOddResultCbbApi>? LiveOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameInfoResultCbbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameId.ValueEquals(other.GameId)
            && Season.ValueEquals(other.Season)
            && SeasonType.ValueEquals(other.SeasonType)
            && Day.ValueEquals(other.Day)
            && DateTime.ValueEquals(other.DateTime)
            && Status.ValueEquals(other.Status)
            && AwayTeamId.ValueEquals(other.AwayTeamId)
            && HomeTeamId.ValueEquals(other.HomeTeamId)
            && AwayTeamName.ValueEquals(other.AwayTeamName)
            && HomeTeamName.ValueEquals(other.HomeTeamName)
            && GlobalGameId.ValueEquals(other.GlobalGameId)
            && GlobalAwayTeamId.ValueEquals(other.GlobalAwayTeamId)
            && GlobalHomeTeamId.ValueEquals(other.GlobalHomeTeamId)
            && PregameOdds.ValueEquals(other.PregameOdds)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && TotalScore.ValueEquals(other.TotalScore)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && AlternateMarketPregameOdds.ValueEquals(other.AlternateMarketPregameOdds)
            && Period.ValueEquals(other.Period)
            && TimeRemainingMinutes.ValueEquals(other.TimeRemainingMinutes)
            && TimeRemainingSeconds.ValueEquals(other.TimeRemainingSeconds)
            && Periods.ValueEquals(other.Periods)
            && IsClosed.ValueEquals(other.IsClosed)
            && LiveOdds.ValueEquals(other.LiveOdds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameId);
        hash.AddValue(Season);
        hash.AddValue(SeasonType);
        hash.AddValue(Day);
        hash.AddValue(DateTime);
        hash.AddValue(Status);
        hash.AddValue(AwayTeamId);
        hash.AddValue(HomeTeamId);
        hash.AddValue(AwayTeamName);
        hash.AddValue(HomeTeamName);
        hash.AddValue(GlobalGameId);
        hash.AddValue(GlobalAwayTeamId);
        hash.AddValue(GlobalHomeTeamId);
        hash.AddValue(PregameOdds);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(AwayTeamScore);
        hash.AddValue(TotalScore);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(AlternateMarketPregameOdds);
        hash.AddValue(Period);
        hash.AddValue(TimeRemainingMinutes);
        hash.AddValue(TimeRemainingSeconds);
        hash.AddValue(Periods);
        hash.AddValue(IsClosed);
        hash.AddValue(LiveOdds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
