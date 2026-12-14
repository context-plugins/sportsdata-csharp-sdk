using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record EventOdds
{
    /// <summary>
    /// The Event as an object - including the EventID, LeagueID, Name (and ShortName)of the Event, Season, Day, DateTime, &amp; Status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Event")]
    public EventEventOdds? Event { get; init; }

    /// <summary>
    /// The Event's collection of FightOdds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightOdds")]
    public IReadOnlyList<FightOdds>? FightOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventOdds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Event.ValueEquals(other.Event)
            && FightOdds.ValueEquals(other.FightOdds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Event);
        hash.AddValue(FightOdds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
