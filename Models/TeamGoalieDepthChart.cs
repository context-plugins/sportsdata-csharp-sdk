using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sportsdata.Models;

public record TeamGoalieDepthChart
{
    /// <summary>
    /// List of players that make up the goalie depth chart for each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalieDepthCharts")]
    public IReadOnlyList<GoalieDepthChart>? GoalieDepthCharts { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }
}
