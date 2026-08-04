using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sportsdata.Models;

public record PlayByPlay3
{
    /// <summary>
    /// The details of the game associated with this play-by-play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game53? Game { get; init; }

    /// <summary>
    /// List of Plays in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Plays")]
    public IReadOnlyList<Play3>? Plays { get; init; }
}
