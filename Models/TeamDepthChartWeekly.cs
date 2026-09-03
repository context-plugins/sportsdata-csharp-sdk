using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamDepthChartWeekly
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
    public IReadOnlyList<DepthChartWeekly>? Offense { get; init; }

    /// <summary>
    /// List of Defensive Depth Charts for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Defense")]
    public IReadOnlyList<DepthChartWeekly>? Defense { get; init; }

    /// <summary>
    /// List of Special Teams Depth Charts for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeams")]
    public IReadOnlyList<DepthChartWeekly>? SpecialTeams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
