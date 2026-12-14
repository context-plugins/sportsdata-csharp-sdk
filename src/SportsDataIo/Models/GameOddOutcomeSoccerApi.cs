using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameOddOutcomeSoccerApi
{
    /// <summary>
    /// The unique ID of this odd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddId")]
    public int? GameOddId { get; init; }

    /// <summary>
    /// The GameOddResultType of this outcome as an integer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddResultTypeId")]
    public int? GameOddResultTypeId { get; init; }

    /// <summary>
    /// The string identifier of the GameOddResultType of this outcome (e.g. Won, Lost, Push, Not Resulted, Incomplete)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddResultType")]
    public string? GameOddResultType { get; init; }

    /// <summary>
    /// The market type of the odd (ex: live; pregame; 90 minutes + stoppage time; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddType")]
    public string? OddType { get; init; }

    /// <summary>
    /// The GameOddOutcomeType of this outcome as a string
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddType")]
    public string? GameOddType { get; init; }

    /// <summary>
    /// The value that was bet in this outcome (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BetValue")]
    public double? BetValue { get; init; }

    /// <summary>
    /// The value that actually occurred in game (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualValue")]
    public double? ActualValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
