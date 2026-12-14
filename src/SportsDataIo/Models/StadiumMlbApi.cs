using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StadiumMlbApi
{
    /// <summary>
    /// The unique ID of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// Whether or not this stadium is active
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The full name of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The city where the stadium is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The state where the stadium is located (only US and Canadian stadiums will have values)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The 3-digit country code where the stadium is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The estimated seating capacity of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capacity")]
    public int? Capacity { get; init; }

    /// <summary>
    /// The playing surface of the stadium (Grass, Artificial or Dome)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Surface")]
    public string? Surface { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the left field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeftField")]
    public int? LeftField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the mid left field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MidLeftField")]
    public int? MidLeftField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the left center field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeftCenterField")]
    public int? LeftCenterField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the mid left center field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MidLeftCenterField")]
    public int? MidLeftCenterField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the center field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CenterField")]
    public int? CenterField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the mid right center field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MidRightCenterField")]
    public int? MidRightCenterField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the right center field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RightCenterField")]
    public int? RightCenterField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the mid right field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MidRightField")]
    public int? MidRightField { get; init; }

    /// <summary>
    /// The estimated distance between home plate and the right field wall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RightField")]
    public int? RightField { get; init; }

    /// <summary>
    /// The geographic latitude coordinate of this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLat")]
    public double? GeoLat { get; init; }

    /// <summary>
    /// The geographic longitude coordinate of this venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeoLong")]
    public double? GeoLong { get; init; }

    /// <summary>
    /// The altitude of the stadium in feet
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Altitude")]
    public int? Altitude { get; init; }

    /// <summary>
    /// The direction that the batter is facing while looking at the pitcher's mound. If the home plate is at the north of the stadium, the batter is facing south, so the value is given as 180 degrees. If home plate is at the east the batter faces west, so it's 270 degrees. If the home plate is at the south the batter faces north, so it's 0 degrees. If the home plate is at the west the batter faces east, so it's 90 degrees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePlateDirection")]
    public int? HomePlateDirection { get; init; }

    /// <summary>
    /// The type of the stadium (possible values: Outdoor, Dome, RetractableDome)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
