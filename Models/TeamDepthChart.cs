using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamDepthChart
{
    /// <summary>
    /// Unique ID of Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// List of Offensive Depth Charts for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offense")]
    public IReadOnlyList<DepthChart>? Offense { get; init; }

    /// <summary>
    /// List of Defensive Depth Charts for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Defense")]
    public IReadOnlyList<DepthChart>? Defense { get; init; }

    /// <summary>
    /// List of Special Teams Depth Charts for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeams")]
    public IReadOnlyList<DepthChart>? SpecialTeams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
