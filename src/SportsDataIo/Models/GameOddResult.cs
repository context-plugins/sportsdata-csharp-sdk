using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameOddResult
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
    /// Unique ID of the score/game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// The timestamp of when these odds were first created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when these odds were last updated, based on US Eatern Time (EST/EDT). If these are the latest odds for this game, and they have not been updated within the last few minutes, then it indicates that there were problems connecting to the sportsbook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeMoneyLine")]
    public int? HomeMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayMoneyLine")]
    public int? AwayMoneyLine { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for a draw
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrawMoneyLine")]
    public int? DrawMoneyLine { get; init; }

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
    /// The sportsbook's total points scored (over/under) for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The sportsbook's payout for over the total points line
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
    /// The market type of this odd (ex: live, pregame, 1st-half, 1st-qtr, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddType")]
    public string? OddType { get; init; }

    /// <summary>
    /// The URL for sportsbook event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookUrl")]
    public string? SportsbookUrl { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// List of outcomes showing results of betting markets that were bet on for the given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddOutcomeResults")]
    public IReadOnlyList<GameOddOutcome>? GameOddOutcomeResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameOddResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameOddId.ValueEquals(other.GameOddId)
            && Sportsbook.ValueEquals(other.Sportsbook)
            && ScoreId.ValueEquals(other.ScoreId)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && HomeMoneyLine.ValueEquals(other.HomeMoneyLine)
            && AwayMoneyLine.ValueEquals(other.AwayMoneyLine)
            && DrawMoneyLine.ValueEquals(other.DrawMoneyLine)
            && HomePointSpread.ValueEquals(other.HomePointSpread)
            && AwayPointSpread.ValueEquals(other.AwayPointSpread)
            && HomePointSpreadPayout.ValueEquals(other.HomePointSpreadPayout)
            && AwayPointSpreadPayout.ValueEquals(other.AwayPointSpreadPayout)
            && OverUnder.ValueEquals(other.OverUnder)
            && OverPayout.ValueEquals(other.OverPayout)
            && UnderPayout.ValueEquals(other.UnderPayout)
            && SportsbookId.ValueEquals(other.SportsbookId)
            && OddType.ValueEquals(other.OddType)
            && SportsbookUrl.ValueEquals(other.SportsbookUrl)
            && GameId.ValueEquals(other.GameId)
            && GameOddOutcomeResults.ValueEquals(other.GameOddOutcomeResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameOddId);
        hash.AddValue(Sportsbook);
        hash.AddValue(ScoreId);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(HomeMoneyLine);
        hash.AddValue(AwayMoneyLine);
        hash.AddValue(DrawMoneyLine);
        hash.AddValue(HomePointSpread);
        hash.AddValue(AwayPointSpread);
        hash.AddValue(HomePointSpreadPayout);
        hash.AddValue(AwayPointSpreadPayout);
        hash.AddValue(OverUnder);
        hash.AddValue(OverPayout);
        hash.AddValue(UnderPayout);
        hash.AddValue(SportsbookId);
        hash.AddValue(OddType);
        hash.AddValue(SportsbookUrl);
        hash.AddValue(GameId);
        hash.AddValue(GameOddOutcomeResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
