using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sportsdata.Models;

public record TeamDepthChart
{
    /// <summary>
    /// List of Depth Chart Records for Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthCharts")]
    public IReadOnlyList<DepthChart>? DepthCharts { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }
}
