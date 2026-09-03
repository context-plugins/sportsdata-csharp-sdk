using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TournamentOdds
{
    /// <summary>
    /// The details of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tournament")]
    public Tournament3? Tournament { get; init; }

    /// <summary>
    /// The tournaments collection of PlayerTournamentOdds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentOdds")]
    public IReadOnlyList<PlayerTournamentOdd>? PlayerTournamentOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
