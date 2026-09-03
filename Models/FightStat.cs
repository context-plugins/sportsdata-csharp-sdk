using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FightStat
{
    /// <summary>
    /// The unique ID of this fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterId")]
    public int? FighterId { get; init; }

    /// <summary>
    /// The first name of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The last name of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Winner")]
    public bool? Winner { get; init; }

    /// <summary>
    /// Total fantasy points scored by the fighter in the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Total DraftKings fantasy points scored by the fighter in the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// The total number of official knockdowns by the fighter to the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Knockdowns")]
    public double? Knockdowns { get; init; }

    /// <summary>
    /// Total number of all strikes attempted by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalStrikesAttempted")]
    public double? TotalStrikesAttempted { get; init; }

    /// <summary>
    /// Total number of all strikes landed by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalStrikesLanded")]
    public double? TotalStrikesLanded { get; init; }

    /// <summary>
    /// Total number of strikes attempted that officials deem significant strikes by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SigStrikesAttempted")]
    public double? SigStrikesAttempted { get; init; }

    /// <summary>
    /// Total number of strikes landed that officials deem significant strikes by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SigStrikesLanded")]
    public double? SigStrikesLanded { get; init; }

    /// <summary>
    /// Total number of takedowns attempted by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TakedownsAttempted")]
    public double? TakedownsAttempted { get; init; }

    /// <summary>
    /// Total number of takedowns landed by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TakedownsLanded")]
    public double? TakedownsLanded { get; init; }

    /// <summary>
    /// Total number of takedowns that were a result of forcefully slamming opponent to ground by the fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TakedownsSlams")]
    public double? TakedownsSlams { get; init; }

    /// <summary>
    /// Total number of takedowns landed divided by number of takedowns attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TakedownAccuracy")]
    public double? TakedownAccuracy { get; init; }

    /// <summary>
    /// Total number of advances to half guard, side control, mount, or back control
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Advances")]
    public double? Advances { get; init; }

    /// <summary>
    /// Transitions performed by countering your opponents transition and giving fighter the offensive advantage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reversals")]
    public double? Reversals { get; init; }

    /// <summary>
    /// Total number of submissions or technical submissions attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Submissions")]
    public double? Submissions { get; init; }

    /// <summary>
    /// Number of takedown slams landed divided by number of takedowns attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlamRate")]
    public double? SlamRate { get; init; }

    /// <summary>
    /// Number of seconds fighter deemed in control by officials
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeInControl")]
    public double? TimeInControl { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight in the first round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstRoundWin")]
    public bool? FirstRoundWin { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight in the second round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondRoundWin")]
    public bool? SecondRoundWin { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight in the third round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdRoundWin")]
    public bool? ThirdRoundWin { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight in the fourth round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthRoundWin")]
    public bool? FourthRoundWin { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight in the fifth round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FifthRoundWin")]
    public bool? FifthRoundWin { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight by decision
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecisionWin")]
    public bool? DecisionWin { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
