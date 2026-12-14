using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StandingSoccerApi
{
    /// <summary>
    /// The unique ID of the standing
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandingId")]
    public int? StandingId { get; init; }

    /// <summary>
    /// The unique ID of the round that this team is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundId")]
    public int? RoundId { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamId")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The team's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The short name of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The scope of the standing (possible values: Total, Away, Home)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// The order of the teams in the standing (e.g 1; 2; 3; 4; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Order")]
    public int? Order { get; init; }

    /// <summary>
    /// Total number of games played by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public int? Games { get; init; }

    /// <summary>
    /// Number of wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// The number of losses for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// Number of draws by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Draws")]
    public int? Draws { get; init; }

    /// <summary>
    /// Total number of goals scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalsScored")]
    public int? GoalsScored { get; init; }

    /// <summary>
    /// Total number of goals against by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalsAgainst")]
    public int? GoalsAgainst { get; init; }

    /// <summary>
    /// The goal differential of the team in the season. Note: GoalDifferential = GoalsScored - GoalsAgainst
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalsDifferential")]
    public int? GoalsDifferential { get; init; }

    /// <summary>
    /// Total points accumulated by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Points")]
    public int? Points { get; init; }

    /// <summary>
    /// The name of the group (when applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Group")]
    public string? Group { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
