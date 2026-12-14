using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StandingNbaApi
{
    /// <summary>
    /// The NBA season that these totals apply for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar; 6=Exhibition).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The unique ID for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The key (short team name) of the team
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
    /// The team's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The conference of the team (can either be Eastern or Western)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The division of the team (e.g. Atlantic, Central, Southeast, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// Total wins by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// Total losses by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// The team's winning percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Percentage")]
    public double? Percentage { get; init; }

    /// <summary>
    /// Total conference wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceWins")]
    public int? ConferenceWins { get; init; }

    /// <summary>
    /// Total conference losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceLosses")]
    public int? ConferenceLosses { get; init; }

    /// <summary>
    /// Total number of division wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionWins")]
    public int? DivisionWins { get; init; }

    /// <summary>
    /// Total number of division losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionLosses")]
    public int? DivisionLosses { get; init; }

    /// <summary>
    /// Total number of home game wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeWins")]
    public int? HomeWins { get; init; }

    /// <summary>
    /// Total number of home game losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLosses")]
    public int? HomeLosses { get; init; }

    /// <summary>
    /// Total number of away game wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayWins")]
    public int? AwayWins { get; init; }

    /// <summary>
    /// Total number of away game losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayLosses")]
    public int? AwayLosses { get; init; }

    /// <summary>
    /// Total wins in the last 10 games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTenWins")]
    public int? LastTenWins { get; init; }

    /// <summary>
    /// Total losses in the last 10 games
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTenLosses")]
    public int? LastTenLosses { get; init; }

    /// <summary>
    /// Average points scored by the team per game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsPerGameFor")]
    public double? PointsPerGameFor { get; init; }

    /// <summary>
    /// Average points scored against the team per game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsPerGameAgainst")]
    public double? PointsPerGameAgainst { get; init; }

    /// <summary>
    /// Total games that the streak (winning or losing) has lasted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streak")]
    public int? Streak { get; init; }

    /// <summary>
    /// Total number of games behind the top ranked team for a given team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GamesBack")]
    public double? GamesBack { get; init; }

    /// <summary>
    /// The winning or losing streak written in the form W5 or L1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreakDescription")]
    public string? StreakDescription { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Team rank at the conference level
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceRank")]
    public int? ConferenceRank { get; init; }

    /// <summary>
    /// Team rank at the division level
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionRank")]
    public int? DivisionRank { get; init; }

    /// <summary>
    /// Returns TRUE if a team has clinched their division; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedDivision")]
    public bool? ClinchedDivision { get; init; }

    /// <summary>
    /// Returns TRUE if a team has clinched a playoff spot; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedPlayoffBerth")]
    public bool? ClinchedPlayoffBerth { get; init; }

    /// <summary>
    /// Returns TRUE if a team has clinched a playoff spot through the play-in; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WonPlayInTournament")]
    public bool? WonPlayInTournament { get; init; }

    /// <summary>
    /// Returns TRUE if a team has clinched a spot in the play-in; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedPlayInTournamentBerth")]
    public bool? ClinchedPlayInTournamentBerth { get; init; }

    /// <summary>
    /// Returns TRUE if a team has been eliminated from playoff contention; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EliminatedFromPlayoffContention")]
    public bool? EliminatedFromPlayoffContention { get; init; }

    /// <summary>
    /// Returns TRUE if a team has clinched their conference; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedConference")]
    public bool? ClinchedConference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
