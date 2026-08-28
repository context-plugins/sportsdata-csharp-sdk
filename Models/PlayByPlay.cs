using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record PlayByPlay
{
    /// <summary>
    /// The details of the game associated with this play-by-play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game51? Game { get; init; }

    /// <summary>
    /// The details of the plays associated with this play-by-play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Plays")]
    public IReadOnlyList<Play>? Plays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
