using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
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

    public virtual bool Equals(TeamDepthChartWeekly? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TeamId.ValueEquals(other.TeamId)
            && Offense.ValueEquals(other.Offense)
            && Defense.ValueEquals(other.Defense)
            && SpecialTeams.ValueEquals(other.SpecialTeams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TeamId);
        hash.AddValue(Offense);
        hash.AddValue(Defense);
        hash.AddValue(SpecialTeams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
