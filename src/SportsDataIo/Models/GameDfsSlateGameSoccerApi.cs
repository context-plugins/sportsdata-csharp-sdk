using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The details of the Game that this SlateGame refers to
/// </summary>
public record GameDfsSlateGameSoccerApi
{
    /// <summary>
    /// The unique ID of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameId")]
    public int? GameId { get; init; }

    /// <summary>
    /// The unique ID of the round that this game is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundId")]
    public int? RoundId { get; init; }

    /// <summary>
    /// The soccer regular season for which these totals apply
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
    /// The name of the group in which this game occurs. Note: This is used in tournaments &amp; cups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Group")]
    public string? Group { get; init; }

    /// <summary>
    /// The unique ID of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamId")]
    public int? AwayTeamId { get; init; }

    /// <summary>
    /// The unique ID of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamId")]
    public int? HomeTeamId { get; init; }

    /// <summary>
    /// The unique ID of the venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VenueId")]
    public int? VenueId { get; init; }

    /// <summary>
    /// The day of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game (in UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Break, Final, Awarded, Postponed, Canceled, Suspended, Start Delay, Rain Delay, No Result, &amp; NotNecessary. If a game is called off before it starts, the Status is set to Postponed, until a new date/time is scheduled, at which point, the DateTime is updated, and the Status is set back to Scheduled. If a game has already started, and temporarily interrupted, it's Status is set to Suspended, until it either resumes, or gets postponed and replayed at a later date. If the game is at halftime, then the Status will be Break. Awarded is used in cases where a game is decided on the so called "green table." That means that a game was decided by the Federation/League to one team for a reason. This can include situations like riots, where the opponent team gets 3:0 win awarded as punishment. Awarded is also used when a club withdraws during the season from the competition then all the remaining matches getting awarded 3:0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The week during the season/round in which this game occurs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The final period of the game. Possible values: Regular = Game ended in 90 minutes of regular time; ExtraTime = Game ended in extra time / overtime; PenaltyShootout = Game finished in penalty shootout time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public string? Period { get; init; }

    /// <summary>
    /// The clock for the game if it is in progress.  Note: if the game hasn't started or the game is over; then this will be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Clock")]
    public int? Clock { get; init; }

    /// <summary>
    /// The winner of the game. Possible values: AwayTeam; HomeTeam; Draw
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Winner")]
    public string? Winner { get; init; }

    /// <summary>
    /// Shows which team has home field advantage. Possible values: Home; Away; Neutral
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VenueType")]
    public string? VenueType { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamKey")]
    public string? AwayTeamKey { get; init; }

    /// <summary>
    /// The name of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamName")]
    public string? AwayTeamName { get; init; }

    /// <summary>
    /// The country code of the away team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamCountryCode")]
    public string? AwayTeamCountryCode { get; init; }

    /// <summary>
    /// The final score of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// The first period score of the away team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScorePeriod1")]
    public int? AwayTeamScorePeriod1 { get; init; }

    /// <summary>
    /// The second period score of the away team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScorePeriod2")]
    public int? AwayTeamScorePeriod2 { get; init; }

    /// <summary>
    /// The extra time (overtime) score of the away team (if applicable).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScoreExtraTime")]
    public int? AwayTeamScoreExtraTime { get; init; }

    /// <summary>
    /// The penalty shootout score of the away team (if applicable).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScorePenalty")]
    public int? AwayTeamScorePenalty { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamKey")]
    public string? HomeTeamKey { get; init; }

    /// <summary>
    /// The name of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamName")]
    public string? HomeTeamName { get; init; }

    /// <summary>
    /// The country code of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamCountryCode")]
    public string? HomeTeamCountryCode { get; init; }

    /// <summary>
    /// The final score of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// The first period score of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScorePeriod1")]
    public int? HomeTeamScorePeriod1 { get; init; }

    /// <summary>
    /// The second period score of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScorePeriod2")]
    public int? HomeTeamScorePeriod2 { get; init; }

    /// <summary>
    /// The extra time (overtime) score of the home team (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScoreExtraTime")]
    public int? HomeTeamScoreExtraTime { get; init; }

    /// <summary>
    /// The penalty shootout score of the home team (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScorePenalty")]
    public int? HomeTeamScorePenalty { get; init; }

    /// <summary>
    /// Payout on a bet that the away home wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamMoneyLine")]
    public int? HomeTeamMoneyLine { get; init; }

    /// <summary>
    /// Payout on a bet that the away team wins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamMoneyLine")]
    public int? AwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's money line for a draw
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrawMoneyLine")]
    public int? DrawMoneyLine { get; init; }

    /// <summary>
    /// Point spread for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// Payout if the home team covers the spread
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamPointSpreadPayout")]
    public int? HomeTeamPointSpreadPayout { get; init; }

    /// <summary>
    /// Payout if the away team covers the spread
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamPointSpreadPayout")]
    public int? AwayTeamPointSpreadPayout { get; init; }

    /// <summary>
    /// The sportsbook's total goals line (over/under) for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The sportsbook's payout for the over bet on the total goals line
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
    /// The attendance for the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The timestamp of when this record was updated (in UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedUtc")]
    public string? UpdatedUtc { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameId")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamId")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamId")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// The added stoppage time minute the game is currently in.  Note: will be null when game is not in stoppage time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockExtra")]
    public int? ClockExtra { get; init; }

    /// <summary>
    /// A convenient string display of the current clock with format Clock+ClockExtra (example: 90+3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockDisplay")]
    public string? ClockDisplay { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score and stats have been verified and closed out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    /// <summary>
    /// The formation for the home team (4-4-2; 4-3-3; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamFormation")]
    public string? HomeTeamFormation { get; init; }

    /// <summary>
    /// The formation for the away team (4-4-2, 4-3-3, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamFormation")]
    public string? AwayTeamFormation { get; init; }

    /// <summary>
    /// Aggregate scoring information for 2-leg/home-and-home games (i.e. Champions League Round of 16). Team A is determined by the first legs home team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayoffAggregateScore")]
    public PlayoffAggregateScoreVariantBugvtd? PlayoffAggregateScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
