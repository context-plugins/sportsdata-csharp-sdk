using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerTournamentProjection
{
    /// <summary>
    /// The unique ID of this player/tournament combination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentID")]
    public int? PlayerTournamentId { get; init; }

    /// <summary>
    /// The unique ID of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The unique ID of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The full name of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The rank of this golfer in the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rank")]
    public int? Rank { get; init; }

    /// <summary>
    /// The country where this golfer is from
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The total score of the golfer for this tournament as compared to par
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public double? TotalScore { get; init; }

    /// <summary>
    /// The total strokes this golfer has for this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalStrokes")]
    public double? TotalStrokes { get; init; }

    /// <summary>
    /// The current hole of this golfer for the current round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalThrough")]
    public int? TotalThrough { get; init; }

    /// <summary>
    /// Total money earned by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Earnings")]
    public double? Earnings { get; init; }

    /// <summary>
    /// Total FedEx points scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FedExPoints")]
    public int? FedExPoints { get; init; }

    /// <summary>
    /// Total fantasy points scored by the golfer in the tournament using the default SportsDataIO scoring system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Total fantasy points scored by the golfer in the tournament using DraftKings' scoring system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// The golfer's salary for DraftKings daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsSalary")]
    public int? DraftKingsSalary { get; init; }

    /// <summary>
    /// Total double eagles scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleEagles")]
    public double? DoubleEagles { get; init; }

    /// <summary>
    /// Total eagles scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Eagles")]
    public double? Eagles { get; init; }

    /// <summary>
    /// Total birdies scored by the golfer for this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Birdies")]
    public double? Birdies { get; init; }

    /// <summary>
    /// Total pars scored by the player in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pars")]
    public double? Pars { get; init; }

    /// <summary>
    /// Total bogeys scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bogeys")]
    public double? Bogeys { get; init; }

    /// <summary>
    /// Total double bogeys scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleBogeys")]
    public double? DoubleBogeys { get; init; }

    /// <summary>
    /// Total holes the golfer scored worse than a double bogey for the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorseThanDoubleBogey")]
    public double? WorseThanDoubleBogey { get; init; }

    /// <summary>
    /// Total holes-in-one scored by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoleInOnes")]
    public double? HoleInOnes { get; init; }

    /// <summary>
    /// Total streaks of three birdies (or better) this golfer scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreaksOfThreeBirdiesOrBetter")]
    public double? StreaksOfThreeBirdiesOrBetter { get; init; }

    /// <summary>
    /// Total bogey-free rounds by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BogeyFreeRounds")]
    public double? BogeyFreeRounds { get; init; }

    /// <summary>
    /// Total rounds this golfer finished scoring under 70 strokes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundsUnderSeventy")]
    public double? RoundsUnderSeventy { get; init; }

    /// <summary>
    /// Total triple bogeys this golfer scored for the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TripleBogeys")]
    public double? TripleBogeys { get; init; }

    /// <summary>
    /// Total holes the golfer scored worse than a triple bogey for the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorseThanTripleBogey")]
    public double? WorseThanTripleBogey { get; init; }

    /// <summary>
    /// The time that this golfer tees off for the upcoming round (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeeTime")]
    public string? TeeTime { get; init; }

    /// <summary>
    /// Indicates whether this golfer made the cut. This field defaults to 1 at tournament start, then flips to 0 once a golfer has been cut
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MadeCut")]
    public double? MadeCut { get; init; }

    /// <summary>
    /// Indicates whether this golfer won the tournament. Note: For tournament projections; this value will be a decimal between 0 and 1 of the likelihood that the golfer wins the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Win")]
    public double? Win { get; init; }

    /// <summary>
    /// Indicates whether a golfer is not playing in this tournament. Note: If golfer is not playing; this will be out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentStatus")]
    public string? TournamentStatus { get; init; }

    /// <summary>
    /// Indicates if a golfer is in the regular playing field or if they are an alternate for this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAlternate")]
    public bool? IsAlternate { get; init; }

    /// <summary>
    /// The golfer's salary for FanDuel daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelSalary")]
    public int? FanDuelSalary { get; init; }

    /// <summary>
    /// The golfer's salary for FantasyDraft's daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftSalary")]
    public int? FantasyDraftSalary { get; init; }

    /// <summary>
    /// Indicates whether this golfer made the cut but did not finish the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MadeCutDidNotFinish")]
    public bool? MadeCutDidNotFinish { get; init; }

    /// <summary>
    /// The details of the rounds this golfer played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rounds")]
    public IReadOnlyList<PlayerRound>? Rounds { get; init; }

    /// <summary>
    /// Odds to win the tournament displayed as a decimal (assumed over 1; ex. 9/2 = 4.5). This is the payout from the sports book for each dollar wagered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddsToWin")]
    public double? OddsToWin { get; init; }

    /// <summary>
    /// Odds to win the tournament displayed as text (ex. 9/2). This is the payout from the sports book for each dollar wagered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddsToWinDescription")]
    public string? OddsToWinDescription { get; init; }

    /// <summary>
    /// Total fantasy points scored by the golfer in the tournament using FanDuel's scoring system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total fantasy points scored by the golfer in the tournament using FantasyDraft's scoring system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// Total streaks of four birdies (or better) this golfer scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreaksOfFourBirdiesOrBetter")]
    public double? StreaksOfFourBirdiesOrBetter { get; init; }

    /// <summary>
    /// Total streaks of five birdies (or better) this golfer scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreaksOfFiveBirdiesOrBetter")]
    public double? StreaksOfFiveBirdiesOrBetter { get; init; }

    /// <summary>
    /// The sum of all back to back birdies (or better) by the golfer in this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsecutiveBirdieOrBetterCount")]
    public double? ConsecutiveBirdieOrBetterCount { get; init; }

    /// <summary>
    /// The total bounce back holes for the golfer across all rounds of the tournament. Note: a bounce back hole is an under par hole following an over par hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BounceBackCount")]
    public double? BounceBackCount { get; init; }

    /// <summary>
    /// Total rounds that the golfer scored five or more birdies or better
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundsWithFiveOrMoreBirdiesOrBetter")]
    public double? RoundsWithFiveOrMoreBirdiesOrBetter { get; init; }

    /// <summary>
    /// Indicates whether the player has withdrawn from the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWithdrawn")]
    public bool? IsWithdrawn { get; init; }

    /// <summary>
    /// Total fantasy points scored by the golfer in the tournament using Yahoo's scoring system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// Total streaks of six birdies (or better) this golfer scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreaksOfSixBirdiesOrBetter")]
    public double? StreaksOfSixBirdiesOrBetter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayerTournamentProjection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayerTournamentId.ValueEquals(other.PlayerTournamentId)
            && PlayerId.ValueEquals(other.PlayerId)
            && TournamentId.ValueEquals(other.TournamentId)
            && Name.ValueEquals(other.Name)
            && Rank.ValueEquals(other.Rank)
            && Country.ValueEquals(other.Country)
            && TotalScore.ValueEquals(other.TotalScore)
            && TotalStrokes.ValueEquals(other.TotalStrokes)
            && TotalThrough.ValueEquals(other.TotalThrough)
            && Earnings.ValueEquals(other.Earnings)
            && FedExPoints.ValueEquals(other.FedExPoints)
            && FantasyPoints.ValueEquals(other.FantasyPoints)
            && FantasyPointsDraftKings.ValueEquals(other.FantasyPointsDraftKings)
            && DraftKingsSalary.ValueEquals(other.DraftKingsSalary)
            && DoubleEagles.ValueEquals(other.DoubleEagles)
            && Eagles.ValueEquals(other.Eagles)
            && Birdies.ValueEquals(other.Birdies)
            && Pars.ValueEquals(other.Pars)
            && Bogeys.ValueEquals(other.Bogeys)
            && DoubleBogeys.ValueEquals(other.DoubleBogeys)
            && WorseThanDoubleBogey.ValueEquals(other.WorseThanDoubleBogey)
            && HoleInOnes.ValueEquals(other.HoleInOnes)
            && StreaksOfThreeBirdiesOrBetter.ValueEquals(other.StreaksOfThreeBirdiesOrBetter)
            && BogeyFreeRounds.ValueEquals(other.BogeyFreeRounds)
            && RoundsUnderSeventy.ValueEquals(other.RoundsUnderSeventy)
            && TripleBogeys.ValueEquals(other.TripleBogeys)
            && WorseThanTripleBogey.ValueEquals(other.WorseThanTripleBogey)
            && TeeTime.ValueEquals(other.TeeTime)
            && MadeCut.ValueEquals(other.MadeCut)
            && Win.ValueEquals(other.Win)
            && TournamentStatus.ValueEquals(other.TournamentStatus)
            && IsAlternate.ValueEquals(other.IsAlternate)
            && FanDuelSalary.ValueEquals(other.FanDuelSalary)
            && FantasyDraftSalary.ValueEquals(other.FantasyDraftSalary)
            && MadeCutDidNotFinish.ValueEquals(other.MadeCutDidNotFinish)
            && Rounds.ValueEquals(other.Rounds)
            && OddsToWin.ValueEquals(other.OddsToWin)
            && OddsToWinDescription.ValueEquals(other.OddsToWinDescription)
            && FantasyPointsFanDuel.ValueEquals(other.FantasyPointsFanDuel)
            && FantasyPointsFantasyDraft.ValueEquals(other.FantasyPointsFantasyDraft)
            && StreaksOfFourBirdiesOrBetter.ValueEquals(other.StreaksOfFourBirdiesOrBetter)
            && StreaksOfFiveBirdiesOrBetter.ValueEquals(other.StreaksOfFiveBirdiesOrBetter)
            && ConsecutiveBirdieOrBetterCount.ValueEquals(other.ConsecutiveBirdieOrBetterCount)
            && BounceBackCount.ValueEquals(other.BounceBackCount)
            && RoundsWithFiveOrMoreBirdiesOrBetter.ValueEquals(other.RoundsWithFiveOrMoreBirdiesOrBetter)
            && IsWithdrawn.ValueEquals(other.IsWithdrawn)
            && FantasyPointsYahoo.ValueEquals(other.FantasyPointsYahoo)
            && StreaksOfSixBirdiesOrBetter.ValueEquals(other.StreaksOfSixBirdiesOrBetter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayerTournamentId);
        hash.AddValue(PlayerId);
        hash.AddValue(TournamentId);
        hash.AddValue(Name);
        hash.AddValue(Rank);
        hash.AddValue(Country);
        hash.AddValue(TotalScore);
        hash.AddValue(TotalStrokes);
        hash.AddValue(TotalThrough);
        hash.AddValue(Earnings);
        hash.AddValue(FedExPoints);
        hash.AddValue(FantasyPoints);
        hash.AddValue(FantasyPointsDraftKings);
        hash.AddValue(DraftKingsSalary);
        hash.AddValue(DoubleEagles);
        hash.AddValue(Eagles);
        hash.AddValue(Birdies);
        hash.AddValue(Pars);
        hash.AddValue(Bogeys);
        hash.AddValue(DoubleBogeys);
        hash.AddValue(WorseThanDoubleBogey);
        hash.AddValue(HoleInOnes);
        hash.AddValue(StreaksOfThreeBirdiesOrBetter);
        hash.AddValue(BogeyFreeRounds);
        hash.AddValue(RoundsUnderSeventy);
        hash.AddValue(TripleBogeys);
        hash.AddValue(WorseThanTripleBogey);
        hash.AddValue(TeeTime);
        hash.AddValue(MadeCut);
        hash.AddValue(Win);
        hash.AddValue(TournamentStatus);
        hash.AddValue(IsAlternate);
        hash.AddValue(FanDuelSalary);
        hash.AddValue(FantasyDraftSalary);
        hash.AddValue(MadeCutDidNotFinish);
        hash.AddValue(Rounds);
        hash.AddValue(OddsToWin);
        hash.AddValue(OddsToWinDescription);
        hash.AddValue(FantasyPointsFanDuel);
        hash.AddValue(FantasyPointsFantasyDraft);
        hash.AddValue(StreaksOfFourBirdiesOrBetter);
        hash.AddValue(StreaksOfFiveBirdiesOrBetter);
        hash.AddValue(ConsecutiveBirdieOrBetterCount);
        hash.AddValue(BounceBackCount);
        hash.AddValue(RoundsWithFiveOrMoreBirdiesOrBetter);
        hash.AddValue(IsWithdrawn);
        hash.AddValue(FantasyPointsYahoo);
        hash.AddValue(StreaksOfSixBirdiesOrBetter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
