using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerGameProjectionMlbApi
{
    /// <summary>
    /// The unique ID of the stat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatID")]
    public int? StatId { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their MLB career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The MLB season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// Player's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's position associated with the given game or season. Possible values: 1B, 2B, 3B, C, CF, DH, IF, LF, OF, P, PH, PR, RF, RP, SP, SS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's position category. Possible values: DH; IF; OF; P; PH; PR
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// Whether the player started in the game. Note: started = 1 and not starting = 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public int? Started { get; init; }

    /// <summary>
    /// Where the player batted in the lineup for the game (1;2;3; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BattingOrder")]
    public int? BattingOrder { get; init; }

    /// <summary>
    /// The player's salary for FanDuel daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelSalary")]
    public int? FanDuelSalary { get; init; }

    /// <summary>
    /// The player's salary for DraftKings daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsSalary")]
    public int? DraftKingsSalary { get; init; }

    /// <summary>
    /// The player's salary as calculated by SportsDataIO (formerly known as FantasyData). Based on the same salary cap as DraftKings contests ($50,000)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDataSalary")]
    public int? FantasyDataSalary { get; init; }

    /// <summary>
    /// The player's salary for Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooSalary")]
    public int? YahooSalary { get; init; }

    /// <summary>
    /// The player's current injury status; in the form of likelihood that player plays. Possible values: Probable; Questionable; Doubtful; Out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// Indicates the player's injured body part. (e.g. ankle; knee; elbow; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The day that the injury started or first discovered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// Brief description of the player's injury and expected availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's eligible position in FanDuel's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPosition")]
    public string? FanDuelPosition { get; init; }

    /// <summary>
    /// The player's eligible position in DraftKings' daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPosition")]
    public string? DraftKingsPosition { get; init; }

    /// <summary>
    /// The player's eligible position in Yahoo's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPosition")]
    public string? YahooPosition { get; init; }

    /// <summary>
    /// The ranking of the player's opponent with regards to fantasy points allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRank")]
    public int? OpponentRank { get; init; }

    /// <summary>
    /// The ranking of the player's opponent by position with regards to fantasy points allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPositionRank")]
    public int? OpponentPositionRank { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The player's salary for Fantasy Draft daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftSalary")]
    public int? FantasyDraftSalary { get; init; }

    /// <summary>
    /// The player's eligible position in Fantasy Drafts daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPosition")]
    public string? FantasyDraftPosition { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The unique ID of the team's opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The name of the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// The day of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Whether the team is home or away
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsGameOver")]
    public bool? IsGameOver { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for this opponent. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentID")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (US Eastern Time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The number of games played.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public int? Games { get; init; }

    /// <summary>
    /// Total fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// At bats while hitting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtBats")]
    public double? AtBats { get; init; }

    /// <summary>
    /// Total runs scored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Runs")]
    public double? Runs { get; init; }

    /// <summary>
    /// Total hits
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hits")]
    public double? Hits { get; init; }

    /// <summary>
    /// Total singles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Singles")]
    public double? Singles { get; init; }

    /// <summary>
    /// Total doubles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Doubles")]
    public double? Doubles { get; init; }

    /// <summary>
    /// Total triples
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Triples")]
    public double? Triples { get; init; }

    /// <summary>
    /// Total home runs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeRuns")]
    public double? HomeRuns { get; init; }

    /// <summary>
    /// Total runs batted in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunsBattedIn")]
    public double? RunsBattedIn { get; init; }

    /// <summary>
    /// Total batting average
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BattingAverage")]
    public double? BattingAverage { get; init; }

    /// <summary>
    /// Total outs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outs")]
    public double? Outs { get; init; }

    /// <summary>
    /// Total strikeouts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strikeouts")]
    public double? Strikeouts { get; init; }

    /// <summary>
    /// Total walks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Walks")]
    public double? Walks { get; init; }

    /// <summary>
    /// Total times hit by pitch
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitByPitch")]
    public double? HitByPitch { get; init; }

    /// <summary>
    /// Total sacrifices
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacrifices")]
    public double? Sacrifices { get; init; }

    /// <summary>
    /// Total sacrifice flies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SacrificeFlies")]
    public double? SacrificeFlies { get; init; }

    /// <summary>
    /// Total times grounded into double play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroundIntoDoublePlay")]
    public double? GroundIntoDoublePlay { get; init; }

    /// <summary>
    /// Total stolen bases
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StolenBases")]
    public double? StolenBases { get; init; }

    /// <summary>
    /// Total caught stealing
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaughtStealing")]
    public double? CaughtStealing { get; init; }

    /// <summary>
    /// Total pitches seen
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchesSeen")]
    public double? PitchesSeen { get; init; }

    /// <summary>
    /// Total on base percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnBasePercentage")]
    public double? OnBasePercentage { get; init; }

    /// <summary>
    /// Total slugging percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SluggingPercentage")]
    public double? SluggingPercentage { get; init; }

    /// <summary>
    /// Total on base plus percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnBasePlusSlugging")]
    public double? OnBasePlusSlugging { get; init; }

    /// <summary>
    /// Total errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public double? Errors { get; init; }

    /// <summary>
    /// Total wins by the team/player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public double? Wins { get; init; }

    /// <summary>
    /// Total losses by the team/player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public double? Losses { get; init; }

    /// <summary>
    /// Total saves by team/player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Saves")]
    public double? Saves { get; init; }

    /// <summary>
    /// Decimal representation of total innings pitched (e.g. 1.33, 7.66, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningsPitchedDecimal")]
    public double? InningsPitchedDecimal { get; init; }

    /// <summary>
    /// Total outs pitched by team/player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalOutsPitched")]
    public double? TotalOutsPitched { get; init; }

    /// <summary>
    /// Total full innings pitched (e.g. 6, 71, 89, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningsPitchedFull")]
    public double? InningsPitchedFull { get; init; }

    /// <summary>
    /// Outs pitched beyond InningsPitchedFull (possible values: 0, 1, 2)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningsPitchedOuts")]
    public double? InningsPitchedOuts { get; init; }

    /// <summary>
    /// Total earned run average by team/player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarnedRunAverage")]
    public double? EarnedRunAverage { get; init; }

    /// <summary>
    /// Hits allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingHits")]
    public double? PitchingHits { get; init; }

    /// <summary>
    /// Runs allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingRuns")]
    public double? PitchingRuns { get; init; }

    /// <summary>
    /// Earned runs allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingEarnedRuns")]
    public double? PitchingEarnedRuns { get; init; }

    /// <summary>
    /// Walks allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingWalks")]
    public double? PitchingWalks { get; init; }

    /// <summary>
    /// Strikeouts allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingStrikeouts")]
    public double? PitchingStrikeouts { get; init; }

    /// <summary>
    /// Home runs allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingHomeRuns")]
    public double? PitchingHomeRuns { get; init; }

    /// <summary>
    /// Total pitches thrown while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchesThrown")]
    public double? PitchesThrown { get; init; }

    /// <summary>
    /// Total pitches thrown for strikes while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchesThrownStrikes")]
    public double? PitchesThrownStrikes { get; init; }

    /// <summary>
    /// Walks plus hits per innings pitched (WHIP) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WalksHitsPerInningsPitched")]
    public double? WalksHitsPerInningsPitched { get; init; }

    /// <summary>
    /// Total batting average against (BAA) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingBattingAverageAgainst")]
    public double? PitchingBattingAverageAgainst { get; init; }

    /// <summary>
    /// Total grand slams
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GrandSlams")]
    public double? GrandSlams { get; init; }

    /// <summary>
    /// Total FanDuel fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total DraftKings fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// Total plate appearances
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlateAppearances")]
    public double? PlateAppearances { get; init; }

    /// <summary>
    /// Number of total bases
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBases")]
    public double? TotalBases { get; init; }

    /// <summary>
    /// Total fly outs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlyOuts")]
    public double? FlyOuts { get; init; }

    /// <summary>
    /// Total ground outs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroundOuts")]
    public double? GroundOuts { get; init; }

    /// <summary>
    /// Total line outs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineOuts")]
    public double? LineOuts { get; init; }

    /// <summary>
    /// Total pop outs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PopOuts")]
    public double? PopOuts { get; init; }

    /// <summary>
    /// Total intentional walks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntentionalWalks")]
    public double? IntentionalWalks { get; init; }

    /// <summary>
    /// Total times reached on error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReachedOnError")]
    public double? ReachedOnError { get; init; }

    /// <summary>
    /// Total balls in play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BallsInPlay")]
    public double? BallsInPlay { get; init; }

    /// <summary>
    /// Total batting average on balls in play (BABIP)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BattingAverageOnBallsInPlay")]
    public double? BattingAverageOnBallsInPlay { get; init; }

    /// <summary>
    /// Total weight on base percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightedOnBasePercentage")]
    public double? WeightedOnBasePercentage { get; init; }

    /// <summary>
    /// Total singles allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingSingles")]
    public double? PitchingSingles { get; init; }

    /// <summary>
    /// Total doubles allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingDoubles")]
    public double? PitchingDoubles { get; init; }

    /// <summary>
    /// Total triples allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingTriples")]
    public double? PitchingTriples { get; init; }

    /// <summary>
    /// Total grand slams allowed while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingGrandSlams")]
    public double? PitchingGrandSlams { get; init; }

    /// <summary>
    /// Total batters hit by pitch while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingHitByPitch")]
    public double? PitchingHitByPitch { get; init; }

    /// <summary>
    /// Total sacrifices while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingSacrifices")]
    public double? PitchingSacrifices { get; init; }

    /// <summary>
    /// Total sacrifice flies while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingSacrificeFlies")]
    public double? PitchingSacrificeFlies { get; init; }

    /// <summary>
    /// Total grounded into double plays while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingGroundIntoDoublePlay")]
    public double? PitchingGroundIntoDoublePlay { get; init; }

    /// <summary>
    /// Total complete games while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingCompleteGames")]
    public double? PitchingCompleteGames { get; init; }

    /// <summary>
    /// Total shuouts while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingShutOuts")]
    public double? PitchingShutOuts { get; init; }

    /// <summary>
    /// Total no hitters while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingNoHitters")]
    public double? PitchingNoHitters { get; init; }

    /// <summary>
    /// Total perfect games while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingPerfectGames")]
    public double? PitchingPerfectGames { get; init; }

    /// <summary>
    /// Total plate appearances while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingPlateAppearances")]
    public double? PitchingPlateAppearances { get; init; }

    /// <summary>
    /// Total bases while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingTotalBases")]
    public double? PitchingTotalBases { get; init; }

    /// <summary>
    /// Total fly outs while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingFlyOuts")]
    public double? PitchingFlyOuts { get; init; }

    /// <summary>
    /// Total ground outs while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingGroundOuts")]
    public double? PitchingGroundOuts { get; init; }

    /// <summary>
    /// Total line outs while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingLineOuts")]
    public double? PitchingLineOuts { get; init; }

    /// <summary>
    /// Total pop outs while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingPopOuts")]
    public double? PitchingPopOuts { get; init; }

    /// <summary>
    /// Total intentional walks while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingIntentionalWalks")]
    public double? PitchingIntentionalWalks { get; init; }

    /// <summary>
    /// Total times reached on error while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingReachedOnError")]
    public double? PitchingReachedOnError { get; init; }

    /// <summary>
    /// Total catchers interference while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingCatchersInterference")]
    public double? PitchingCatchersInterference { get; init; }

    /// <summary>
    /// Total balls in play while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingBallsInPlay")]
    public double? PitchingBallsInPlay { get; init; }

    /// <summary>
    /// Total on base percentage (OBP) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingOnBasePercentage")]
    public double? PitchingOnBasePercentage { get; init; }

    /// <summary>
    /// Total slugging percentage (SLG) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingSluggingPercentage")]
    public double? PitchingSluggingPercentage { get; init; }

    /// <summary>
    /// Total on base plus slugging (OPS) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingOnBasePlusSlugging")]
    public double? PitchingOnBasePlusSlugging { get; init; }

    /// <summary>
    /// Total strikeouts per nine innings (K/9) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingStrikeoutsPerNineInnings")]
    public double? PitchingStrikeoutsPerNineInnings { get; init; }

    /// <summary>
    /// Total walks per nine innings (BB/9) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingWalksPerNineInnings")]
    public double? PitchingWalksPerNineInnings { get; init; }

    /// <summary>
    /// Total batting average on balls in play (BABIP) while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingBattingAverageOnBallsInPlay")]
    public double? PitchingBattingAverageOnBallsInPlay { get; init; }

    /// <summary>
    /// Total weighted on base percentage while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingWeightedOnBasePercentage")]
    public double? PitchingWeightedOnBasePercentage { get; init; }

    /// <summary>
    /// Total double plays, defined as one of: Bunted into Double Play, Fly into Double Play, Fouled into Double Play, Ground into Double Pla,y Line into Double Play, Popped into Double Play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoublePlays")]
    public double? DoublePlays { get; init; }

    /// <summary>
    /// Total double plays while pitching
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingDoublePlays")]
    public double? PitchingDoublePlays { get; init; }

    /// <summary>
    /// Whether the batting order is confirmed (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BattingOrderConfirmed")]
    public bool? BattingOrderConfirmed { get; init; }

    /// <summary>
    /// Total isolated power (ISO)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsolatedPower")]
    public double? IsolatedPower { get; init; }

    /// <summary>
    /// Total fielding independent pitching (FIP)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldingIndependentPitching")]
    public double? FieldingIndependentPitching { get; init; }

    /// <summary>
    /// Total quality starts pitched
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingQualityStarts")]
    public double? PitchingQualityStarts { get; init; }

    /// <summary>
    /// The inning that the pitcher entered the game (if any).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingInningStarted")]
    public int? PitchingInningStarted { get; init; }

    /// <summary>
    /// Total left on base percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeftOnBase")]
    public double? LeftOnBase { get; init; }

    /// <summary>
    /// Total holds pitched
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingHolds")]
    public double? PitchingHolds { get; init; }

    /// <summary>
    /// Total blown saves pitched
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchingBlownSaves")]
    public double? PitchingBlownSaves { get; init; }

    /// <summary>
    /// The position in the batting order where this player was substituted into the game (does not include players in the starting lineup)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubstituteBattingOrder")]
    public int? SubstituteBattingOrder { get; init; }

    /// <summary>
    /// The sequence in which this player was substituted into the game, within the particular batting order
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubstituteBattingOrderSequence")]
    public int? SubstituteBattingOrderSequence { get; init; }

    /// <summary>
    /// Total FantasyDraft fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// Total batting fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsBatting")]
    public double? FantasyPointsBatting { get; init; }

    /// <summary>
    /// Total pitching fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsPitching")]
    public double? FantasyPointsPitching { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
