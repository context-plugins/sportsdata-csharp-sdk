using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingSplitNbaApi
{
    /// <summary>
    /// The unique ID assciated with the betting split
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketSplitID")]
    public int? BettingMarketSplitId { get; init; }

    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// The BettingOutcomeTypeID of this outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypeID")]
    public int? BettingOutcomeTypeId { get; init; }

    /// <summary>
    /// The name of outcome type (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeType")]
    public string? BettingOutcomeType { get; init; }

    /// <summary>
    /// Percentage of bets placed on a specific outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BetPercentage")]
    public int? BetPercentage { get; init; }

    /// <summary>
    /// Percent of Money on this Outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MoneyPercentage")]
    public int? MoneyPercentage { get; init; }

    /// <summary>
    /// The date and time when this betting split was first seen (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// When this split was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSeen")]
    public string? LastSeen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
