using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TeamGoalieDepthChart? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GoalieDepthCharts.ValueEquals(other.GoalieDepthCharts)
            && TeamId.ValueEquals(other.TeamId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GoalieDepthCharts);
        hash.AddValue(TeamId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
