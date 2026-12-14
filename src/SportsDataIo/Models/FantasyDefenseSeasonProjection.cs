using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FantasyDefenseSeasonProjection
{
    /// <summary>
    /// The type of season that this team corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL regular season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// Total points allowed by the team during the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAllowed")]
    public double? PointsAllowed { get; init; }

    /// <summary>
    /// Total defensive and special teams touchdowns scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TouchdownsScored")]
    public double? TouchdownsScored { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public double? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public double? AssistedTackles { get; init; }

    /// <summary>
    /// Total defensive sacks by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total defensive sack yards by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public double? SackYards { get; init; }

    /// <summary>
    /// Total passes defended by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public double? PassesDefended { get; init; }

    /// <summary>
    /// Total fumbles forced on defense by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public double? FumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public double? FumblesRecovered { get; init; }

    /// <summary>
    /// Total fumble return yards by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public double? FumbleReturnYards { get; init; }

    /// <summary>
    /// Total fumble return touchdowns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public double? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interceptions by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public double? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total defensive interception return touchdowns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public double? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks by the team in the season. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKicks")]
    public double? BlockedKicks { get; init; }

    /// <summary>
    /// Total defensive safeties scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public double? Safeties { get; init; }

    /// <summary>
    /// Total punt returns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public double? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public double? PuntReturnYards { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public double? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// The longest punt return by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public double? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff returns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public double? KickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public double? KickReturnYards { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public double? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public double? KickReturnLong { get; init; }

    /// <summary>
    /// Total blocked kick recovery return touchdowns for the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public double? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the team in the season. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public double? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing offensive players in the season. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsAllowed")]
    public double? FantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing quarterbacks by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackFantasyPointsAllowed")]
    public double? QuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total fantasy points allowed to opposing running backs by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunningbackFantasyPointsAllowed")]
    public double? RunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing wide receivers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WideReceiverFantasyPointsAllowed")]
    public double? WideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing tight ends by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TightEndFantasyPointsAllowed")]
    public double? TightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opponent kickers by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickerFantasyPointsAllowed")]
    public double? KickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// The total number of games played by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public int? Games { get; init; }

    /// <summary>
    /// Total blocked kick recovery return yards for the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public double? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total field goal return yards by the team in the season. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public double? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the team in the season. Note: This is a defensive stat that includes sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHits")]
    public double? QuarterbackHits { get; init; }

    /// <summary>
    /// Total tackles for loss by the team in the season. Note: these are tackles behind the line of scrimmage for loss of yards (including sacks)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public double? TacklesForLoss { get; init; }

    /// <summary>
    /// Total defensive touchdowns scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTouchdowns")]
    public double? DefensiveTouchdowns { get; init; }

    /// <summary>
    /// Total special teams touchdowns scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTouchdowns")]
    public double? SpecialTeamsTouchdowns { get; init; }

    /// <summary>
    /// Fantasy points scored based on basic fantasy scoring system by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Temperature at game start (Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Temperature")]
    public int? Temperature { get; init; }

    /// <summary>
    /// The humidity percentage at the start of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Humidity")]
    public int? Humidity { get; init; }

    /// <summary>
    /// The wind speed at the start of the game (in MPH)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WindSpeed")]
    public int? WindSpeed { get; init; }

    /// <summary>
    /// Total third down attempts against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownAttempts")]
    public double? ThirdDownAttempts { get; init; }

    /// <summary>
    /// Total third down conversions against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownConversions")]
    public double? ThirdDownConversions { get; init; }

    /// <summary>
    /// Opponent's fourth down attempts against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownAttempts")]
    public double? FourthDownAttempts { get; init; }

    /// <summary>
    /// Opponent's fourth down conversions against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownConversions")]
    public double? FourthDownConversions { get; init; }

    /// <summary>
    /// Total number of points allowed by the team in the season to the opposing offense and special teams. Note: This field excludes points scored by the opponent's defense
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAllowedByDefenseSpecialTeams")]
    public double? PointsAllowedByDefenseSpecialTeams { get; init; }

    /// <summary>
    /// Player's dollar value in a $200 salary cap auction draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuctionValue")]
    public double? AuctionValue { get; init; }

    /// <summary>
    /// Player's dollar value in a $200 salary cap PPR auction draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuctionValuePPR")]
    public double? AuctionValuePpr { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public double? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Fantasy points based on FanDuel's scoring system by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Fantasy points based on DraftKings' scoring system by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Offensive yards allowed by the team's defense in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveYardsAllowed")]
    public double? OffensiveYardsAllowed { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO for use when combining with player feeds. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// Fantasy points based on Yahoo's daily fantasy scoring system by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// The average draft position of the team's fantasy defense (DST) in re-draft leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition")]
    public double? AverageDraftPosition { get; init; }

    /// <summary>
    /// The average draft position of the team (DST) in Points Per Reception (PPR) leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionPPR")]
    public double? AverageDraftPositionPpr { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed to opposing offensive players in the season. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelFantasyPointsAllowed")]
    public double? FanDuelFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing quarterbacks in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelQuarterbackFantasyPointsAllowed")]
    public double? FanDuelQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing running backs in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelRunningbackFantasyPointsAllowed")]
    public double? FanDuelRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing wide receivers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelWideReceiverFantasyPointsAllowed")]
    public double? FanDuelWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing tight ends in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelTightEndFantasyPointsAllowed")]
    public double? FanDuelTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing kickers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelKickerFantasyPointsAllowed")]
    public double? FanDuelKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed to opposing offensive players in the season. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsFantasyPointsAllowed")]
    public double? DraftKingsFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent quarterbacks in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsQuarterbackFantasyPointsAllowed")]
    public double? DraftKingsQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent running backs in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsRunningbackFantasyPointsAllowed")]
    public double? DraftKingsRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent wide receivers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsWideReceiverFantasyPointsAllowed")]
    public double? DraftKingsWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent tight ends in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsTightEndFantasyPointsAllowed")]
    public double? DraftKingsTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent kickers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsKickerFantasyPointsAllowed")]
    public double? DraftKingsKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing offensive players by the team in the season. Note: Offensive players include: QB, RB, WR, &amp; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooFantasyPointsAllowed")]
    public double? YahooFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing quarterbacks by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooQuarterbackFantasyPointsAllowed")]
    public double? YahooQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing running backs by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooRunningbackFantasyPointsAllowed")]
    public double? YahooRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing wide receivers by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooWideReceiverFantasyPointsAllowed")]
    public double? YahooWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing tight ends by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooTightEndFantasyPointsAllowed")]
    public double? YahooTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing kickers by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooKickerFantasyPointsAllowed")]
    public double? YahooKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points based on FanDraft's scoring system by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed to opposing offensive players in the season. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftFantasyPointsAllowed")]
    public double? FantasyDraftFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing quarterbacks in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftQuarterbackFantasyPointsAllowed")]
    public double? FantasyDraftQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing running backs in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftRunningbackFantasyPointsAllowed")]
    public double? FantasyDraftRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing wide receivers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftWideReceiverFantasyPointsAllowed")]
    public double? FantasyDraftWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing tight ends in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftTightEndFantasyPointsAllowed")]
    public double? FantasyDraftTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing kickers in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftKickerFantasyPointsAllowed")]
    public double? FantasyDraftKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// The details of the scoring plays this team DST recorded in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringDetails")]
    public IReadOnlyList<ScoringDetail>? ScoringDetails { get; init; }

    /// <summary>
    /// The average draft position of this team (DST) in dynasty drafts leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionDynasty")]
    public double? AverageDraftPositionDynasty { get; init; }

    /// <summary>
    /// The average draft position of the team (DST) in 2 Quarterback leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition2QB")]
    public double? AverageDraftPosition2Qb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FantasyDefenseSeasonProjection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SeasonType.ValueEquals(other.SeasonType)
            && Season.ValueEquals(other.Season)
            && Team.ValueEquals(other.Team)
            && PointsAllowed.ValueEquals(other.PointsAllowed)
            && TouchdownsScored.ValueEquals(other.TouchdownsScored)
            && SoloTackles.ValueEquals(other.SoloTackles)
            && AssistedTackles.ValueEquals(other.AssistedTackles)
            && Sacks.ValueEquals(other.Sacks)
            && SackYards.ValueEquals(other.SackYards)
            && PassesDefended.ValueEquals(other.PassesDefended)
            && FumblesForced.ValueEquals(other.FumblesForced)
            && FumblesRecovered.ValueEquals(other.FumblesRecovered)
            && FumbleReturnYards.ValueEquals(other.FumbleReturnYards)
            && FumbleReturnTouchdowns.ValueEquals(other.FumbleReturnTouchdowns)
            && Interceptions.ValueEquals(other.Interceptions)
            && InterceptionReturnYards.ValueEquals(other.InterceptionReturnYards)
            && InterceptionReturnTouchdowns.ValueEquals(other.InterceptionReturnTouchdowns)
            && BlockedKicks.ValueEquals(other.BlockedKicks)
            && Safeties.ValueEquals(other.Safeties)
            && PuntReturns.ValueEquals(other.PuntReturns)
            && PuntReturnYards.ValueEquals(other.PuntReturnYards)
            && PuntReturnTouchdowns.ValueEquals(other.PuntReturnTouchdowns)
            && PuntReturnLong.ValueEquals(other.PuntReturnLong)
            && KickReturns.ValueEquals(other.KickReturns)
            && KickReturnYards.ValueEquals(other.KickReturnYards)
            && KickReturnTouchdowns.ValueEquals(other.KickReturnTouchdowns)
            && KickReturnLong.ValueEquals(other.KickReturnLong)
            && BlockedKickReturnTouchdowns.ValueEquals(other.BlockedKickReturnTouchdowns)
            && FieldGoalReturnTouchdowns.ValueEquals(other.FieldGoalReturnTouchdowns)
            && FantasyPointsAllowed.ValueEquals(other.FantasyPointsAllowed)
            && QuarterbackFantasyPointsAllowed.ValueEquals(other.QuarterbackFantasyPointsAllowed)
            && RunningbackFantasyPointsAllowed.ValueEquals(other.RunningbackFantasyPointsAllowed)
            && WideReceiverFantasyPointsAllowed.ValueEquals(other.WideReceiverFantasyPointsAllowed)
            && TightEndFantasyPointsAllowed.ValueEquals(other.TightEndFantasyPointsAllowed)
            && KickerFantasyPointsAllowed.ValueEquals(other.KickerFantasyPointsAllowed)
            && Games.ValueEquals(other.Games)
            && BlockedKickReturnYards.ValueEquals(other.BlockedKickReturnYards)
            && FieldGoalReturnYards.ValueEquals(other.FieldGoalReturnYards)
            && QuarterbackHits.ValueEquals(other.QuarterbackHits)
            && TacklesForLoss.ValueEquals(other.TacklesForLoss)
            && DefensiveTouchdowns.ValueEquals(other.DefensiveTouchdowns)
            && SpecialTeamsTouchdowns.ValueEquals(other.SpecialTeamsTouchdowns)
            && FantasyPoints.ValueEquals(other.FantasyPoints)
            && Temperature.ValueEquals(other.Temperature)
            && Humidity.ValueEquals(other.Humidity)
            && WindSpeed.ValueEquals(other.WindSpeed)
            && ThirdDownAttempts.ValueEquals(other.ThirdDownAttempts)
            && ThirdDownConversions.ValueEquals(other.ThirdDownConversions)
            && FourthDownAttempts.ValueEquals(other.FourthDownAttempts)
            && FourthDownConversions.ValueEquals(other.FourthDownConversions)
            && PointsAllowedByDefenseSpecialTeams.ValueEquals(other.PointsAllowedByDefenseSpecialTeams)
            && AuctionValue.ValueEquals(other.AuctionValue)
            && AuctionValuePpr.ValueEquals(other.AuctionValuePpr)
            && TwoPointConversionReturns.ValueEquals(other.TwoPointConversionReturns)
            && FantasyPointsFanDuel.ValueEquals(other.FantasyPointsFanDuel)
            && FantasyPointsDraftKings.ValueEquals(other.FantasyPointsDraftKings)
            && OffensiveYardsAllowed.ValueEquals(other.OffensiveYardsAllowed)
            && PlayerId.ValueEquals(other.PlayerId)
            && FantasyPointsYahoo.ValueEquals(other.FantasyPointsYahoo)
            && AverageDraftPosition.ValueEquals(other.AverageDraftPosition)
            && AverageDraftPositionPpr.ValueEquals(other.AverageDraftPositionPpr)
            && TeamId.ValueEquals(other.TeamId)
            && GlobalTeamId.ValueEquals(other.GlobalTeamId)
            && FanDuelFantasyPointsAllowed.ValueEquals(other.FanDuelFantasyPointsAllowed)
            && FanDuelQuarterbackFantasyPointsAllowed.ValueEquals(other.FanDuelQuarterbackFantasyPointsAllowed)
            && FanDuelRunningbackFantasyPointsAllowed.ValueEquals(other.FanDuelRunningbackFantasyPointsAllowed)
            && FanDuelWideReceiverFantasyPointsAllowed.ValueEquals(other.FanDuelWideReceiverFantasyPointsAllowed)
            && FanDuelTightEndFantasyPointsAllowed.ValueEquals(other.FanDuelTightEndFantasyPointsAllowed)
            && FanDuelKickerFantasyPointsAllowed.ValueEquals(other.FanDuelKickerFantasyPointsAllowed)
            && DraftKingsFantasyPointsAllowed.ValueEquals(other.DraftKingsFantasyPointsAllowed)
            && DraftKingsQuarterbackFantasyPointsAllowed.ValueEquals(other.DraftKingsQuarterbackFantasyPointsAllowed)
            && DraftKingsRunningbackFantasyPointsAllowed.ValueEquals(other.DraftKingsRunningbackFantasyPointsAllowed)
            && DraftKingsWideReceiverFantasyPointsAllowed.ValueEquals(other.DraftKingsWideReceiverFantasyPointsAllowed)
            && DraftKingsTightEndFantasyPointsAllowed.ValueEquals(other.DraftKingsTightEndFantasyPointsAllowed)
            && DraftKingsKickerFantasyPointsAllowed.ValueEquals(other.DraftKingsKickerFantasyPointsAllowed)
            && YahooFantasyPointsAllowed.ValueEquals(other.YahooFantasyPointsAllowed)
            && YahooQuarterbackFantasyPointsAllowed.ValueEquals(other.YahooQuarterbackFantasyPointsAllowed)
            && YahooRunningbackFantasyPointsAllowed.ValueEquals(other.YahooRunningbackFantasyPointsAllowed)
            && YahooWideReceiverFantasyPointsAllowed.ValueEquals(other.YahooWideReceiverFantasyPointsAllowed)
            && YahooTightEndFantasyPointsAllowed.ValueEquals(other.YahooTightEndFantasyPointsAllowed)
            && YahooKickerFantasyPointsAllowed.ValueEquals(other.YahooKickerFantasyPointsAllowed)
            && FantasyPointsFantasyDraft.ValueEquals(other.FantasyPointsFantasyDraft)
            && FantasyDraftFantasyPointsAllowed.ValueEquals(other.FantasyDraftFantasyPointsAllowed)
            && FantasyDraftQuarterbackFantasyPointsAllowed.ValueEquals(
                other.FantasyDraftQuarterbackFantasyPointsAllowed)
            && FantasyDraftRunningbackFantasyPointsAllowed.ValueEquals(
                other.FantasyDraftRunningbackFantasyPointsAllowed)
            && FantasyDraftWideReceiverFantasyPointsAllowed.ValueEquals(
                other.FantasyDraftWideReceiverFantasyPointsAllowed)
            && FantasyDraftTightEndFantasyPointsAllowed.ValueEquals(other.FantasyDraftTightEndFantasyPointsAllowed)
            && FantasyDraftKickerFantasyPointsAllowed.ValueEquals(other.FantasyDraftKickerFantasyPointsAllowed)
            && ScoringDetails.ValueEquals(other.ScoringDetails)
            && AverageDraftPositionDynasty.ValueEquals(other.AverageDraftPositionDynasty)
            && AverageDraftPosition2Qb.ValueEquals(other.AverageDraftPosition2Qb)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SeasonType);
        hash.AddValue(Season);
        hash.AddValue(Team);
        hash.AddValue(PointsAllowed);
        hash.AddValue(TouchdownsScored);
        hash.AddValue(SoloTackles);
        hash.AddValue(AssistedTackles);
        hash.AddValue(Sacks);
        hash.AddValue(SackYards);
        hash.AddValue(PassesDefended);
        hash.AddValue(FumblesForced);
        hash.AddValue(FumblesRecovered);
        hash.AddValue(FumbleReturnYards);
        hash.AddValue(FumbleReturnTouchdowns);
        hash.AddValue(Interceptions);
        hash.AddValue(InterceptionReturnYards);
        hash.AddValue(InterceptionReturnTouchdowns);
        hash.AddValue(BlockedKicks);
        hash.AddValue(Safeties);
        hash.AddValue(PuntReturns);
        hash.AddValue(PuntReturnYards);
        hash.AddValue(PuntReturnTouchdowns);
        hash.AddValue(PuntReturnLong);
        hash.AddValue(KickReturns);
        hash.AddValue(KickReturnYards);
        hash.AddValue(KickReturnTouchdowns);
        hash.AddValue(KickReturnLong);
        hash.AddValue(BlockedKickReturnTouchdowns);
        hash.AddValue(FieldGoalReturnTouchdowns);
        hash.AddValue(FantasyPointsAllowed);
        hash.AddValue(QuarterbackFantasyPointsAllowed);
        hash.AddValue(RunningbackFantasyPointsAllowed);
        hash.AddValue(WideReceiverFantasyPointsAllowed);
        hash.AddValue(TightEndFantasyPointsAllowed);
        hash.AddValue(KickerFantasyPointsAllowed);
        hash.AddValue(Games);
        hash.AddValue(BlockedKickReturnYards);
        hash.AddValue(FieldGoalReturnYards);
        hash.AddValue(QuarterbackHits);
        hash.AddValue(TacklesForLoss);
        hash.AddValue(DefensiveTouchdowns);
        hash.AddValue(SpecialTeamsTouchdowns);
        hash.AddValue(FantasyPoints);
        hash.AddValue(Temperature);
        hash.AddValue(Humidity);
        hash.AddValue(WindSpeed);
        hash.AddValue(ThirdDownAttempts);
        hash.AddValue(ThirdDownConversions);
        hash.AddValue(FourthDownAttempts);
        hash.AddValue(FourthDownConversions);
        hash.AddValue(PointsAllowedByDefenseSpecialTeams);
        hash.AddValue(AuctionValue);
        hash.AddValue(AuctionValuePpr);
        hash.AddValue(TwoPointConversionReturns);
        hash.AddValue(FantasyPointsFanDuel);
        hash.AddValue(FantasyPointsDraftKings);
        hash.AddValue(OffensiveYardsAllowed);
        hash.AddValue(PlayerId);
        hash.AddValue(FantasyPointsYahoo);
        hash.AddValue(AverageDraftPosition);
        hash.AddValue(AverageDraftPositionPpr);
        hash.AddValue(TeamId);
        hash.AddValue(GlobalTeamId);
        hash.AddValue(FanDuelFantasyPointsAllowed);
        hash.AddValue(FanDuelQuarterbackFantasyPointsAllowed);
        hash.AddValue(FanDuelRunningbackFantasyPointsAllowed);
        hash.AddValue(FanDuelWideReceiverFantasyPointsAllowed);
        hash.AddValue(FanDuelTightEndFantasyPointsAllowed);
        hash.AddValue(FanDuelKickerFantasyPointsAllowed);
        hash.AddValue(DraftKingsFantasyPointsAllowed);
        hash.AddValue(DraftKingsQuarterbackFantasyPointsAllowed);
        hash.AddValue(DraftKingsRunningbackFantasyPointsAllowed);
        hash.AddValue(DraftKingsWideReceiverFantasyPointsAllowed);
        hash.AddValue(DraftKingsTightEndFantasyPointsAllowed);
        hash.AddValue(DraftKingsKickerFantasyPointsAllowed);
        hash.AddValue(YahooFantasyPointsAllowed);
        hash.AddValue(YahooQuarterbackFantasyPointsAllowed);
        hash.AddValue(YahooRunningbackFantasyPointsAllowed);
        hash.AddValue(YahooWideReceiverFantasyPointsAllowed);
        hash.AddValue(YahooTightEndFantasyPointsAllowed);
        hash.AddValue(YahooKickerFantasyPointsAllowed);
        hash.AddValue(FantasyPointsFantasyDraft);
        hash.AddValue(FantasyDraftFantasyPointsAllowed);
        hash.AddValue(FantasyDraftQuarterbackFantasyPointsAllowed);
        hash.AddValue(FantasyDraftRunningbackFantasyPointsAllowed);
        hash.AddValue(FantasyDraftWideReceiverFantasyPointsAllowed);
        hash.AddValue(FantasyDraftTightEndFantasyPointsAllowed);
        hash.AddValue(FantasyDraftKickerFantasyPointsAllowed);
        hash.AddValue(ScoringDetails);
        hash.AddValue(AverageDraftPositionDynasty);
        hash.AddValue(AverageDraftPosition2Qb);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
