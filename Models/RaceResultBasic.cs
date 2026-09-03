using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record RaceResultBasic
{
    /// <summary>
    /// RaceBasic object (Includes basic information such as RaceID, Day, DateTime, Updated, and Created)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Race")]
    public RaceBasic2? Race { get; init; }

    /// <summary>
    /// StatBasic object (includes basic information on the drivers race performance such as DriveID, Season, Driver's Name, Start and Final positions, Lap information, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverRaces")]
    public IReadOnlyList<DriverRaceBasic>? DriverRaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
