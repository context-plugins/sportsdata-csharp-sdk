using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The score object and other game details of the given game
/// </summary>
public record ScorePlayByPlay
{
    /// <summary>
    /// A 9 digit unique code identifying the game that this record corresponds to. The GameID is composed of Season; SeasonType; Week and HomeTeam. Note: This value will be NULL for bye weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameKey")]
    public string? GameKey { get; init; }

    /// <summary>
    /// The type of season that this game corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=All-Star).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The NFL week of the game (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to 4). Note: seasons after 2021 will have only 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public string? Date { get; init; }

    /// <summary>
    /// The abbreviation [Key} of the away team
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
    /// The final score of the Away Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScore")]
    public int? AwayScore { get; init; }

    /// <summary>
    /// The final score of the Home Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScore")]
    public int? HomeScore { get; init; }

    /// <summary>
    /// The television station broadcasting the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public string? Channel { get; init; }

    /// <summary>
    /// The oddsmaker point spread at game start from the perspective of the team (negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// The total points line (over/under) at game start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The current quarter of the game (1, 2, 3, 4, HALF, OT, F, F/OT or NULL if game has not yet started)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarter")]
    public string? Quarter { get; init; }

    /// <summary>
    /// The amount of time remaining in the current quarter (e.g. 11:23; 5:34; NULL if game is not in progress or at halftime)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemaining")]
    public string? TimeRemaining { get; init; }

    /// <summary>
    /// The team that currently has possession of the ball (Ex. PHI; NE; NULL if game is not in progress or at halftime)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Possession")]
    public string? Possession { get; init; }

    /// <summary>
    /// The current down in the game (1, 2, 3, 4 or NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Down")]
    public int? Down { get; init; }

    /// <summary>
    /// The yards to go for a first down (this can be any positive number or "Goal")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Distance")]
    public string? Distance { get; init; }

    /// <summary>
    /// the yard line of the ball's current position on the field as of the most recently completed play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardLine")]
    public int? YardLine { get; init; }

    /// <summary>
    /// The team's side of the field that the ball is on when the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardLineTerritory")]
    public string? YardLineTerritory { get; init; }

    /// <summary>
    /// The team abbreviation [Key] that currently has the ball in the opponent's red zone (Ex: "SF"; "BAL" or NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedZone")]
    public string? RedZone { get; init; }

    /// <summary>
    /// Points scored by the away team in Quarter 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScoreQuarter1")]
    public int? AwayScoreQuarter1 { get; init; }

    /// <summary>
    /// Points scored by the away team in Quarter 2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScoreQuarter2")]
    public int? AwayScoreQuarter2 { get; init; }

    /// <summary>
    /// Points scored by the away team in Quarter 3
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScoreQuarter3")]
    public int? AwayScoreQuarter3 { get; init; }

    /// <summary>
    /// Points scored by the away team in Quarter 4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScoreQuarter4")]
    public int? AwayScoreQuarter4 { get; init; }

    /// <summary>
    /// Points scored by the away team in overtime
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScoreOvertime")]
    public int? AwayScoreOvertime { get; init; }

    /// <summary>
    /// Points scored by the home team in Quarter 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScoreQuarter1")]
    public int? HomeScoreQuarter1 { get; init; }

    /// <summary>
    /// Points scored by the home team in Quarter 2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScoreQuarter2")]
    public int? HomeScoreQuarter2 { get; init; }

    /// <summary>
    /// Points scored by the home team in Quarter 3
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScoreQuarter3")]
    public int? HomeScoreQuarter3 { get; init; }

    /// <summary>
    /// Points scored by the home team in Quarter 4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScoreQuarter4")]
    public int? HomeScoreQuarter4 { get; init; }

    /// <summary>
    /// Points scored by the home team in overtime
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScoreOvertime")]
    public int? HomeScoreOvertime { get; init; }

    /// <summary>
    /// Whether the game has started (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasStarted")]
    public bool? HasStarted { get; init; }

    /// <summary>
    /// Whether the game is currently in progress (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsInProgress")]
    public bool? IsInProgress { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsOver")]
    public bool? IsOver { get; init; }

    /// <summary>
    /// Whether the 1st quarter has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Has1stQuarterStarted")]
    public bool? Has1StQuarterStarted { get; init; }

    /// <summary>
    /// Whether the 2nd quarter has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Has2ndQuarterStarted")]
    public bool? Has2NdQuarterStarted { get; init; }

    /// <summary>
    /// Whether the 3rd quarter has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Has3rdQuarterStarted")]
    public bool? Has3RdQuarterStarted { get; init; }

    /// <summary>
    /// Whether the 4th quarter has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Has4thQuarterStarted")]
    public bool? Has4ThQuarterStarted { get; init; }

    /// <summary>
    /// Whether this game went into overtime
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsOvertime")]
    public bool? IsOvertime { get; init; }

    /// <summary>
    /// The description of the down and distance for display purposes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DownAndDistance")]
    public string? DownAndDistance { get; init; }

    /// <summary>
    /// Description of the current quarter for display purposes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterDescription")]
    public string? QuarterDescription { get; init; }

    /// <summary>
    /// The unique ID of the team's current home stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// The date and time that this game was last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public string? LastUpdated { get; init; }

    /// <summary>
    /// The geographic latitude coordinate of the venue where the game is taking place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLat")]
    public double? GeoLat { get; init; }

    /// <summary>
    /// The geographic longitude coordinate of the venue where the game is taking place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLong")]
    public double? GeoLong { get; init; }

    /// <summary>
    /// The forecasted low temperature on game day at this venue (Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastTempLow")]
    public int? ForecastTempLow { get; init; }

    /// <summary>
    /// The forecasted high temperature on game day at this venue (Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForecastTempHigh")]
    public int? ForecastTempHigh { get; init; }

    /// <summary>
    /// The forecast description on game day at this venue.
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
    /// The sportsbook's moneyline for the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamMoneyLine")]
    public int? AwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamMoneyLine")]
    public int? HomeTeamMoneyLine { get; init; }

    /// <summary>
    /// Indicates whether the game was canceled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Canceled")]
    public bool? Canceled { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out. Note: it is recommend for bet resulting to use IsClosed = True rather than simply Final game status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Closed")]
    public bool? Closed { get; init; }

    /// <summary>
    /// The description of the most recent play/event of the game. Note: This is for display purposes and does not include corresponding data points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastPlay")]
    public string? LastPlay { get; init; }

    /// <summary>
    /// The date of the game (in US Eastern Time)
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
    /// The payout on the away team's spread
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadAwayTeamMoneyLine")]
    public int? PointSpreadAwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The payout on the home team's spread
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadHomeTeamMoneyLine")]
    public int? PointSpreadHomeTeamMoneyLine { get; init; }

    /// <summary>
    /// Unique ID of the Score/Game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// The details of the stadium where this game is played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumDetails")]
    public StadiumVariantUtlbho? StadiumDetails { get; init; }

    /// <summary>
    /// The status of the game. For a description of possible values, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/14287629964567-Process-Guide-Game-Status" target="_blank"&gt;here.&lt;/a&gt; For how suspended and postponed games are handled specifically, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/4404845580567-Postponed-and-Rescheduled-Games" target="_blank"&gt;here&lt;/a&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The date and time of when the game officially ended. Note: This field is populated after the game and score are finalized
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTime")]
    public string? GameEndDateTime { get; init; }

    /// <summary>
    /// Rotation number of home team in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// Rotation number of away team in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayRotationNumber")]
    public int? AwayRotationNumber { get; init; }

    /// <summary>
    /// Indicates whether this game is played in a neutral venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeutralVenue")]
    public bool? NeutralVenue { get; init; }

    /// <summary>
    /// The unique ID of the head referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefereeID")]
    public int? RefereeId { get; init; }

    /// <summary>
    /// The sportsbook's payout for over the total points line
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
    /// The number of timeouts remaining for the Home Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTimeouts")]
    public int? HomeTimeouts { get; init; }

    /// <summary>
    /// The number of timeouts remaining for the Away Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTimeouts")]
    public int? AwayTimeouts { get; init; }

    /// <summary>
    /// The date and time of the game (in UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeUTC")]
    public string? DateTimeUtc { get; init; }

    /// <summary>
    /// The total attendance for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
