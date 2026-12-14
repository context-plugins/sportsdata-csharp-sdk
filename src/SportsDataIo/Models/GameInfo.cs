using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameInfo
{
    /// <summary>
    /// Unique ID of the score/game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreId")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// The year of the season during which this game occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this game corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL week of the game (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to 4). Note: seasons after 2021 will have only 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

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
    /// The status of the game. For a description of possible values, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/14287629964567-Process-Guide-Game-Status" target="_blank"&gt;here.&lt;/a&gt; For how suspended and postponed games are handled specifically, see &lt;a href="https://support.sportsdata.io/hc/en-us/articles/4404845580567-Postponed-and-Rescheduled-Games" target="_blank"&gt;here&lt;/a&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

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
    /// The name of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamName")]
    public string? AwayTeamName { get; init; }

    /// <summary>
    /// The name of the home team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamName")]
    public string? HomeTeamName { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameId")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamId")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamId")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// List of Pregame Odds from different sportsbooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PregameOdds")]
    public IReadOnlyList<GameOdd>? PregameOdds { get; init; }

    /// <summary>
    /// List of Live Odds from different sportsbooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiveOdds")]
    public IReadOnlyList<GameOdd>? LiveOdds { get; init; }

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
    /// The total points scored by both teams in the game tied to this event (updated after game ends to allow for resulting bets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// Rotation Number of home team in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRotationNumber")]
    public int? HomeRotationNumber { get; init; }

    /// <summary>
    /// Rotation Number of away team in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayRotationNumber")]
    public int? AwayRotationNumber { get; init; }

    /// <summary>
    /// List of Alternate Market Pregame Odds from different sportsbooks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternateMarketPregameOdds")]
    public IReadOnlyList<GameOdd>? AlternateMarketPregameOdds { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameId")]
    public int? GameId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScoreId.ValueEquals(other.ScoreId)
            && Season.ValueEquals(other.Season)
            && SeasonType.ValueEquals(other.SeasonType)
            && Week.ValueEquals(other.Week)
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
            && LiveOdds.ValueEquals(other.LiveOdds)
            && HomeTeamScore.ValueEquals(other.HomeTeamScore)
            && AwayTeamScore.ValueEquals(other.AwayTeamScore)
            && TotalScore.ValueEquals(other.TotalScore)
            && HomeRotationNumber.ValueEquals(other.HomeRotationNumber)
            && AwayRotationNumber.ValueEquals(other.AwayRotationNumber)
            && AlternateMarketPregameOdds.ValueEquals(other.AlternateMarketPregameOdds)
            && GameId.ValueEquals(other.GameId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScoreId);
        hash.AddValue(Season);
        hash.AddValue(SeasonType);
        hash.AddValue(Week);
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
        hash.AddValue(LiveOdds);
        hash.AddValue(HomeTeamScore);
        hash.AddValue(AwayTeamScore);
        hash.AddValue(TotalScore);
        hash.AddValue(HomeRotationNumber);
        hash.AddValue(AwayRotationNumber);
        hash.AddValue(AlternateMarketPregameOdds);
        hash.AddValue(GameId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
