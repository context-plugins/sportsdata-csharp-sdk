using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingSplitCfbApi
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
    /// Name of Betting Outcome Type (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeType")]
    public string? BettingOutcomeType { get; init; }

    /// <summary>
    /// The percentage of the bets on this market taken by this type of bet
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BetPercentage")]
    public int? BetPercentage { get; init; }

    /// <summary>
    /// The percentage of the money placed in wagers on this market taken by this type of bet
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MoneyPercentage")]
    public int? MoneyPercentage { get; init; }

    /// <summary>
    /// The timestamp this set of values was first seen
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp this set of values was last seen (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSeen")]
    public string? LastSeen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
