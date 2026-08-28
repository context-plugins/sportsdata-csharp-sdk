using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record BoxScore1
{
    /// <summary>
    /// The game details of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game31? Game { get; init; }

    /// <summary>
    /// The details of the periods (quarters &amp; overtime) for this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period1>? Periods { get; init; }

    /// <summary>
    /// The player game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGame1>? PlayerGames { get; init; }

    /// <summary>
    /// The team game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGame1>? TeamGames { get; init; }

    /// <summary>
    /// The plays in which either team scoring during the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringPlays")]
    public IReadOnlyList<ScoringPlay>? ScoringPlays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
