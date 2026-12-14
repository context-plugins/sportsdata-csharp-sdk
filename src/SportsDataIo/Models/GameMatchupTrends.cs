using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Next scheduled game for the team with a specified opposing team
/// </summary>
public record GameMatchupTrends
{
    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The NBA season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar; 6=Exhibition)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Final, F/OT, Suspended, Postponed, Delayed, Canceled, Forfeit, NotNecessary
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
    /// The date and time of the game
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
    /// The total number of people in attendance at the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

    /// <summary>
    /// Total number of points the away team scored in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// Total number of points the home team scored in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// The timestamp of when this game was last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The current quarter in the game. Possible values include: 1, 2, 3, 4, Half, OT, NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarter")]
    public string? Quarter { get; init; }

    /// <summary>
    /// The number of minutes remaining in the quarter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// The number of seconds remaining in the quarter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

    /// <summary>
    /// The oddsmaker Point Spread at game start from the perspective of the HomeTeam (negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// The sportsbook's total points scored over under for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// Money line from the perspective of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamMoneyLine")]
    public int? AwayTeamMoneyLine { get; init; }

    /// <summary>
    /// Money line from the perspective of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamMoneyLine")]
    public int? HomeTeamMoneyLine { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. This value is guaranteed to be unique across all sports/leagues.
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
    /// The money line payout odds when betting on the away team with the point spread.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadAwayTeamMoneyLine")]
    public int? PointSpreadAwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The money line payout odds when betting on the away team with the point spread.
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
    /// The details of the quarters (including overtime periods) for this game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarters")]
    public IReadOnlyList<QuarterNbaApi>? Quarters { get; init; }

    /// <summary>
    /// The date and time that the game ended (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTime")]
    public string? GameEndDateTime { get; init; }

    /// <summary>
    /// The rotation number of the home team for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// The rotation number of the away team for this game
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
    /// The sportsbook's payout for the over on the total points line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverPayout")]
    public int? OverPayout { get; init; }

    /// <summary>
    /// The sportsbook's payout for the under on the total points line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnderPayout")]
    public int? UnderPayout { get; init; }

    /// <summary>
    /// Unique ID of officiating Crew Chief
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrewChiefID")]
    public int? CrewChiefId { get; init; }

    /// <summary>
    /// Unique ID of officiating Umpire referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UmpireID")]
    public int? UmpireId { get; init; }

    /// <summary>
    /// Unique ID of officiating referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefereeID")]
    public int? RefereeId { get; init; }

    /// <summary>
    /// Unique ID of officiating Alternate referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternateID")]
    public int? AlternateId { get; init; }

    /// <summary>
    /// The date and time of the game in UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeUTC")]
    public string? DateTimeUtc { get; init; }

    /// <summary>
    /// Contains relevant series data for playoff series only - HomeTeamWins, AwayTeamWins, GameNumber, and MaxLength
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesInfo")]
    public SeriesVariantKrsnqy? SeriesInfo { get; init; }

    /// <summary>
    /// A flag to indicate this game is part of the inseason NBA tournament (can be considered a part of regular season still) - a null would also indicate false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InseasonTournament")]
    public bool? InseasonTournament { get; init; }

    /// <summary>
    /// The GameID of the originally scheduled, postponed game, that this game was rescheduled from. This only pertains to games that are scheduled as "make up" games.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledFromGameID")]
    public int? RescheduledFromGameId { get; init; }

    /// <summary>
    /// The GameID of the game that was rescheduled from this game. This only pertains to postponed games that require rescheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledGameID")]
    public int? RescheduledGameId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameMatchupTrends? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameId.ValueEquals(other.GameId)
            && Season.ValueEquals(other.Season)
            && SeasonType.ValueEquals(other.SeasonType)
            && Status.ValueEquals(other.Status)
            && Day.ValueEquals(other.Day)
            && DateTime.ValueEquals(other.DateTime)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeamId.ValueEquals(other.AwayTeamId)
            && HomeTeamId.ValueEquals(other.HomeTeamId)
            && StadiumId.ValueEquals(other.StadiumId)
            && Channel.ValueEquals(other.Channel)
            && Attendance.ValueEquals(other.Attendance)
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && Updated.ValueEquals(other.Updated)
            && Quarter.ValueEquals(other.Quarter)
            && TimeRemainingMinutes.ValueEquals(other.TimeRemainingMinutes)
            && TimeRemainingSeconds.ValueEquals(other.TimeRemainingSeconds)
            && PointSpread.ValueEquals(other.PointSpread)
            && OverUnder.ValueEquals(other.OverUnder)
            && AwayTeamMoneyLine.ValueEquals(other.AwayTeamMoneyLine)
            && HomeTeamMoneyLine.ValueEquals(other.HomeTeamMoneyLine)
            && GlobalGameId.ValueEquals(other.GlobalGameId)
            && GlobalAwayTeamId.ValueEquals(other.GlobalAwayTeamId)
            && GlobalHomeTeamId.ValueEquals(other.GlobalHomeTeamId)
            && PointSpreadAwayTeamMoneyLine.ValueEquals(other.PointSpreadAwayTeamMoneyLine)
            && PointSpreadHomeTeamMoneyLine.ValueEquals(other.PointSpreadHomeTeamMoneyLine)
            && LastPlay.ValueEquals(other.LastPlay)
            && IsClosed.ValueEquals(other.IsClosed)
            && Quarters.ValueEquals(other.Quarters)
            && GameEndDateTime.ValueEquals(other.GameEndDateTime)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && NeutralVenue.ValueEquals(other.NeutralVenue)
            && OverPayout.ValueEquals(other.OverPayout)
            && UnderPayout.ValueEquals(other.UnderPayout)
            && CrewChiefId.ValueEquals(other.CrewChiefId)
            && UmpireId.ValueEquals(other.UmpireId)
            && RefereeId.ValueEquals(other.RefereeId)
            && AlternateId.ValueEquals(other.AlternateId)
            && DateTimeUtc.ValueEquals(other.DateTimeUtc)
            && SeriesInfo.ValueEquals(other.SeriesInfo)
            && InseasonTournament.ValueEquals(other.InseasonTournament)
            && RescheduledFromGameId.ValueEquals(other.RescheduledFromGameId)
            && RescheduledGameId.ValueEquals(other.RescheduledGameId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameId);
        hash.AddValue(Season);
        hash.AddValue(SeasonType);
        hash.AddValue(Status);
        hash.AddValue(Day);
        hash.AddValue(DateTime);
        hash.AddValue(AwayTeam);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeamId);
        hash.AddValue(HomeTeamId);
        hash.AddValue(StadiumId);
        hash.AddValue(Channel);
        hash.AddValue(Attendance);
        hash.AddValue(AwayTeamScore);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(Updated);
        hash.AddValue(Quarter);
        hash.AddValue(TimeRemainingMinutes);
        hash.AddValue(TimeRemainingSeconds);
        hash.AddValue(PointSpread);
        hash.AddValue(OverUnder);
        hash.AddValue(AwayTeamMoneyLine);
        hash.AddValue(HomeTeamMoneyLine);
        hash.AddValue(GlobalGameId);
        hash.AddValue(GlobalAwayTeamId);
        hash.AddValue(GlobalHomeTeamId);
        hash.AddValue(PointSpreadAwayTeamMoneyLine);
        hash.AddValue(PointSpreadHomeTeamMoneyLine);
        hash.AddValue(LastPlay);
        hash.AddValue(IsClosed);
        hash.AddValue(Quarters);
        hash.AddValue(GameEndDateTime);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(NeutralVenue);
        hash.AddValue(OverPayout);
        hash.AddValue(UnderPayout);
        hash.AddValue(CrewChiefId);
        hash.AddValue(UmpireId);
        hash.AddValue(RefereeId);
        hash.AddValue(AlternateId);
        hash.AddValue(DateTimeUtc);
        hash.AddValue(SeriesInfo);
        hash.AddValue(InseasonTournament);
        hash.AddValue(RescheduledFromGameId);
        hash.AddValue(RescheduledGameId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
