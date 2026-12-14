using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record ConsensusOutcome
{
    /// <summary>
    /// The number of sportsbooks odds that went into creating this consensus outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfSportsbooks")]
    public int? NumberOfSportsbooks { get; init; }

    /// <summary>
    /// The unique ID associated with the betting outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeID")]
    public int? BettingOutcomeId { get; init; }

    /// <summary>
    /// The unique ID associated with the betting market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketID")]
    public int? BettingMarketId { get; init; }

    /// <summary>
    /// Name of sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsBook")]
    public SportsbookVariantBuopci? SportsBook { get; init; }

    /// <summary>
    /// The unique ID associated with this BettingOutcomeType
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeTypeID")]
    public int? BettingOutcomeTypeId { get; init; }

    /// <summary>
    /// The name of BettingOutcomeType (e.g. Home; Away; Under; Over)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingOutcomeType")]
    public string? BettingOutcomeType { get; init; }

    /// <summary>
    /// The payout of the bet, shown in American odds format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayoutAmerican")]
    public int? PayoutAmerican { get; init; }

    /// <summary>
    /// The payout of the bet, shown in decimal odds format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayoutDecimal")]
    public double? PayoutDecimal { get; init; }

    /// <summary>
    /// The number associated with the outcome (spread, total, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public double? Value { get; init; }

    /// <summary>
    /// This field is sourced from the related sportsbook and is shown as is; consider it as free-text that can take any form. If a BettingOutcome has the PlayerId or TeamId field set; you should use the respective Player or Team record to perform actions like displaying a player's name. Note: if a BettingMarket has PlayerId or TeamId set; all the child BettingOutcomes will have the field set as well
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Participant")]
    public string? Participant { get; init; }

    /// <summary>
    /// Indicates whether a BettingOutcome is available for betting or not (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAvailable")]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// Indicates whether this is an alternate value or the core value (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAlternate")]
    public bool? IsAlternate { get; init; }

    /// <summary>
    /// The date and time when this betting outcome was created in US Eastern Time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The date and time of the last update made to this betting outcome (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The timestamp of when these odds were first made unavailable to be bet on any further (In US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unlisted")]
    public string? Unlisted { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO tied this outcome (if applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO tied to this betting outcome. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// A globally unique ID for this team tied to this outcome. This value is guaranteed to be unique across all sports/leagues (where applicable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The URL for sportsbook event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookUrl")]
    public string? SportsbookUrl { get; init; }

    /// <summary>
    /// Was this outcome created after the start time of the game (only applies when the betting event is of type game; true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsInPlay")]
    public bool? IsInPlay { get; init; }

    /// <summary>
    /// The market id on the given sportsbook when available for deep links
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookMarketID")]
    public string? SportsbookMarketId { get; init; }

    /// <summary>
    /// The outcome id on the given sportsbook when available for deep links
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookOutcomeID")]
    public string? SportsbookOutcomeId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
