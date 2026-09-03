using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScore1
{
    /// <summary>
    /// The details of the game associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game41? Game { get; init; }

    /// <summary>
    /// The inning details associated with the box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Innings")]
    public IReadOnlyList<Inning>? Innings { get; init; }

    /// <summary>
    /// The team game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGame2>? TeamGames { get; init; }

    /// <summary>
    /// The player game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGame2>? PlayerGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
