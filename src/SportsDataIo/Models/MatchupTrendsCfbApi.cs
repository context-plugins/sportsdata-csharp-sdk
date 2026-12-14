using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record MatchupTrendsCfbApi
{
    /// <summary>
    /// The most recent future game for the team and their opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingGame")]
    public GameMatchupTrendsCfbApi? UpcomingGame { get; init; }

    /// <summary>
    /// The collection of team trends between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamTrends")]
    public IReadOnlyList<TeamTrendsCfbApi>? TeamTrends { get; init; }

    /// <summary>
    /// The collection of team game trends against the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamMatchupTrends")]
    public IReadOnlyList<TeamGameTrendsCfbApi>? TeamMatchupTrends { get; init; }

    /// <summary>
    /// The collection of opponent game trends against team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentMatchupTrends")]
    public IReadOnlyList<TeamGameTrendsCfbApi>? OpponentMatchupTrends { get; init; }

    /// <summary>
    /// The collection of last 10 game scores between each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousGames")]
    public IReadOnlyList<GameCfbApi>? PreviousGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchupTrendsCfbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpcomingGame.ValueEquals(other.UpcomingGame)
            && TeamTrends.ValueEquals(other.TeamTrends)
            && TeamMatchupTrends.ValueEquals(other.TeamMatchupTrends)
            && OpponentMatchupTrends.ValueEquals(other.OpponentMatchupTrends)
            && PreviousGames.ValueEquals(other.PreviousGames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpcomingGame);
        hash.AddValue(TeamTrends);
        hash.AddValue(TeamMatchupTrends);
        hash.AddValue(OpponentMatchupTrends);
        hash.AddValue(PreviousGames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
