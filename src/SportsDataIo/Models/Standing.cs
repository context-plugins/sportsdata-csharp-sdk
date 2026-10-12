using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Standing
{
    /// <summary>
    /// The type of season that this game corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The conference of the team (e.g. AFC or NFC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The division of the team (e.g. East; North; South; West)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The full name of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Total number of wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// Regular season losses by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// Total ties by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ties")]
    public int? Ties { get; init; }

    /// <summary>
    /// The winning percentage of the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Percentage")]
    public double? Percentage { get; init; }

    /// <summary>
    /// Total points scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsFor")]
    public int? PointsFor { get; init; }

    /// <summary>
    /// Total points allowed by the team during the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAgainst")]
    public int? PointsAgainst { get; init; }

    /// <summary>
    /// Difference between PointsFor and PointsAgainst for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetPoints")]
    public int? NetPoints { get; init; }

    /// <summary>
    /// Total touchdowns scored by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Touchdowns")]
    public int? Touchdowns { get; init; }

    /// <summary>
    /// Regular season wins within the division by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionWins")]
    public int? DivisionWins { get; init; }

    /// <summary>
    /// Regular season losses within the division by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionLosses")]
    public int? DivisionLosses { get; init; }

    /// <summary>
    /// Regular season wins within the conference by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceWins")]
    public int? ConferenceWins { get; init; }

    /// <summary>
    /// Regular season losses within the conference by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceLosses")]
    public int? ConferenceLosses { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// Regular season ties within the division by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionTies")]
    public int? DivisionTies { get; init; }

    /// <summary>
    /// Regular season ties within the conference by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceTies")]
    public int? ConferenceTies { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Team's rank within the division
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionRank")]
    public int? DivisionRank { get; init; }

    /// <summary>
    /// Team's rank within the conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceRank")]
    public int? ConferenceRank { get; init; }

    /// <summary>
    /// Home wins for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeWins")]
    public int? HomeWins { get; init; }

    /// <summary>
    /// Home losses for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLosses")]
    public int? HomeLosses { get; init; }

    /// <summary>
    /// Home ties for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTies")]
    public int? HomeTies { get; init; }

    /// <summary>
    /// Away wins for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayWins")]
    public int? AwayWins { get; init; }

    /// <summary>
    /// Away losses for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayLosses")]
    public int? AwayLosses { get; init; }

    /// <summary>
    /// Away ties for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTies")]
    public int? AwayTies { get; init; }

    /// <summary>
    /// The current winning or losing streak for this team (negative numbers represent losing streaks).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streak")]
    public int? Streak { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched their division; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedDivision")]
    public bool? ClinchedDivision { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched a Wild Card spot; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedWildCard")]
    public bool? ClinchedWildCard { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched a first-round bye in the playoffs; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedBye")]
    public bool? ClinchedBye { get; init; }

    /// <summary>
    /// Returns TRUE if team has been eliminated from playoff contention; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EliminatedFromPlayoffContention")]
    public bool? EliminatedFromPlayoffContention { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
