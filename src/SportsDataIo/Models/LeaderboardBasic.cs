using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record LeaderboardBasic
{
    /// <summary>
    /// The details of the tournament for this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tournament")]
    public TournamentBasicLeaderboardBasic? Tournament { get; init; }

    /// <summary>
    /// The details of the golfers who competed in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Players")]
    public IReadOnlyList<PlayerTournamentBasic>? Players { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LeaderboardBasic? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tournament.ValueEquals(other.Tournament)
            && Players.ValueEquals(other.Players)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tournament);
        hash.AddValue(Players);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
