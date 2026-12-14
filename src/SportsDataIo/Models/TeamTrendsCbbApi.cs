using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamTrendsCbbApi
{
    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The next scheduled game for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGame")]
    public GameTeamTrendsCbbApi? UpcomingGame { get; init; }

    /// <summary>
    /// The collection of game trends for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGameTrends")]
    public IReadOnlyList<TeamGameTrendsCbbApi>? TeamGameTrends { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TeamTrendsCbbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Team.ValueEquals(other.Team)
            && TeamId.ValueEquals(other.TeamId)
            && UpcomingGame.ValueEquals(other.UpcomingGame)
            && TeamGameTrends.ValueEquals(other.TeamGameTrends)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Team);
        hash.AddValue(TeamId);
        hash.AddValue(UpcomingGame);
        hash.AddValue(TeamGameTrends);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
