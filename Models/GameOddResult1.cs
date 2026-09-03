using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameOddResult1
{
    /// <summary>
    /// The unique ID of this odd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddID")]
    public int? GameOddId { get; init; }

    /// <summary>
    /// Name of sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sportsbook")]
    public string? Sportsbook { get; init; }

    /// <summary>
    /// The unique ID of the game associated with this GameOdd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The timestamp of when these odds were first created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when these odds were last updated (US Eastern Time). If these are the latest odds for this game; and they have not been updated within the last few minutes; then it indicates that there were problems connecting to the sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The sportsbook's money line for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeMoneyLine")]
    public int? HomeMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's money line for the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayMoneyLine")]
    public int? AwayMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's point spread for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePointSpread")]
    public double? HomePointSpread { get; init; }

    /// <summary>
    /// The sportsbook's point spread for the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayPointSpread")]
    public double? AwayPointSpread { get; init; }

    /// <summary>
    /// The sportsbook's point spread payout for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePointSpreadPayout")]
    public int? HomePointSpreadPayout { get; init; }

    /// <summary>
    /// The sportsbook's point spread payout for the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayPointSpreadPayout")]
    public int? AwayPointSpreadPayout { get; init; }

    /// <summary>
    /// The sportsbook's total points scored over under for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The sportsbook's payout for the over
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverPayout")]
    public int? OverPayout { get; init; }

    /// <summary>
    /// The sportsbook's payout for the under
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnderPayout")]
    public int? UnderPayout { get; init; }

    /// <summary>
    /// Unique ID of the Sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookID")]
    public int? SportsbookId { get; init; }

    /// <summary>
    /// The URL for sportsbook event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookUrl")]
    public string? SportsbookUrl { get; init; }

    /// <summary>
    /// The market type of the odd (ex: live, pregame, 1st-half, 2nd-quarter)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddType")]
    public string? OddType { get; init; }

    /// <summary>
    /// List of outcomes showing results of betting markets that were bet on for the given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddOutcomeResults")]
    public IReadOnlyList<GameOddOutcome>? GameOddOutcomeResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
