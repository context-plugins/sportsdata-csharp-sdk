using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameInfoResult4
{
    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The college football season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The week of the game related to this result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The date of the game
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
    /// The status of the game. Possible values include: Scheduled; InProgress; Final; F/OT; Suspended; Postponed; Delayed; Canceled; Forfeit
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
    /// The name of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamName")]
    public string? AwayTeamName { get; init; }

    /// <summary>
    /// The name of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamName")]
    public string? HomeTeamName { get; init; }

    /// <summary>
    /// A globally unique ID for this game. Note: This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. Note: This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamID")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team. Note: This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamID")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// List of Pregame Odds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PregameOdds")]
    public IReadOnlyList<GameOddResult4>? PregameOdds { get; init; }

    /// <summary>
    /// Score of the home team (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// Score of the away team (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// The total points scored by both teams in the game tied to this event (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// Rotation number of home team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// Rotation number of away team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayRotationNumber")]
    public int? AwayRotationNumber { get; init; }

    /// <summary>
    /// List of Alternate Market Pregame Odds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternateMarketPregameOdds")]
    public IReadOnlyList<GameOddResult4>? AlternateMarketPregameOdds { get; init; }

    /// <summary>
    /// The current quarter in the game (Possible Values: 1; 2; 3; 4; Half; OT; F; F/OT; NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public string? Period { get; init; }

    /// <summary>
    /// Total number of minutes remaining in the quarter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// Total number of seconds remaining in the quarter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

    /// <summary>
    /// The details of the periods (quarters &amp; overtime) for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period1>? Periods { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    /// <summary>
    /// List of Live Odds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiveOdds")]
    public IReadOnlyList<GameOddResult4>? LiveOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
