using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GoalieDepthChart
{
    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team this player is employed by
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The full name of the goaltender
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Indicates whether it is a goalie tandem or not for a goalie depth chart (returns Tandem; Regular)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthType")]
    public string? DepthType { get; init; }

    /// <summary>
    /// If the goalie depth chart is displayed as a Tandem or as Regular
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayType")]
    public string? DisplayType { get; init; }

    /// <summary>
    /// The order of the goalie in the team's depth chart
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepthOrder")]
    public int? DepthOrder { get; init; }

    /// <summary>
    /// The timestamp of when this depth chart was last edited; based on US Eastern Time (EST/EDT)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
