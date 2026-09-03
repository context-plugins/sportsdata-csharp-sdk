using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DriverRaceOdd
{
    /// <summary>
    /// The unique ID of the DriverRaceOdd record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverRaceOddID")]
    public int? DriverRaceOddId { get; init; }

    /// <summary>
    /// The ID of the Sportsbook associated with this record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookID")]
    public int? SportsbookId { get; init; }

    /// <summary>
    /// The name of the Sportbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookName")]
    public string? SportsbookName { get; init; }

    /// <summary>
    /// The driver's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverName")]
    public string? DriverName { get; init; }

    /// <summary>
    /// The unique ID of the driver associated with this record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriverID")]
    public int? DriverId { get; init; }

    /// <summary>
    /// The odds for this record, in American format i.e. +800, -200, etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddsToWin")]
    public int? OddsToWin { get; init; }

    /// <summary>
    /// The date/time when this race was created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The date and time when this record was last seen from the sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// Indicates whether the odd is available for wagering at the related Sportsbook (excludes Consensus)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAvailable")]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// The URL for sportsbook event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookUrl")]
    public string? SportsbookUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
