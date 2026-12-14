using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameInfoResultSoccerApi
{
    /// <summary>
    /// The unique ID of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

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
    /// List of Pregame GameOdds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PregameOdds")]
    public IReadOnlyList<GameOddResultSoccerApi>? PregameOdds { get; init; }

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
    /// The total combined score of both teams in the game (updated after game ends to allow for resolving bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// The unique ID of the round that this game is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundID")]
    public int? RoundId { get; init; }

    /// <summary>
    /// The week during the season/round in which this game occurs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// List of Alternate Market GameOdds from different sportsbooks (such as 1st-half; 1st-qtr; etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternateMarketPregameOdds")]
    public IReadOnlyList<GameOddResultSoccerApi>? AlternateMarketPregameOdds { get; init; }

    /// <summary>
    /// The final period of the game. Possible values: Regular = Game ended in 90 minutes of regular time; ExtraTime = Game ended in extra time / overtime; PenaltyShootout = Game finished in penalty shootout time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public string? Period { get; init; }

    /// <summary>
    /// The clock for the game if it is in progress. Note: if the game hasn't started or the game is over; then this will be NULL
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
    /// The added stoppage time minute the game is currently in. Note: will be null when game is not in stoppage time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockExtra")]
    public int? ClockExtra { get; init; }

    /// <summary>
    /// A convenient string display of the current clock with format Clock+ClockExtra (ex 90+3)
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
    /// List of Live Odds from different sportsbooks with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiveOdds")]
    public IReadOnlyList<GameOddResultSoccerApi>? LiveOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameInfoResultSoccerApi? other)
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
            && RoundId.ValueEquals(other.RoundId)
            && Week.ValueEquals(other.Week)
            && AlternateMarketPregameOdds.ValueEquals(other.AlternateMarketPregameOdds)
            && Period.ValueEquals(other.Period)
            && Clock.ValueEquals(other.Clock)
            && Winner.ValueEquals(other.Winner)
            && AwayTeamScorePeriod1.ValueEquals(other.AwayTeamScorePeriod1)
            && AwayTeamScorePeriod2.ValueEquals(other.AwayTeamScorePeriod2)
            && AwayTeamScoreExtraTime.ValueEquals(other.AwayTeamScoreExtraTime)
            && AwayTeamScorePenalty.ValueEquals(other.AwayTeamScorePenalty)
            && HomeTeamScorePeriod1.ValueEquals(other.HomeTeamScorePeriod1)
            && HomeTeamScorePeriod2.ValueEquals(other.HomeTeamScorePeriod2)
            && HomeTeamScoreExtraTime.ValueEquals(other.HomeTeamScoreExtraTime)
            && HomeTeamScorePenalty.ValueEquals(other.HomeTeamScorePenalty)
            && ClockExtra.ValueEquals(other.ClockExtra)
            && ClockDisplay.ValueEquals(other.ClockDisplay)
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
        hash.AddValue(RoundId);
        hash.AddValue(Week);
        hash.AddValue(AlternateMarketPregameOdds);
        hash.AddValue(Period);
        hash.AddValue(Clock);
        hash.AddValue(Winner);
        hash.AddValue(AwayTeamScorePeriod1);
        hash.AddValue(AwayTeamScorePeriod2);
        hash.AddValue(AwayTeamScoreExtraTime);
        hash.AddValue(AwayTeamScorePenalty);
        hash.AddValue(HomeTeamScorePeriod1);
        hash.AddValue(HomeTeamScorePeriod2);
        hash.AddValue(HomeTeamScoreExtraTime);
        hash.AddValue(HomeTeamScorePenalty);
        hash.AddValue(ClockExtra);
        hash.AddValue(ClockDisplay);
        hash.AddValue(IsClosed);
        hash.AddValue(LiveOdds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
