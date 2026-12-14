using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingOutcomeResultCbbApi
{
    /// <summary>
    /// The unique ID associated with this specific outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeID")]
    public int? BettingOutcomeId { get; init; }

    /// <summary>
    /// The BettingResultType of this outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingResultTypeID")]
    public int? BettingResultTypeId { get; init; }

    /// <summary>
    /// The BettingResultTypeID of this outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingResultType")]
    public string? BettingResultType { get; init; }

    /// <summary>
    /// The BettingOutcomeTypeID of this outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypeID")]
    public int? BettingOutcomeTypeId { get; init; }

    /// <summary>
    /// The name of betting outcome type (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeType")]
    public string? BettingOutcomeType { get; init; }

    /// <summary>
    /// The value of the given result from a sportsbook for a game (i.e. If a team won a game by 5 and the spread was -6.5, the actual value would be 5 and the bet value would be -6.5)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BetValue")]
    public double? BetValue { get; init; }

    /// <summary>
    /// The value of the actual result that occured in game (i.e. If a team won a game by 5 and the spread was -6.5, the actual value would be 5 and the bet value would be -6.5)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualValue")]
    public double? ActualValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
