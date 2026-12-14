using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StartingLineupsMlbApi
{
    /// <summary>
    /// The unique ID of the game tied to the StartingLineups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The MLB season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The day of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled; InProgress; Final; Suspended; Delayed; Postponed; Canceled; Forfeit; NotNecessary
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The unique ID of the home team tied to these StartingLineups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamID")]
    public int? HomeTeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the Home Team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeam")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// The unique TeamID of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamID")]
    public int? AwayTeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeam")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// Home team starting pitcher. Note: this is a probable pitcher until confirmed field = TRUE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeStartingPitcher")]
    public LineupStartingLineupsVariantTibzho? HomeStartingPitcher { get; init; }

    /// <summary>
    /// The batting lineup of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeBattingLineup")]
    public IReadOnlyList<LineupMlbApi>? HomeBattingLineup { get; init; }

    /// <summary>
    /// Away team starting pitcher. Note: this is a probable pitcher until confirmed field = TRUE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayStartingPitcher")]
    public LineupStartingLineups? AwayStartingPitcher { get; init; }

    /// <summary>
    /// Away team batting lineup for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayBattingLineup")]
    public IReadOnlyList<LineupMlbApi>? AwayBattingLineup { get; init; }

    /// <summary>
    /// Indicates whether the home team will use an Opener as the starting pitcher. NOTE: An opener is a pitcher (typically a relief pitcher) that is only scheduled to pitch the first 1-3 innings of the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamOpener")]
    public bool? HomeTeamOpener { get; init; }

    /// <summary>
    /// Indicates whether the away team will use an Opener as the starting pitcher. NOTE: An opener is a pitcher (typically a relief pitcher) that is only scheduled to pitch the first 1-3 innings of the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamOpener")]
    public bool? AwayTeamOpener { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartingLineupsMlbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameId.ValueEquals(other.GameId)
            && Season.ValueEquals(other.Season)
            && SeasonType.ValueEquals(other.SeasonType)
            && Day.ValueEquals(other.Day)
            && DateTime.ValueEquals(other.DateTime)
            && Status.ValueEquals(other.Status)
            && HomeTeamId.ValueEquals(other.HomeTeamId)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeamId.ValueEquals(other.AwayTeamId)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && HomeStartingPitcher.ValueEquals(other.HomeStartingPitcher)
            && HomeBattingLineup.ValueEquals(other.HomeBattingLineup)
            && AwayStartingPitcher.ValueEquals(other.AwayStartingPitcher)
            && AwayBattingLineup.ValueEquals(other.AwayBattingLineup)
            && HomeTeamOpener.ValueEquals(other.HomeTeamOpener)
            && AwayTeamOpener.ValueEquals(other.AwayTeamOpener)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameId);
        hash.AddValue(Season);
        hash.AddValue(SeasonType);
        hash.AddValue(Day);
        hash.AddValue(DateTime);
        hash.AddValue(Status);
        hash.AddValue(HomeTeamId);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeamId);
        hash.AddValue(AwayTeam);
        hash.AddValue(HomeStartingPitcher);
        hash.AddValue(HomeBattingLineup);
        hash.AddValue(AwayStartingPitcher);
        hash.AddValue(AwayBattingLineup);
        hash.AddValue(HomeTeamOpener);
        hash.AddValue(AwayTeamOpener);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
