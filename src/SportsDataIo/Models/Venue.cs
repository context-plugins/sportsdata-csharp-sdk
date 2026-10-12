using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Venue
{
    /// <summary>
    /// The unique ID of the venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VenueId")]
    public int? VenueId { get; init; }

    /// <summary>
    /// The full name of the venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The address where the venue is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The city where the venue is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The zip code of where the venue is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zip")]
    public string? Zip { get; init; }

    /// <summary>
    /// The country name of where the venue is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// Indicates whether this venue is actively used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Open")]
    public bool? Open { get; init; }

    /// <summary>
    /// The year the venue opened (e.g. 1950; 1960; etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opened")]
    public int? Opened { get; init; }

    /// <summary>
    /// A nickname for this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname1")]
    public string? Nickname1 { get; init; }

    /// <summary>
    /// A nickname for this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname2")]
    public string? Nickname2 { get; init; }

    /// <summary>
    /// The estimated seating capacity of the venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capacity")]
    public int? Capacity { get; init; }

    /// <summary>
    /// The playing surface of the stadium. Possible values: Grass; Artificial
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Surface")]
    public string? Surface { get; init; }

    /// <summary>
    /// The geographic latitude coordinate of this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLat")]
    public double? GeoLat { get; init; }

    /// <summary>
    /// The geographic latitude coordinate of this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLong")]
    public double? GeoLong { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
