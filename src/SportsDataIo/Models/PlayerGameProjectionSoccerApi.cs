using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerGameProjectionSoccerApi
{
    /// <summary>
    /// The unique ID of the stat associated with this player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatId")]
    public int? StatId { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The soccer regular season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The unique ID of the round that this player is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundId")]
    public int? RoundId { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamId")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID stays with the player their entire career.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerId")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The player's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The short name of the player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The name of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's position category
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// The position of the player. Possible values include: A (Attacker); M (Midfielder); D (Defender); GK (Goalkeeper).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's jersey number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Jersey")]
    public int? Jersey { get; init; }

    /// <summary>
    /// The total number of games the player started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public int? Started { get; init; }

    /// <summary>
    /// Whether the player is a captain (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Captain")]
    public bool? Captain { get; init; }

    /// <summary>
    /// Whether the player is suspended or not (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Suspension")]
    public bool? Suspension { get; init; }

    /// <summary>
    /// The reason given for the player's suspension
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionReason")]
    public string? SuspensionReason { get; init; }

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
    /// The player's salary for Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooSalary")]
    public int? YahooSalary { get; init; }

    /// <summary>
    /// The player's salary for Mondogoal's daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MondogoalSalary")]
    public int? MondogoalSalary { get; init; }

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
    /// The player's eligible position in Mondogoal's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MondogoalPosition")]
    public string? MondogoalPosition { get; init; }

    /// <summary>
    /// Indicates the player's injury status. Possible values: Questionable; Out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The body part of the player that is injured (Knee; Groin; Calf; Hamstring; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// Not yet supported; will be null
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The date that the injury started or was first discovered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamId")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Total number of corner kicks taken by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Corners")]
    public double? Corners { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameId")]
    public int? GameId { get; init; }

    /// <summary>
    /// The unique ID of the team's opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentId")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The name of the opponent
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
    /// The date and time of the game (UTC)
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
    [JsonPropertyName("GlobalGameId")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for this opponent. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentId")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (UTC Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedUtc")]
    public string? UpdatedUtc { get; init; }

    /// <summary>
    /// The number of games played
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
    /// Total Fan Duel daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total Draft Kings daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Total Yahoo daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// Total Mondogoal fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsMondogoal")]
    public double? FantasyPointsMondogoal { get; init; }

    /// <summary>
    /// Total minutes played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Minutes")]
    public double? Minutes { get; init; }

    /// <summary>
    /// Total goals scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Goals")]
    public double? Goals { get; init; }

    /// <summary>
    /// Total assists scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assists")]
    public double? Assists { get; init; }

    /// <summary>
    /// Total shots attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Shots")]
    public double? Shots { get; init; }

    /// <summary>
    /// Total shots on goal attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShotsOnGoal")]
    public double? ShotsOnGoal { get; init; }

    /// <summary>
    /// Total yellow cards against
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YellowCards")]
    public double? YellowCards { get; init; }

    /// <summary>
    /// Total red cards against
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedCards")]
    public double? RedCards { get; init; }

    /// <summary>
    /// Total double yellow cards against (which result in a red card)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YellowRedCards")]
    public double? YellowRedCards { get; init; }

    /// <summary>
    /// Total passes from a wide area of the field towards the center of the field near the opponent's goal
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Crosses")]
    public double? Crosses { get; init; }

    /// <summary>
    /// Total tackles won
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesWon")]
    public double? TacklesWon { get; init; }

    /// <summary>
    /// Total interceptions made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total goals scored against own team (accidentally)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnGoals")]
    public double? OwnGoals { get; init; }

    /// <summary>
    /// Total fouls made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fouls")]
    public double? Fouls { get; init; }

    /// <summary>
    /// Total times fouled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fouled")]
    public double? Fouled { get; init; }

    /// <summary>
    /// Total offsides against
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offsides")]
    public double? Offsides { get; init; }

    /// <summary>
    /// Total passes attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Passes")]
    public double? Passes { get; init; }

    /// <summary>
    /// Total passes completed successfully to teammate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesCompleted")]
    public double? PassesCompleted { get; init; }

    /// <summary>
    /// Total tackles made when there is no one else available to stop the opponent from scoring (this can be the goalkeeper)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastManTackle")]
    public double? LastManTackle { get; init; }

    /// <summary>
    /// Total corner kicks awarded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CornersWon")]
    public double? CornersWon { get; init; }

    /// <summary>
    /// Total shots blocked
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedShots")]
    public double? BlockedShots { get; init; }

    /// <summary>
    /// Total times this player touched the ball
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Touches")]
    public double? Touches { get; init; }

    /// <summary>
    /// Total defender clean sheets (awarded when zero goals were allowed to the opponent and the player played at least 60 minutes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefenderCleanSheets")]
    public double? DefenderCleanSheets { get; init; }

    /// <summary>
    /// Total saves made by goalkeeper
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalkeeperSaves")]
    public double? GoalkeeperSaves { get; init; }

    /// <summary>
    /// Total goals allowed by goalkeeper
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalkeeperGoalsAgainst")]
    public double? GoalkeeperGoalsAgainst { get; init; }

    /// <summary>
    /// Total games where this goalkeeper allowed exactly one goal
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalkeeperSingleGoalAgainst")]
    public double? GoalkeeperSingleGoalAgainst { get; init; }

    /// <summary>
    /// Total goalkeeper clean sheets (awarded when zero goals were allowed to the opponent and the player played at least 60 minutes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalkeeperCleanSheets")]
    public double? GoalkeeperCleanSheets { get; init; }

    /// <summary>
    /// Total goalkeeper wins (awarded when zero goals were allowed to the opponent and the player played at least 45 minutes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalkeeperWins")]
    public double? GoalkeeperWins { get; init; }

    /// <summary>
    /// Total penalty kick goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyKickGoals")]
    public double? PenaltyKickGoals { get; init; }

    /// <summary>
    /// Total penalty kick misses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyKickMisses")]
    public double? PenaltyKickMisses { get; init; }

    /// <summary>
    /// Total penalty kick saves
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyKickSaves")]
    public double? PenaltyKickSaves { get; init; }

    /// <summary>
    /// Total penalties won
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltiesWon")]
    public double? PenaltiesWon { get; init; }

    /// <summary>
    /// Total penalties conceded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltiesConceded")]
    public double? PenaltiesConceded { get; init; }

    /// <summary>
    /// Goals scored by entire team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public double? Score { get; init; }

    /// <summary>
    /// Goals allowed to opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScore")]
    public double? OpponentScore { get; init; }

    /// <summary>
    /// Total Tackles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tackles")]
    public double? Tackles { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
