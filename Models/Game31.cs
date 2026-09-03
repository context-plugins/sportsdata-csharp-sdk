using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Next scheduled game for the team with a specified opposing team
/// </summary>
public record Game31
{
    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The MLB season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season stage the game belongs to, e.g. Regular season, Post-season. For a description of possible values and how they work, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/15196612633623-Process-Guide-Season-Types-and-Parameters" target="_blank"&gt;here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The status of the game. For a description of possible values, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/14287629964567-Process-Guide-Game-Status" target="_blank"&gt;here.&lt;/a&gt; For how suspended and postponed games are handled specifically, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/4404845580567-Postponed-and-Rescheduled-Games" target="_blank"&gt;here&lt;/a&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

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
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeam")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeam")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// The unique TeamID of the away team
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
    /// The GameID of the game that was rescheduled from this game. This only pertains to postponed games that require rescheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledGameID")]
    public int? RescheduledGameId { get; init; }

    /// <summary>
    /// The unique ID of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// The television station broadcasting the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public string? Channel { get; init; }

    /// <summary>
    /// The inning that the game is currently in, or the inning in which the game ended. Possible values include: NULL, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Inning")]
    public int? Inning { get; init; }

    /// <summary>
    /// The inning half that the game is currently in; or the inning half in which the game ended (possible values: T; B; E: M: NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningHalf")]
    public string? InningHalf { get; init; }

    /// <summary>
    /// Number of runs scored by the away team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamRuns")]
    public int? AwayTeamRuns { get; init; }

    /// <summary>
    /// Number of runs scored by the home team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamRuns")]
    public int? HomeTeamRuns { get; init; }

    /// <summary>
    /// Total hits by the away team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamHits")]
    public int? AwayTeamHits { get; init; }

    /// <summary>
    /// Total hits by the home team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamHits")]
    public int? HomeTeamHits { get; init; }

    /// <summary>
    /// Total errors committed by the away team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamErrors")]
    public int? AwayTeamErrors { get; init; }

    /// <summary>
    /// Total errors committed by the home team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamErrors")]
    public int? HomeTeamErrors { get; init; }

    /// <summary>
    /// The PlayerID of the pitcher who recorded the win in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WinningPitcherID")]
    public int? WinningPitcherId { get; init; }

    /// <summary>
    /// The PlayerID of the losing pitcher in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LosingPitcherID")]
    public int? LosingPitcherId { get; init; }

    /// <summary>
    /// The PlayerID of the pitcher who recorded the save in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SavingPitcherID")]
    public int? SavingPitcherId { get; init; }

    /// <summary>
    /// Total number of people who attended the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

    /// <summary>
    /// The PlayerID of the away team's probable pitcher
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamProbablePitcherID")]
    public int? AwayTeamProbablePitcherId { get; init; }

    /// <summary>
    /// The PlayerID of the home team's probable pitcher
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamProbablePitcherID")]
    public int? HomeTeamProbablePitcherId { get; init; }

    /// <summary>
    /// The number of outs recorded in the current inning of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outs")]
    public int? Outs { get; init; }

    /// <summary>
    /// The number of balls thrown for the current at bat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Balls")]
    public int? Balls { get; init; }

    /// <summary>
    /// The number of strikes thrown for the current at bat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strikes")]
    public int? Strikes { get; init; }

    /// <summary>
    /// The PlayerID of the current pitcher
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPitcherID")]
    public int? CurrentPitcherId { get; init; }

    /// <summary>
    /// The PlayerID of the current hitter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentHitterID")]
    public int? CurrentHitterId { get; init; }

    /// <summary>
    /// The PlayerID of the away team's starting pitcher
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamStartingPitcherID")]
    public int? AwayTeamStartingPitcherId { get; init; }

    /// <summary>
    /// The PlayerID of the home team starting pitcher in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamStartingPitcherID")]
    public int? HomeTeamStartingPitcherId { get; init; }

    /// <summary>
    /// The TeamID of the current pitcher's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPitchingTeamID")]
    public int? CurrentPitchingTeamId { get; init; }

    /// <summary>
    /// The TeamID of the current hitter's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentHittingTeamID")]
    public int? CurrentHittingTeamId { get; init; }

    /// <summary>
    /// The consensus Run Line at game start from the perspective of the HomeTeam (in the Game table, the PointSpread field's negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored. Note that this rule does not hold in betting-related tables, where the run line is contingent on the bet line). Note: In MLB, Point Spread may also be referred to as Run Line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// The oddsmaker total points line at game start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// Moneyline from the perspective of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamMoneyLine")]
    public int? AwayTeamMoneyLine { get; init; }

    /// <summary>
    /// Moneyline from the perspective of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamMoneyLine")]
    public int? HomeTeamMoneyLine { get; init; }

    /// <summary>
    /// The forecasted low temperature on game day at this venue (in Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastTempLow")]
    public int? ForecastTempLow { get; init; }

    /// <summary>
    /// The forecasted high temperature on game day at this venue (in Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastTempHigh")]
    public int? ForecastTempHigh { get; init; }

    /// <summary>
    /// The description of the weather forecast. Posible values include: Broken Clouds, Clear Sky, Few Clouds, Heavy Intensity Rain, Light Rain, Moderate Rain, Mostly Cloudy, Mostly Sunny, Overcast Clouds, Partly Cloudy, Scattered Clouds, Showers, Thunderstorms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastDescription")]
    public string? ForecastDescription { get; init; }

    /// <summary>
    /// The forecasted wind chill on game day at this venue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastWindChill")]
    public int? ForecastWindChill { get; init; }

    /// <summary>
    /// The forecasted wind speed on game day at this venue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastWindSpeed")]
    public int? ForecastWindSpeed { get; init; }

    /// <summary>
    /// The wind direction isn't baseball specific.  It refers to the direction that the wind is coming from.  90 would be wind coming from the east.  180 is wind from the south.  270 is a wind from the west ... and so on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastWindDirection")]
    public int? ForecastWindDirection { get; init; }

    /// <summary>
    /// The GameID of the originally scheduled, postponed game, that this game was rescheduled from. This only pertains to games that are scheduled as "make up" games.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledFromGameID")]
    public int? RescheduledFromGameId { get; init; }

    /// <summary>
    /// Indicates if there is a runner on first base
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunnerOnFirst")]
    public bool? RunnerOnFirst { get; init; }

    /// <summary>
    /// Indicates if there is a runner on second base
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunnerOnSecond")]
    public bool? RunnerOnSecond { get; init; }

    /// <summary>
    /// Indicates if there is a runner on third base
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunnerOnThird")]
    public bool? RunnerOnThird { get; init; }

    /// <summary>
    /// The first and last name of the away team's starting pitcher for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamStartingPitcher")]
    public string? AwayTeamStartingPitcher { get; init; }

    /// <summary>
    /// The first and last name of the home team starting pitcher for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamStartingPitcher")]
    public string? HomeTeamStartingPitcher { get; init; }

    /// <summary>
    /// Indicates the current pitcher's name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPitcher")]
    public string? CurrentPitcher { get; init; }

    /// <summary>
    /// Indicates the current hitter's name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentHitter")]
    public string? CurrentHitter { get; init; }

    /// <summary>
    /// The name of the pitcher who recorded the win in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WinningPitcher")]
    public string? WinningPitcher { get; init; }

    /// <summary>
    /// The first and last name of the losing pitcher in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LosingPitcher")]
    public string? LosingPitcher { get; init; }

    /// <summary>
    /// The name of the pitcher who recorded the save in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SavingPitcher")]
    public string? SavingPitcher { get; init; }

    /// <summary>
    /// The PlayerID of the hitter due up first from the current hitter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DueUpHitterID1")]
    public int? DueUpHitterId1 { get; init; }

    /// <summary>
    /// The PlayerID of the hitter due up second from the current hitter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DueUpHitterID2")]
    public int? DueUpHitterId2 { get; init; }

    /// <summary>
    /// The PlayerID of the hitter due up third from the current hitter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DueUpHitterID3")]
    public int? DueUpHitterId3 { get; init; }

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
    /// A globally unique ID for the home team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamID")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// The moneyline payout odds when betting on the away team with the run line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadAwayTeamMoneyLine")]
    public int? PointSpreadAwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The moneyline payout odds when betting on the home team with the run line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadHomeTeamMoneyLine")]
    public int? PointSpreadHomeTeamMoneyLine { get; init; }

    /// <summary>
    /// The description of the most recent play/event of the game. This is for display purposes and does not include corresponding data points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastPlay")]
    public string? LastPlay { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out. Note: it is recommend for bet resulting to use IsClosed = True rather than simply Final game status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    /// <summary>
    /// The date and time of the late update made to this record (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The inning details associated with the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Innings")]
    public IReadOnlyList<Inning>? Innings { get; init; }

    /// <summary>
    /// The date and time that the game ended in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTime")]
    public string? GameEndDateTime { get; init; }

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
    /// Indicates whether this game is played in a neutral venue. Note: Neutral = True, not neutral = False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeutralVenue")]
    public bool? NeutralVenue { get; init; }

    /// <summary>
    /// The current status of the inning for display purposes (possible values: Top 2, Mid 2, Bot 2, End 2, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningDescription")]
    public string? InningDescription { get; init; }

    /// <summary>
    /// The sportsbook's payout for the over
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverPayout")]
    public int? OverPayout { get; init; }

    /// <summary>
    /// The sportsbook's payout for the under
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnderPayout")]
    public int? UnderPayout { get; init; }

    /// <summary>
    /// Contains relevant series data for postseason series only - HomeTeamWins; AwayTeamWins; GameNumber; and MaxLength
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesInfo")]
    public Series? SeriesInfo { get; init; }

    /// <summary>
    /// The date and time of the game in UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeUTC")]
    public string? DateTimeUtc { get; init; }

    /// <summary>
    /// Indicates whether the home team will use an opener as the starting pitcher. NOTE: An opener is a pitcher (typically a relief pitcher) that is only scheduled to pitch the first 1-3 innings of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamOpener")]
    public bool? HomeTeamOpener { get; init; }

    /// <summary>
    /// Indicates whether the away team will use an opener as the starting pitcher.. NOTE: An opener is a pitcher (typically a relief pitcher) that is only scheduled to pitch the first 1-3 innings of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamOpener")]
    public bool? AwayTeamOpener { get; init; }

    /// <summary>
    /// The date a game that was suspended in play will be resumed for play. Useful for tracking when a Suspended game will return to an InProgress status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionResumeDay")]
    public string? SuspensionResumeDay { get; init; }

    /// <summary>
    /// The date and start-time that the suspended in play game will be resumed for play. Useful for tracking when a Suspended game will return to an InProgress status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionResumeDateTime")]
    public string? SuspensionResumeDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
