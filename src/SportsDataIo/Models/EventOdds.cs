using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record EventOdds
{
    /// <summary>
    /// The Event as an object - including the EventID, LeagueID, Name (and ShortName)of the Event, Season, Day, DateTime, &amp; Status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Event")]
    public Event1? Event { get; init; }

    /// <summary>
    /// The Event's collection of FightOdds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightOdds")]
    public IReadOnlyList<FightOdds>? FightOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
