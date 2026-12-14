using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerRound
{
    /// <summary>
    /// The unique ID of this golfer/round combination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerRoundID")]
    public int? PlayerRoundId { get; init; }

    /// <summary>
    /// The unique ID of this player/tournament combination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentID")]
    public int? PlayerTournamentId { get; init; }

    /// <summary>
    /// The number of the round associated with these stats
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// The date that this round is being played on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The par of the course this round is played on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Par")]
    public int? Par { get; init; }

    /// <summary>
    /// The total strokes this golfer has for this round in the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    /// <summary>
    /// Indicates whether the player shot bogey-free during this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BogeyFree")]
    public bool? BogeyFree { get; init; }

    /// <summary>
    /// Indicates whether the player got a streak of three birdies (or better) on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludesStreakOfThreeBirdiesOrBetter")]
    public bool? IncludesStreakOfThreeBirdiesOrBetter { get; init; }

    /// <summary>
    /// Total number of double eagles shot by this player on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleEagles")]
    public int? DoubleEagles { get; init; }

    /// <summary>
    /// Total eagles scored by the golfer in this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Eagles")]
    public int? Eagles { get; init; }

    /// <summary>
    /// Total birdies scored by the golfer for this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Birdies")]
    public int? Birdies { get; init; }

    /// <summary>
    /// Total pars scored by the player in this round of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pars")]
    public int? Pars { get; init; }

    /// <summary>
    /// Total bogeys scored by the golfer for this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bogeys")]
    public int? Bogeys { get; init; }

    /// <summary>
    /// Total double bogeys scored by the golfer in this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleBogeys")]
    public int? DoubleBogeys { get; init; }

    /// <summary>
    /// Total holes the golfer scored worse than a double bogey for the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorseThanDoubleBogey")]
    public int? WorseThanDoubleBogey { get; init; }

    /// <summary>
    /// Total holes-in-one scored by the golfer in this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoleInOnes")]
    public int? HoleInOnes { get; init; }

    /// <summary>
    /// Total triple bogeys this golfer scored for the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TripleBogeys")]
    public int? TripleBogeys { get; init; }

    /// <summary>
    /// Total holes the golfer scored worse than a triple bogey for the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorseThanTripleBogey")]
    public int? WorseThanTripleBogey { get; init; }

    /// <summary>
    /// The hole-by-hole results for this player in this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Holes")]
    public IReadOnlyList<PlayerHole>? Holes { get; init; }

    /// <summary>
    /// The longest streak of birdies (or better) by the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LongestBirdieOrBetterStreak")]
    public double? LongestBirdieOrBetterStreak { get; init; }

    /// <summary>
    /// The sum of all back to back birdies (or better) by the golfer in this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsecutiveBirdieOrBetterCount")]
    public double? ConsecutiveBirdieOrBetterCount { get; init; }

    /// <summary>
    /// Total bounce back holes by the golfer for this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BounceBackCount")]
    public double? BounceBackCount { get; init; }

    /// <summary>
    /// Indicates whether the player shot a streak of four birdies or better on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludesStreakOfFourBirdiesOrBetter")]
    public bool? IncludesStreakOfFourBirdiesOrBetter { get; init; }

    /// <summary>
    /// Indicates whether the player shot a streak of five birdies or better on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludesStreakOfFiveBirdiesOrBetter")]
    public bool? IncludesStreakOfFiveBirdiesOrBetter { get; init; }

    /// <summary>
    /// Indicates whether the player shot a streak of five (or more) birdies or better on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludesFiveOrMoreBirdiesOrBetter")]
    public bool? IncludesFiveOrMoreBirdiesOrBetter { get; init; }

    /// <summary>
    /// Indicates whether the player shot a six of five birdies or better on this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludesStreakOfSixBirdiesOrBetter")]
    public bool? IncludesStreakOfSixBirdiesOrBetter { get; init; }

    /// <summary>
    /// The time that this golfer tees off for the upcoming round (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeeTime")]
    public string? TeeTime { get; init; }

    /// <summary>
    /// Indicates whether the player started with the back nine holes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackNineStart")]
    public bool? BackNineStart { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayerRound? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayerRoundId.ValueEquals(other.PlayerRoundId)
            && PlayerTournamentId.ValueEquals(other.PlayerTournamentId)
            && Number.ValueEquals(other.Number)
            && Day.ValueEquals(other.Day)
            && Par.ValueEquals(other.Par)
            && Score.ValueEquals(other.Score)
            && BogeyFree.ValueEquals(other.BogeyFree)
            && IncludesStreakOfThreeBirdiesOrBetter.ValueEquals(other.IncludesStreakOfThreeBirdiesOrBetter)
            && DoubleEagles.ValueEquals(other.DoubleEagles)
            && Eagles.ValueEquals(other.Eagles)
            && Birdies.ValueEquals(other.Birdies)
            && Pars.ValueEquals(other.Pars)
            && Bogeys.ValueEquals(other.Bogeys)
            && DoubleBogeys.ValueEquals(other.DoubleBogeys)
            && WorseThanDoubleBogey.ValueEquals(other.WorseThanDoubleBogey)
            && HoleInOnes.ValueEquals(other.HoleInOnes)
            && TripleBogeys.ValueEquals(other.TripleBogeys)
            && WorseThanTripleBogey.ValueEquals(other.WorseThanTripleBogey)
            && Holes.ValueEquals(other.Holes)
            && LongestBirdieOrBetterStreak.ValueEquals(other.LongestBirdieOrBetterStreak)
            && ConsecutiveBirdieOrBetterCount.ValueEquals(other.ConsecutiveBirdieOrBetterCount)
            && BounceBackCount.ValueEquals(other.BounceBackCount)
            && IncludesStreakOfFourBirdiesOrBetter.ValueEquals(other.IncludesStreakOfFourBirdiesOrBetter)
            && IncludesStreakOfFiveBirdiesOrBetter.ValueEquals(other.IncludesStreakOfFiveBirdiesOrBetter)
            && IncludesFiveOrMoreBirdiesOrBetter.ValueEquals(other.IncludesFiveOrMoreBirdiesOrBetter)
            && IncludesStreakOfSixBirdiesOrBetter.ValueEquals(other.IncludesStreakOfSixBirdiesOrBetter)
            && TeeTime.ValueEquals(other.TeeTime)
            && BackNineStart.ValueEquals(other.BackNineStart)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayerRoundId);
        hash.AddValue(PlayerTournamentId);
        hash.AddValue(Number);
        hash.AddValue(Day);
        hash.AddValue(Par);
        hash.AddValue(Score);
        hash.AddValue(BogeyFree);
        hash.AddValue(IncludesStreakOfThreeBirdiesOrBetter);
        hash.AddValue(DoubleEagles);
        hash.AddValue(Eagles);
        hash.AddValue(Birdies);
        hash.AddValue(Pars);
        hash.AddValue(Bogeys);
        hash.AddValue(DoubleBogeys);
        hash.AddValue(WorseThanDoubleBogey);
        hash.AddValue(HoleInOnes);
        hash.AddValue(TripleBogeys);
        hash.AddValue(WorseThanTripleBogey);
        hash.AddValue(Holes);
        hash.AddValue(LongestBirdieOrBetterStreak);
        hash.AddValue(ConsecutiveBirdieOrBetterCount);
        hash.AddValue(BounceBackCount);
        hash.AddValue(IncludesStreakOfFourBirdiesOrBetter);
        hash.AddValue(IncludesStreakOfFiveBirdiesOrBetter);
        hash.AddValue(IncludesFiveOrMoreBirdiesOrBetter);
        hash.AddValue(IncludesStreakOfSixBirdiesOrBetter);
        hash.AddValue(TeeTime);
        hash.AddValue(BackNineStart);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
