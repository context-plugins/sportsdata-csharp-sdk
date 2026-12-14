using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StandingMlbApi
{
    /// <summary>
    /// The MLB season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// Abbreviation of the team (e.g. LAD; PHI; BOS; CHC; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The city/location of the team (e.g. Los Angeles; Philadelphia; Boston; Chicago; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// Team's full name (city and mascot)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The league of the team (possible values: AL; NL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("League")]
    public string? League { get; init; }

    /// <summary>
    /// The division of the team (e.g. East, Central, West)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// The total number of wins by a team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// Total number of losses by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// Winning percentage of a team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Percentage")]
    public double? Percentage { get; init; }

    /// <summary>
    /// Total number of division wins in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionWins")]
    public int? DivisionWins { get; init; }

    /// <summary>
    /// Total number of division losses in a season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionLosses")]
    public int? DivisionLosses { get; init; }

    /// <summary>
    /// Number of games behind the first place team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GamesBehind")]
    public double? GamesBehind { get; init; }

    /// <summary>
    /// Total number of wins in the last ten games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTenGamesWins")]
    public int? LastTenGamesWins { get; init; }

    /// <summary>
    /// Total number of losses in the last ten games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTenGamesLosses")]
    public int? LastTenGamesLosses { get; init; }

    /// <summary>
    /// Current streak the team is on (e.g. Win 3, Lost 3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streak")]
    public string? Streak { get; init; }

    /// <summary>
    /// The ranking in the league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeagueRank")]
    public int? LeagueRank { get; init; }

    /// <summary>
    /// The ranking in the division (e.g. 1, 2, 3, 4, 5)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionRank")]
    public int? DivisionRank { get; init; }

    /// <summary>
    /// The rank of the team in terms of Wild Card standings only
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WildCardRank")]
    public int? WildCardRank { get; init; }

    /// <summary>
    /// The number of games behind a team is of the final Wild Card spot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WildCardGamesBehind")]
    public double? WildCardGamesBehind { get; init; }

    /// <summary>
    /// Total number of home wins in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeWins")]
    public int? HomeWins { get; init; }

    /// <summary>
    /// Total number of home losses in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLosses")]
    public int? HomeLosses { get; init; }

    /// <summary>
    /// Total number of away wins in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayWins")]
    public int? AwayWins { get; init; }

    /// <summary>
    /// Total number of away losses in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayLosses")]
    public int? AwayLosses { get; init; }

    /// <summary>
    /// Total number of wins in daytime games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayWins")]
    public int? DayWins { get; init; }

    /// <summary>
    /// Total number of losses in daytime games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayLosses")]
    public int? DayLosses { get; init; }

    /// <summary>
    /// Total number of wins in nighttime games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NightWins")]
    public int? NightWins { get; init; }

    /// <summary>
    /// Total number of losses in nighttime games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NightLosses")]
    public int? NightLosses { get; init; }

    /// <summary>
    /// Total runs scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunsScored")]
    public int? RunsScored { get; init; }

    /// <summary>
    /// Total number of runs scored by the opponents of a specified team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunsAgainst")]
    public int? RunsAgainst { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched the best record in their respective league; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedBestLeagueRecord")]
    public bool? ClinchedBestLeagueRecord { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched Wild Card spot; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedWildCard")]
    public bool? ClinchedWildCard { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched their division; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedDivision")]
    public bool? ClinchedDivision { get; init; }

    /// <summary>
    /// Returns TRUE if team has been eliminated from playoff contention; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EliminatedFromPlayoffContention")]
    public bool? EliminatedFromPlayoffContention { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
