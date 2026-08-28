using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record LeaderboardBasic
{
    /// <summary>
    /// The details of the tournament for this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tournament")]
    public TournamentBasic2? Tournament { get; init; }

    /// <summary>
    /// The details of the golfers who competed in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Players")]
    public IReadOnlyList<PlayerTournamentBasic>? Players { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
