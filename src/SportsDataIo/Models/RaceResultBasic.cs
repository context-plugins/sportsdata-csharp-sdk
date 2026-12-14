using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record RaceResultBasic
{
    /// <summary>
    /// RaceBasic object (Includes basic information such as RaceID, Day, DateTime, Updated, and Created)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Race")]
    public RaceBasicRaceResultBasic? Race { get; init; }

    /// <summary>
    /// StatBasic object (includes basic information on the drivers race performance such as DriveID, Season, Driver's Name, Start and Final positions, Lap information, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverRaces")]
    public IReadOnlyList<DriverRaceBasic>? DriverRaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RaceResultBasic? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Race.ValueEquals(other.Race)
            && DriverRaces.ValueEquals(other.DriverRaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Race);
        hash.AddValue(DriverRaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
