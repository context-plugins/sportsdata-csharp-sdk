using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record QuarterNbaApi
{
    /// <summary>
    /// Unique identifier for each Quarter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterID")]
    public int? QuarterId { get; init; }

    /// <summary>
    /// The unique ID of the game associated with this quarter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The Number (Order) of the Quarter in the scope of the Game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// The Name of the Quarter (possible values: 1, 2, 3, 4, OT, OT2, OT3, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The total points scored by the away team in the given period only
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScore")]
    public int? AwayScore { get; init; }

    /// <summary>
    /// The total points scored by the home team in the given period only
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScore")]
    public int? HomeScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
