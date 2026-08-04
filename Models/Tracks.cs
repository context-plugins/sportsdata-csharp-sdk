using System.Text.Json.Serialization;

namespace Sportsdata.Models;

public record Tracks
{
    /// <summary>
    /// The name of the track for this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Track")]
    public string? Track { get; init; }
}
