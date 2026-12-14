using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TournamentOdds
{
    /// <summary>
    /// The details of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tournament")]
    public TournamentTournamentOdds? Tournament { get; init; }

    /// <summary>
    /// The tournaments collection of PlayerTournamentOdds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentOdds")]
    public IReadOnlyList<PlayerTournamentOdd>? PlayerTournamentOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TournamentOdds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tournament.ValueEquals(other.Tournament)
            && PlayerTournamentOdds.ValueEquals(other.PlayerTournamentOdds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tournament);
        hash.AddValue(PlayerTournamentOdds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
