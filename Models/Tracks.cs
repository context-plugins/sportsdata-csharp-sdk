using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record Tracks
{
    /// <summary>
    /// The name of the track for this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Track")]
    public string? Track { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
