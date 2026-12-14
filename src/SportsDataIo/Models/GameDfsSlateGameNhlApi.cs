using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The details of the game that this SlateGame refers to
/// </summary>
public record GameDfsSlateGameNhlApi
{
    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The NHL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 5=AllStar, 6=Exhibition).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Final, F/SO, F/OT,  Postponed, Canceled, NotNecessary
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
    /// The date and time of the game in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (in US Eastern Time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out. NOTE: it is recommend for bet resulting to use IsClosed = True rather than simply Final game status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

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
    /// The total number of people who attended the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

    /// <summary>
    /// Total number of goals scored by the away team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// Total number of goals scored by the home team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// Indicates the current period of the game. Possible values include: 1; 2; 3; OT; SO; NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public string? Period { get; init; }

    /// <summary>
    /// Number of minutes remaining in the current period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// Number of seconds that have passed in the current period.  NOTE: this field name might be misleading as it actually represents the game clock sconds which are the number of minutes that have already passed in the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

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
    /// The oddsmaker puck line at game start from the perspective of the HomeTeam (negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// The sportsbook's total goals scored line (Over/Under) for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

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
    /// The payout odds when betting on the away team with the puck line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpreadAwayTeamMoneyLine")]
    public int? PointSpreadAwayTeamMoneyLine { get; init; }

    /// <summary>
    /// The payout odds when betting on the home team with the puck line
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
    /// The details of the periods (including overtime if applicable) for this game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period>? Periods { get; init; }

    /// <summary>
    /// The date and time that the game ended in US Eastern Time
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
    /// The rotation number of the away team for a game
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
    public SeriesVariantMycgab? SeriesInfo { get; init; }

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

    /// <summary>
    /// The unique ID of the main referee of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Referee1ID")]
    public int? Referee1Id { get; init; }

    /// <summary>
    /// The unique ID of the secondary referee of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Referee2ID")]
    public int? Referee2Id { get; init; }

    /// <summary>
    /// The unique ID of the main linesperson of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Linesperson1ID")]
    public int? Linesperson1Id { get; init; }

    /// <summary>
    /// The unique ID of the secondary linesperson of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Linesperson2ID")]
    public int? Linesperson2Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameDfsSlateGameNhlApi? other)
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
            && Updated.ValueEquals(other.Updated)
            && IsClosed.ValueEquals(other.IsClosed)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeamId.ValueEquals(other.AwayTeamId)
            && HomeTeamId.ValueEquals(other.HomeTeamId)
            && StadiumId.ValueEquals(other.StadiumId)
            && Channel.ValueEquals(other.Channel)
            && Attendance.ValueEquals(other.Attendance)
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && Period.ValueEquals(other.Period)
            && TimeRemainingMinutes.ValueEquals(other.TimeRemainingMinutes)
            && TimeRemainingSeconds.ValueEquals(other.TimeRemainingSeconds)
            && AwayTeamMoneyLine.ValueEquals(other.AwayTeamMoneyLine)
            && HomeTeamMoneyLine.ValueEquals(other.HomeTeamMoneyLine)
            && PointSpread.ValueEquals(other.PointSpread)
            && OverUnder.ValueEquals(other.OverUnder)
            && GlobalGameId.ValueEquals(other.GlobalGameId)
            && GlobalAwayTeamId.ValueEquals(other.GlobalAwayTeamId)
            && GlobalHomeTeamId.ValueEquals(other.GlobalHomeTeamId)
            && PointSpreadAwayTeamMoneyLine.ValueEquals(other.PointSpreadAwayTeamMoneyLine)
            && PointSpreadHomeTeamMoneyLine.ValueEquals(other.PointSpreadHomeTeamMoneyLine)
            && LastPlay.ValueEquals(other.LastPlay)
            && Periods.ValueEquals(other.Periods)
            && GameEndDateTime.ValueEquals(other.GameEndDateTime)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && NeutralVenue.ValueEquals(other.NeutralVenue)
            && OverPayout.ValueEquals(other.OverPayout)
            && UnderPayout.ValueEquals(other.UnderPayout)
            && DateTimeUtc.ValueEquals(other.DateTimeUtc)
            && SeriesInfo.ValueEquals(other.SeriesInfo)
            && RescheduledFromGameId.ValueEquals(other.RescheduledFromGameId)
            && RescheduledGameId.ValueEquals(other.RescheduledGameId)
            && Referee1Id.ValueEquals(other.Referee1Id)
            && Referee2Id.ValueEquals(other.Referee2Id)
            && Linesperson1Id.ValueEquals(other.Linesperson1Id)
            && Linesperson2Id.ValueEquals(other.Linesperson2Id)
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
        hash.AddValue(Updated);
        hash.AddValue(IsClosed);
        hash.AddValue(AwayTeam);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeamId);
        hash.AddValue(HomeTeamId);
        hash.AddValue(StadiumId);
        hash.AddValue(Channel);
        hash.AddValue(Attendance);
        hash.AddValue(AwayTeamScore);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(Period);
        hash.AddValue(TimeRemainingMinutes);
        hash.AddValue(TimeRemainingSeconds);
        hash.AddValue(AwayTeamMoneyLine);
        hash.AddValue(HomeTeamMoneyLine);
        hash.AddValue(PointSpread);
        hash.AddValue(OverUnder);
        hash.AddValue(GlobalGameId);
        hash.AddValue(GlobalAwayTeamId);
        hash.AddValue(GlobalHomeTeamId);
        hash.AddValue(PointSpreadAwayTeamMoneyLine);
        hash.AddValue(PointSpreadHomeTeamMoneyLine);
        hash.AddValue(LastPlay);
        hash.AddValue(Periods);
        hash.AddValue(GameEndDateTime);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(NeutralVenue);
        hash.AddValue(OverPayout);
        hash.AddValue(UnderPayout);
        hash.AddValue(DateTimeUtc);
        hash.AddValue(SeriesInfo);
        hash.AddValue(RescheduledFromGameId);
        hash.AddValue(RescheduledGameId);
        hash.AddValue(Referee1Id);
        hash.AddValue(Referee2Id);
        hash.AddValue(Linesperson1Id);
        hash.AddValue(Linesperson2Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
