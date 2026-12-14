using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerSeasonGolfApi
{
    /// <summary>
    /// The unique ID of the golfer season record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSeasonID")]
    public int? PlayerSeasonId { get; init; }

    /// <summary>
    /// The PGA season for which this record applies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The unique ID of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The full name of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The player's latest World Golf Ranking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorldGolfRank")]
    public int? WorldGolfRank { get; init; }

    /// <summary>
    /// The player's World Golf Ranking from the previous week
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorldGolfRankLastWeek")]
    public int? WorldGolfRankLastWeek { get; init; }

    /// <summary>
    /// The total number of tournaments the player competed in during the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Events")]
    public int? Events { get; init; }

    /// <summary>
    /// The total Average World Golf Ranking points scored on tournaments during this season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AveragePoints")]
    public double? AveragePoints { get; init; }

    /// <summary>
    /// Total World Golf Ranking points scored on tournaments during this season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalPoints")]
    public double? TotalPoints { get; init; }

    /// <summary>
    /// Total World Golf Ranking points lost after the golfers most recent performance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsLost")]
    public double? PointsLost { get; init; }

    /// <summary>
    /// Total World Golf Ranking points gained after the golfers most recent performance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsGained")]
    public double? PointsGained { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
