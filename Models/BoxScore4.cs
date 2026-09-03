using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScore4
{
    /// <summary>
    /// Returns the game details for a given game's box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game34? Game { get; init; }

    /// <summary>
    /// The details of the periods (halves &amp; overtime) for this game. Note: the scores are for that half/period only, not total score of game at that point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period2>? Periods { get; init; }

    /// <summary>
    /// The player game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGame5>? PlayerGames { get; init; }

    /// <summary>
    /// The team game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGame5>? TeamGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
