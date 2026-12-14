using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreWnbaApi
{
    /// <summary>
    /// Returns the game details for a given game's box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScoreWnbaApi? Game { get; init; }

    /// <summary>
    /// The details of the quarters (including overtime periods) for this game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarters")]
    public IReadOnlyList<QuarterWnbaApi>? Quarters { get; init; }

    /// <summary>
    /// The team game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGameWnbaApi>? TeamGames { get; init; }

    /// <summary>
    /// The player game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameWnbaApi>? PlayerGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreWnbaApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Game.ValueEquals(other.Game)
            && Quarters.ValueEquals(other.Quarters)
            && TeamGames.ValueEquals(other.TeamGames)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Game);
        hash.AddValue(Quarters);
        hash.AddValue(TeamGames);
        hash.AddValue(PlayerGames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
