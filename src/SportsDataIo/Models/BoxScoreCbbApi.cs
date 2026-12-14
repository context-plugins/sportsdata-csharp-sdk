using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreCbbApi
{
    /// <summary>
    /// Returns the game details for a given game's box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScoreCbbApi? Game { get; init; }

    /// <summary>
    /// The details of the periods (halves &amp; overtime) for this game. Note: the scores are for that half/period only, not total score of game at that point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<PeriodCbbApi>? Periods { get; init; }

    /// <summary>
    /// The player game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameCbbApi>? PlayerGames { get; init; }

    /// <summary>
    /// The team game stats of this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGameCbbApi>? TeamGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreCbbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Game.ValueEquals(other.Game)
            && Periods.ValueEquals(other.Periods)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && TeamGames.ValueEquals(other.TeamGames)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
