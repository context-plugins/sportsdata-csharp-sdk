using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreNhlApi
{
    /// <summary>
    /// The details of the game associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScoreNhlApi? Game { get; init; }

    /// <summary>
    /// The details of the periods associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period>? Periods { get; init; }

    /// <summary>
    /// The team game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGameNhlApi>? TeamGames { get; init; }

    /// <summary>
    /// The player game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameNhlApi>? PlayerGames { get; init; }

    /// <summary>
    /// The details of any shootout plays associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShootoutPlays")]
    public IReadOnlyList<PlayNhlApi>? ShootoutPlays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreNhlApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Game.ValueEquals(other.Game)
            && Periods.ValueEquals(other.Periods)
            && TeamGames.ValueEquals(other.TeamGames)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && ShootoutPlays.ValueEquals(other.ShootoutPlays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Game);
        hash.AddValue(Periods);
        hash.AddValue(TeamGames);
        hash.AddValue(PlayerGames);
        hash.AddValue(ShootoutPlays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
