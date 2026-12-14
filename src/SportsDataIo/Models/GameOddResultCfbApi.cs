using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameOddResultCfbApi
{
    /// <summary>
    /// Unique ID of this odd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddID")]
    public int? GameOddId { get; init; }

    /// <summary>
    /// The name of the sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sportsbook")]
    public string? Sportsbook { get; init; }

    /// <summary>
    /// The unique ID of this game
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
    /// The timestamp of when these odds were last updated, based on US Eastern Time (EST/EDT). If these are the latest odds for this game, and they have not been updated within the last few minutes, then it indicates that there were problems connecting to the sportsbook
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
    /// The sportsbook's total points line at game start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The sportsbook's payout for the over in the total points line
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
    /// The unique ID of the sportsbook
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
    /// The market type of the odd (ex: live; pregame; 1st-5th Inning; etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddType")]
    public string? OddType { get; init; }

    /// <summary>
    /// The list of outcomes under this Game Odd Record with results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameOddOutcomeResults")]
    public IReadOnlyList<GameOddOutcomeCfbApi>? GameOddOutcomeResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameOddResultCfbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameOddId.ValueEquals(other.GameOddId)
            && Sportsbook.ValueEquals(other.Sportsbook)
            && GameId.ValueEquals(other.GameId)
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
            && SportsbookUrl.ValueEquals(other.SportsbookUrl)
            && OddType.ValueEquals(other.OddType)
            && GameOddOutcomeResults.ValueEquals(other.GameOddOutcomeResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameOddId);
        hash.AddValue(Sportsbook);
        hash.AddValue(GameId);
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
        hash.AddValue(SportsbookUrl);
        hash.AddValue(OddType);
        hash.AddValue(GameOddOutcomeResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
