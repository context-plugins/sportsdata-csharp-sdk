using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DriverRaceBasic
{
    /// <summary>
    /// The unique ID of this stat record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatID")]
    public int? StatId { get; init; }

    /// <summary>
    /// The unique ID of this driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverID")]
    public int? DriverId { get; init; }

    /// <summary>
    /// The season that this race is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The driver's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The driver's car number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// The driver's car number for display purposes (with leading zeros when necessary)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberDisplay")]
    public string? NumberDisplay { get; init; }

    /// <summary>
    /// The manufacturer of the driver's car
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Manufacturer")]
    public string? Manufacturer { get; init; }

    /// <summary>
    /// The driver's starting position for the race (typically the same as the PoleFinalPosition)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartPosition")]
    public double? StartPosition { get; init; }

    /// <summary>
    /// The driver's final position for the race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinalPosition")]
    public double? FinalPosition { get; init; }

    /// <summary>
    /// The driver's differential between their final position and their starting position
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionDifferential")]
    public double? PositionDifferential { get; init; }

    /// <summary>
    /// The total number of laps completed by the driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Laps")]
    public double? Laps { get; init; }

    /// <summary>
    /// The total number of laps that this driver completed while in first place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LapsLed")]
    public double? LapsLed { get; init; }

    /// <summary>
    /// The total points scored by this driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Points")]
    public double? Points { get; init; }

    /// <summary>
    /// Indicates whether this driver won the race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public double? Wins { get; init; }

    /// <summary>
    /// Indicates whether this driver won the qualifying race (pole)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Poles")]
    public double? Poles { get; init; }

    /// <summary>
    /// Driver's current position in the race; updated live
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPosition")]
    public double? CurrentPosition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
