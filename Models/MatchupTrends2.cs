using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record MatchupTrends2
{
    /// <summary>
    /// Next scheduled game for the team with a specified opposing team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGame")]
    public Game31? UpcomingGame { get; init; }

    /// <summary>
    /// The collection of team trends between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamTrends")]
    public IReadOnlyList<TeamTrends1>? TeamTrends { get; init; }

    /// <summary>
    /// The collection of team game trends against opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamMatchupTrends")]
    public IReadOnlyList<TeamGameTrends>? TeamMatchupTrends { get; init; }

    /// <summary>
    /// The collection of opponent game trends against the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentMatchupTrends")]
    public IReadOnlyList<TeamGameTrends>? OpponentMatchupTrends { get; init; }

    /// <summary>
    /// The collection of last 10 game scores between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousGames")]
    public IReadOnlyList<Game6>? PreviousGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
