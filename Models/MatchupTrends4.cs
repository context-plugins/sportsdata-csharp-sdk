using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record MatchupTrends4
{
    /// <summary>
    /// The most recent future game for the team and their opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGame")]
    public Game23? UpcomingGame { get; init; }

    /// <summary>
    /// The collection of team trends between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamTrends")]
    public IReadOnlyList<TeamTrends2>? TeamTrends { get; init; }

    /// <summary>
    /// The collection of team game trends against the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamMatchupTrends")]
    public IReadOnlyList<TeamGameTrends>? TeamMatchupTrends { get; init; }

    /// <summary>
    /// The collection of opponent game trends against team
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
