using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record MatchupTrends4
{
    /// <summary>
    /// Upcoming game between the team and the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGame")]
    public Game34? UpcomingGame { get; init; }

    /// <summary>
    /// The collection of team trends between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamTrends")]
    public IReadOnlyList<TeamTrends4>? TeamTrends { get; init; }

    /// <summary>
    /// The collection of team game trends against opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamMatchupTrends")]
    public IReadOnlyList<TeamGameTrends>? TeamMatchupTrends { get; init; }

    /// <summary>
    /// The collection of opponent game trends against a specific team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentMatchupTrends")]
    public IReadOnlyList<TeamGameTrends>? OpponentMatchupTrends { get; init; }

    /// <summary>
    /// The collection of last 10 game scores between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousGames")]
    public IReadOnlyList<Game8>? PreviousGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
