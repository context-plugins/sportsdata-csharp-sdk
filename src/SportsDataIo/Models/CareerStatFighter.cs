using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The fighter's overall career stats
/// </summary>
public record CareerStatFighter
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
    /// Significant strikes landed per minute over the fighter's career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SigStrikesLandedPerMinute")]
    public double? SigStrikesLandedPerMinute { get; init; }

    /// <summary>
    /// Significant strikes landed divided by strikes attempted over the fighter's career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SigStrikeAccuracy")]
    public double? SigStrikeAccuracy { get; init; }

    /// <summary>
    /// Average takedowns landed per 15 minutes in the fighter's career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TakedownAverage")]
    public double? TakedownAverage { get; init; }

    /// <summary>
    /// Average number of submissions attempted per 15 minutes in the fighter's career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubmissionAverage")]
    public double? SubmissionAverage { get; init; }

    /// <summary>
    /// The percentage of wins ending in a knockout by the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KnockoutPercentage")]
    public double? KnockoutPercentage { get; init; }

    /// <summary>
    /// Percentage of wins ending by TKO in the fighter's career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TechnicalKnockoutPercentage")]
    public double? TechnicalKnockoutPercentage { get; init; }

    /// <summary>
    /// The percentage of wins ending in a decision by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecisionPercentage")]
    public double? DecisionPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
