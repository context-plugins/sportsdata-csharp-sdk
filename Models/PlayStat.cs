using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayStat
{
    /// <summary>
    /// The unique ID of the PlayStat on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayStatID")]
    public int? PlayStatId { get; init; }

    /// <summary>
    /// The unique ID of the play in which the PlayStat occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayID")]
    public int? PlayId { get; init; }

    /// <summary>
    /// The order in which the play stat was registered to the Play.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sequence")]
    public int? Sequence { get; init; }

    /// <summary>
    /// The unique PlayerID of the player whose stats are tied to the play. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The Name of the Player whose stats this represents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team the player belongs to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the opponent team of the player who recorded the stat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// Whether the Player was Home or Away (possible values: HOME, AWAY)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

    /// <summary>
    /// The Direction this Play occurred (possible values: Left, Middle, Right)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// The database generated timestamp of when this PlayStat was last updated (in US Eastern time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The database generated timestamp of when this PlayStat was first created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// Total passes thrown by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingAttempts")]
    public int? PassingAttempts { get; init; }

    /// <summary>
    /// Total passing completions by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletions")]
    public int? PassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYards")]
    public int? PassingYards { get; init; }

    /// <summary>
    /// Total passing touchdowns thrown by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingTouchdowns")]
    public int? PassingTouchdowns { get; init; }

    /// <summary>
    /// Total interceptions thrown by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptions")]
    public int? PassingInterceptions { get; init; }

    /// <summary>
    /// The total number of times the player was sacked on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSacks")]
    public int? PassingSacks { get; init; }

    /// <summary>
    /// Total yards lost by the player as a result of being sacked on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSackYards")]
    public int? PassingSackYards { get; init; }

    /// <summary>
    /// Rushing attempts by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingAttempts")]
    public int? RushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYards")]
    public int? RushingYards { get; init; }

    /// <summary>
    /// Total rushing touchdowns by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingTouchdowns")]
    public int? RushingTouchdowns { get; init; }

    /// <summary>
    /// Total receiving targets by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTargets")]
    public int? ReceivingTargets { get; init; }

    /// <summary>
    /// Total receptions by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Receptions")]
    public int? Receptions { get; init; }

    /// <summary>
    /// Total receiving yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYards")]
    public int? ReceivingYards { get; init; }

    /// <summary>
    /// Total receiving touchdowns by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTouchdowns")]
    public int? ReceivingTouchdowns { get; init; }

    /// <summary>
    /// Times the player fumbled on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fumbles")]
    public int? Fumbles { get; init; }

    /// <summary>
    /// Fumbles lost by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesLost")]
    public int? FumblesLost { get; init; }

    /// <summary>
    /// Total two point conversion attempts by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionAttempts")]
    public int? TwoPointConversionAttempts { get; init; }

    /// <summary>
    /// Total successful two point conversion passes by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionPasses")]
    public int? TwoPointConversionPasses { get; init; }

    /// <summary>
    /// Total two point conversion rushes by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionRuns")]
    public int? TwoPointConversionRuns { get; init; }

    /// <summary>
    /// Total successful two point conversion receptions by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReceptions")]
    public int? TwoPointConversionReceptions { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public int? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public int? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public int? AssistedTackles { get; init; }

    /// <summary>
    /// Tackles for loss of yards by the player on the play. Note: These are tackles behind the line of scrimmage for loss of yards (including sacks) - also this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public int? TacklesForLoss { get; init; }

    /// <summary>
    /// Total Sacks by this player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total sack yards by this player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public double? SackYards { get; init; }

    /// <summary>
    /// Total passes defended by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public int? PassesDefended { get; init; }

    /// <summary>
    /// Total defensive safeties by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public int? Safeties { get; init; }

    /// <summary>
    /// Fumbles forced by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public int? FumblesForced { get; init; }

    /// <summary>
    /// Defensive fumbles recovered by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public int? FumblesRecovered { get; init; }

    /// <summary>
    /// Fumble recoveries returned yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public int? FumbleReturnYards { get; init; }

    /// <summary>
    /// Fumble recoveries returned for touchdowns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public int? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Interceptions by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public int? Interceptions { get; init; }

    /// <summary>
    /// Interception return yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public int? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Interception return touchdowns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public int? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total punts returned by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public int? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public int? PuntReturnYards { get; init; }

    /// <summary>
    /// Punt returns for touchdowns by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public int? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// Kicks returned by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public int? KickReturns { get; init; }

    /// <summary>
    /// Kicks return yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public int? KickReturnYards { get; init; }

    /// <summary>
    /// Kicks returned for touchdowns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public int? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Blocked kicks by the player on the play. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKicks")]
    public int? BlockedKicks { get; init; }

    /// <summary>
    /// Blocked kick recovery returns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturns")]
    public int? BlockedKickReturns { get; init; }

    /// <summary>
    /// Blocked kick recovery return yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public int? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Blocked kick recovery return touchdowns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public int? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Field goal returns by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturns")]
    public int? FieldGoalReturns { get; init; }

    /// <summary>
    /// Field goal return yards by the player on the play. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public int? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// Field goal return touchdowns by the player on the play. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public int? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// Total kickoffs by this player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kickoffs")]
    public int? Kickoffs { get; init; }

    /// <summary>
    /// Gross kickoff yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickoffYards")]
    public int? KickoffYards { get; init; }

    /// <summary>
    /// Kickoff touchbacks by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickoffTouchbacks")]
    public int? KickoffTouchbacks { get; init; }

    /// <summary>
    /// Total number of punts by the player on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Punts")]
    public int? Punts { get; init; }

    /// <summary>
    /// Total gross punt yards by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntYards")]
    public int? PuntYards { get; init; }

    /// <summary>
    /// Total punt touchbacks by the player on the play. Note: this field is expected to be either 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntTouchbacks")]
    public int? PuntTouchbacks { get; init; }

    /// <summary>
    /// Total punts by the player that were blocked on the play. Note: this field is expected to be 1 or 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntsHadBlocked")]
    public int? PuntsHadBlocked { get; init; }

    /// <summary>
    /// Field goals attempted by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsAttempted")]
    public int? FieldGoalsAttempted { get; init; }

    /// <summary>
    /// Field goals made by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public int? FieldGoalsMade { get; init; }

    /// <summary>
    /// Field goal yards attempted by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsYards")]
    public int? FieldGoalsYards { get; init; }

    /// <summary>
    /// Field goals attempted by the player that were blocked on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsHadBlocked")]
    public int? FieldGoalsHadBlocked { get; init; }

    /// <summary>
    /// Extra points attempted by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsAttempted")]
    public int? ExtraPointsAttempted { get; init; }

    /// <summary>
    /// Extra points made by the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsMade")]
    public int? ExtraPointsMade { get; init; }

    /// <summary>
    /// Extra point attempts by the player that were blocked on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsHadBlocked")]
    public int? ExtraPointsHadBlocked { get; init; }

    /// <summary>
    /// Indicates the number of penalties against a player on a play. Note: This serves as a placeholder for data intended to be added in the future
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Penalties")]
    public int? Penalties { get; init; }

    /// <summary>
    /// Total penalty yards enforced against the player on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyYards")]
    public int? PenaltyYards { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
