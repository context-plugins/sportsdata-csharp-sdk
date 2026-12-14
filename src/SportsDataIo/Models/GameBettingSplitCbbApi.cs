using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record GameBettingSplitCbbApi
{
    /// <summary>
    /// The unique ID of this game associate with relevant game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The season that this betting event occurs in. Note: season is a single year that the majority of the season occurs in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The day that the game is scheduled to be played in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeam")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the home team tied to this betting split
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeam")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// Shows the Market Types that have splits included for them in a given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarketSplits")]
    public IReadOnlyList<BettingMarketSplitCbbApi>? BettingMarketSplits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameBettingSplitCbbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameId.ValueEquals(other.GameId)
            && SeasonType.ValueEquals(other.SeasonType)
            && Season.ValueEquals(other.Season)
            && Day.ValueEquals(other.Day)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && BettingMarketSplits.ValueEquals(other.BettingMarketSplits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameId);
        hash.AddValue(SeasonType);
        hash.AddValue(Season);
        hash.AddValue(Day);
        hash.AddValue(AwayTeam);
        hash.AddValue(HomeTeam);
        hash.AddValue(BettingMarketSplits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
