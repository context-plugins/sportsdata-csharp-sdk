using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerGameCbbApi
{
    /// <summary>
    /// The unique ID of the stat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatID")]
    public int? StatId { get; init; }

    /// <summary>
    /// The unique ID of the player's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their collegiate career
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
    /// The season that the game the player is playing in occurs. Note: season is a single year that the majority of the season occurs in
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
    /// The abbreviation [Key] of the player's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's eligible position(s). Possible values: C; F; F-C; G; G-F, PG, SG, SF, PF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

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
    /// The player's salary as calculated by SportsDataIO (formerly known as FantasyData). Based on the same salary cap as DraftKings contests ($50,000).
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
    /// Injury status used to project availability. Statuses: Probable; Questionable; Doubtful; Out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The player's body part(s) that are injured (e.g. Knee; Groin; Calf; Hamstring; etc.). Note: if a player has multiple injured body parts they will appear like such: Hamstring/Ankle
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The date that the injury occurred, was first discovered, or was freshly updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// Short description of injury involving injured body part(s), game status, player name, team name, and other extra news necessary. Notes are custom and can be unique
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's eligible position(s) in FanDuel's daily fantasy sports platform.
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
    /// The ranking of the player's opponent with regards to fantasy points allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRank")]
    public int? OpponentRank { get; init; }

    /// <summary>
    /// The ranking of the player's opponent by position with regards to fantasy points allowed.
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
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The unique ID of the team's opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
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
    /// A globally unique ID for this team's opponent. This value is guaranteed to be unique across all sports/leagues.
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
    /// Total number of minutes played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Minutes")]
    public int? Minutes { get; init; }

    /// <summary>
    /// Total number of field goals made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public int? FieldGoalsMade { get; init; }

    /// <summary>
    /// Total number of field goals attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsAttempted")]
    public int? FieldGoalsAttempted { get; init; }

    /// <summary>
    /// Total field goal percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsPercentage")]
    public double? FieldGoalsPercentage { get; init; }

    /// <summary>
    /// Total effective field goals percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveFieldGoalsPercentage")]
    public double? EffectiveFieldGoalsPercentage { get; init; }

    /// <summary>
    /// Total two pointers made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointersMade")]
    public int? TwoPointersMade { get; init; }

    /// <summary>
    /// Total two pointers attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointersAttempted")]
    public int? TwoPointersAttempted { get; init; }

    /// <summary>
    /// Total two pointers percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointersPercentage")]
    public double? TwoPointersPercentage { get; init; }

    /// <summary>
    /// Total three pointers made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreePointersMade")]
    public int? ThreePointersMade { get; init; }

    /// <summary>
    /// Total three pointers attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreePointersAttempted")]
    public int? ThreePointersAttempted { get; init; }

    /// <summary>
    /// Total three pointers percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreePointersPercentage")]
    public double? ThreePointersPercentage { get; init; }

    /// <summary>
    /// Total free throws made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeThrowsMade")]
    public int? FreeThrowsMade { get; init; }

    /// <summary>
    /// Total free throws attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeThrowsAttempted")]
    public int? FreeThrowsAttempted { get; init; }

    /// <summary>
    /// Total free throws percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeThrowsPercentage")]
    public double? FreeThrowsPercentage { get; init; }

    /// <summary>
    /// Total offensive rebounds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveRebounds")]
    public int? OffensiveRebounds { get; init; }

    /// <summary>
    /// Total defensive rebounds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveRebounds")]
    public int? DefensiveRebounds { get; init; }

    /// <summary>
    /// Total rebounds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rebounds")]
    public int? Rebounds { get; init; }

    /// <summary>
    /// Total offensive rebounds percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveReboundsPercentage")]
    public double? OffensiveReboundsPercentage { get; init; }

    /// <summary>
    /// Total defensive rebounds percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveReboundsPercentage")]
    public double? DefensiveReboundsPercentage { get; init; }

    /// <summary>
    /// The player/team total rebounds percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalReboundsPercentage")]
    public double? TotalReboundsPercentage { get; init; }

    /// <summary>
    /// Total assists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assists")]
    public int? Assists { get; init; }

    /// <summary>
    /// Total steals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Steals")]
    public int? Steals { get; init; }

    /// <summary>
    /// Total blocked shots
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedShots")]
    public int? BlockedShots { get; init; }

    /// <summary>
    /// Total turnovers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Turnovers")]
    public int? Turnovers { get; init; }

    /// <summary>
    /// Total personal fouls
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersonalFouls")]
    public int? PersonalFouls { get; init; }

    /// <summary>
    /// Total points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Points")]
    public int? Points { get; init; }

    /// <summary>
    /// The player's true shooting attempts as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrueShootingAttempts")]
    public double? TrueShootingAttempts { get; init; }

    /// <summary>
    /// The player's true shooting percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrueShootingPercentage")]
    public double? TrueShootingPercentage { get; init; }

    /// <summary>
    /// The player's linear weight efficiency rating as defined here: http://bleacherreport.com/articles/113144-cracking-the-code-how-to-calculate-hollingers-per-without-all-the-mess
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerEfficiencyRating")]
    public double? PlayerEfficiencyRating { get; init; }

    /// <summary>
    /// The player's assist percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistsPercentage")]
    public double? AssistsPercentage { get; init; }

    /// <summary>
    /// The player's steal percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StealsPercentage")]
    public double? StealsPercentage { get; init; }

    /// <summary>
    /// The player's block percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlocksPercentage")]
    public double? BlocksPercentage { get; init; }

    /// <summary>
    /// The player's turnover percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TurnOversPercentage")]
    public double? TurnOversPercentage { get; init; }

    /// <summary>
    /// The player's usage rate percentage as defined here: http://www.basketball-reference.com/about/glossary.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageRatePercentage")]
    public double? UsageRatePercentage { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
