using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Next scheduled game for the team with a specified opposing team
/// </summary>
public record GameMatchupTrendsCbbApi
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
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Final, F/OT, Suspended, Postponed, Delayed, Canceled, Forfeit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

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
    /// The consensus Point Spread at game start from the perspective of the HomeTeam (in the Game table, the PointSpread field's negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored. Note that this rule does not hold in betting-related tables, where the spread is contingent on the bet line.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// The total points line (over/under) as given by the sportsbook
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
    /// The unique ID of the tournament. Note: this field is specific to the NCAA tournament &amp; does not include other tournaments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The specific bracket of the tournament (e.g. East; West; Midwest; South). Note: this is specific to the NCAA tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bracket")]
    public string? Bracket { get; init; }

    /// <summary>
    /// The current round of the NCAA tournament. Rounds: 1 = Round of 64, 2 = Round of 32, 3 = Sweet Sixteen, 4 = Elite Eight, 5 = Final Four, 6 = Championship Note: First Four games Round = NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Round")]
    public int? Round { get; init; }

    /// <summary>
    /// The seed of the away team (1-16). Note: this is specific to the NCAA tournament &amp; does not include other tournaments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamSeed")]
    public int? AwayTeamSeed { get; init; }

    /// <summary>
    /// The seed of the home team (1-16). Note: this is specific to the NCAA tournament &amp; does not include other tournaments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamSeed")]
    public int? HomeTeamSeed { get; init; }

    /// <summary>
    /// The Id of one of the NCAA tournament games which feeds this game.  This gameid will be inaccurate/invalid in free trial as it is scrambled.  Null for some Round 1 and all play-in games.  Used for rendering.  Does not change after tournament records have been created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamPreviousGameID")]
    public int? AwayTeamPreviousGameId { get; init; }

    /// <summary>
    /// The Id of one of the NCAA tournament games which feeds this game.  This gameid will be inaccurate/invalid in free trial as it is scrambled.  Null for some Round 1 and all play-in games.  Used for rendering.  Does not change after tournament records have been created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamPreviousGameID")]
    public int? HomeTeamPreviousGameId { get; init; }

    /// <summary>
    /// The unique global ID of the away team's previous game (This gameid will be inaccurate/invalid in free trial as it is scrambled)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamPreviousGlobalGameID")]
    public int? AwayTeamPreviousGlobalGameId { get; init; }

    /// <summary>
    /// The unique global ID of the away team's previous game (This gameid will be inaccurate/invalid in free trial as it is scrambled)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamPreviousGlobalGameID")]
    public int? HomeTeamPreviousGlobalGameId { get; init; }

    /// <summary>
    /// The display order of this game. This is used for rendering NCAA Tournament bracket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentDisplayOrder")]
    public int? TournamentDisplayOrder { get; init; }

    /// <summary>
    /// The display order of the home team for this game. This is used for rendering the NCAA Tournament bracket, and it indicates whether the home team should be displayed at the top or bottom of the game card. Possible values: Top, Bottom
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentDisplayOrderForHomeTeam")]
    public string? TournamentDisplayOrderForHomeTeam { get; init; }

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
    /// The date and time that the game ended (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTime")]
    public string? GameEndDateTime { get; init; }

    /// <summary>
    /// The stadium details of where this game was played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stadium")]
    public StadiumGameCbbApi? Stadium { get; init; }

    /// <summary>
    /// Rotation number of home team for this game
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
    /// Previous game id of the team in the top slot of an NCAA tournament game.  Used for rendering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopTeamPreviousGameId")]
    public int? TopTeamPreviousGameId { get; init; }

    /// <summary>
    /// Previous game id of the team in the bottom slot of an NCAA tournament game.  Used for rendering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BottomTeamPreviousGameId")]
    public int? BottomTeamPreviousGameId { get; init; }

    /// <summary>
    /// The television station broadcasting the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public string? Channel { get; init; }

    /// <summary>
    /// Indicates whether this game is played in a neutral venue. Note: Neutral = True, Not Neutral = False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeutralVenue")]
    public bool? NeutralVenue { get; init; }

    /// <summary>
    /// The sportsbook's point spread payout for the away team. Note: this line is a consensus
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayPointSpreadPayout")]
    public int? AwayPointSpreadPayout { get; init; }

    /// <summary>
    /// The sportsbook's point spread payout for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePointSpreadPayout")]
    public int? HomePointSpreadPayout { get; init; }

    /// <summary>
    /// The odds at which the sportsbook will pay out winning over bets at
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverPayout")]
    public int? OverPayout { get; init; }

    /// <summary>
    /// The payout when betting the Under of the Over/Under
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
    /// The attendance of the game when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attendance")]
    public int? Attendance { get; init; }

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

    public virtual bool Equals(GameMatchupTrendsCbbApi? other)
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
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && Updated.ValueEquals(other.Updated)
            && Period.ValueEquals(other.Period)
            && TimeRemainingMinutes.ValueEquals(other.TimeRemainingMinutes)
            && TimeRemainingSeconds.ValueEquals(other.TimeRemainingSeconds)
            && PointSpread.ValueEquals(other.PointSpread)
            && OverUnder.ValueEquals(other.OverUnder)
            && AwayTeamMoneyLine.ValueEquals(other.AwayTeamMoneyLine)
            && HomeTeamMoneyLine.ValueEquals(other.HomeTeamMoneyLine)
            && GlobalGameId.ValueEquals(other.GlobalGameId)
            && GlobalAwayTeamId.ValueEquals(other.GlobalAwayTeamId)
            && GlobalHomeTeamId.ValueEquals(other.GlobalHomeTeamId)
            && TournamentId.ValueEquals(other.TournamentId)
            && Bracket.ValueEquals(other.Bracket)
            && Round.ValueEquals(other.Round)
            && AwayTeamSeed.ValueEquals(other.AwayTeamSeed)
            && HomeTeamSeed.ValueEquals(other.HomeTeamSeed)
            && AwayTeamPreviousGameId.ValueEquals(other.AwayTeamPreviousGameId)
            && HomeTeamPreviousGameId.ValueEquals(other.HomeTeamPreviousGameId)
            && AwayTeamPreviousGlobalGameId.ValueEquals(other.AwayTeamPreviousGlobalGameId)
            && HomeTeamPreviousGlobalGameId.ValueEquals(other.HomeTeamPreviousGlobalGameId)
            && TournamentDisplayOrder.ValueEquals(other.TournamentDisplayOrder)
            && TournamentDisplayOrderForHomeTeam.ValueEquals(other.TournamentDisplayOrderForHomeTeam)
            && Periods.ValueEquals(other.Periods)
            && IsClosed.ValueEquals(other.IsClosed)
            && GameEndDateTime.ValueEquals(other.GameEndDateTime)
            && Stadium.ValueEquals(other.Stadium)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && TopTeamPreviousGameId.ValueEquals(other.TopTeamPreviousGameId)
            && BottomTeamPreviousGameId.ValueEquals(other.BottomTeamPreviousGameId)
            && Channel.ValueEquals(other.Channel)
            && NeutralVenue.ValueEquals(other.NeutralVenue)
            && AwayPointSpreadPayout.ValueEquals(other.AwayPointSpreadPayout)
            && HomePointSpreadPayout.ValueEquals(other.HomePointSpreadPayout)
            && OverPayout.ValueEquals(other.OverPayout)
            && UnderPayout.ValueEquals(other.UnderPayout)
            && DateTimeUtc.ValueEquals(other.DateTimeUtc)
            && Attendance.ValueEquals(other.Attendance)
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
        hash.AddValue(AwayTeamScore);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(Updated);
        hash.AddValue(Period);
        hash.AddValue(TimeRemainingMinutes);
        hash.AddValue(TimeRemainingSeconds);
        hash.AddValue(PointSpread);
        hash.AddValue(OverUnder);
        hash.AddValue(AwayTeamMoneyLine);
        hash.AddValue(HomeTeamMoneyLine);
        hash.AddValue(GlobalGameId);
        hash.AddValue(GlobalAwayTeamId);
        hash.AddValue(GlobalHomeTeamId);
        hash.AddValue(TournamentId);
        hash.AddValue(Bracket);
        hash.AddValue(Round);
        hash.AddValue(AwayTeamSeed);
        hash.AddValue(HomeTeamSeed);
        hash.AddValue(AwayTeamPreviousGameId);
        hash.AddValue(HomeTeamPreviousGameId);
        hash.AddValue(AwayTeamPreviousGlobalGameId);
        hash.AddValue(HomeTeamPreviousGlobalGameId);
        hash.AddValue(TournamentDisplayOrder);
        hash.AddValue(TournamentDisplayOrderForHomeTeam);
        hash.AddValue(Periods);
        hash.AddValue(IsClosed);
        hash.AddValue(GameEndDateTime);
        hash.AddValue(Stadium);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(TopTeamPreviousGameId);
        hash.AddValue(BottomTeamPreviousGameId);
        hash.AddValue(Channel);
        hash.AddValue(NeutralVenue);
        hash.AddValue(AwayPointSpreadPayout);
        hash.AddValue(HomePointSpreadPayout);
        hash.AddValue(OverPayout);
        hash.AddValue(UnderPayout);
        hash.AddValue(DateTimeUtc);
        hash.AddValue(Attendance);
        hash.AddValue(RescheduledFromGameId);
        hash.AddValue(RescheduledGameId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
