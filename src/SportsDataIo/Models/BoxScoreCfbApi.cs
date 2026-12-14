using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreCfbApi
{
    /// <summary>
    /// The game details of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScoreCfbApi? Game { get; init; }

    /// <summary>
    /// The details of the periods (quarters &amp; overtime) for this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<PeriodCfbApi>? Periods { get; init; }

    /// <summary>
    /// The player game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameCfbApi>? PlayerGames { get; init; }

    /// <summary>
    /// The team game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGameCfbApi>? TeamGames { get; init; }

    /// <summary>
    /// The plays in which either team scoring during the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringPlays")]
    public IReadOnlyList<ScoringPlayCfbApi>? ScoringPlays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreCfbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Game.ValueEquals(other.Game)
            && Periods.ValueEquals(other.Periods)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && TeamGames.ValueEquals(other.TeamGames)
            && ScoringPlays.ValueEquals(other.ScoringPlays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Game);
        hash.AddValue(Periods);
        hash.AddValue(PlayerGames);
        hash.AddValue(TeamGames);
        hash.AddValue(ScoringPlays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
