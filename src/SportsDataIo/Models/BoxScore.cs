using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScore
{
    /// <summary>
    /// The details of the game associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScore? Game { get; init; }

    /// <summary>
    /// The details of the quarters associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarters")]
    public IReadOnlyList<QuarterNbaApi>? Quarters { get; init; }

    /// <summary>
    /// The team game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGameNbaApi>? TeamGames { get; init; }

    /// <summary>
    /// The player game stats associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameNbaApi>? PlayerGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScore? other)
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
