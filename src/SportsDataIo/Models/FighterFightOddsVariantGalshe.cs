using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The details of Fighter B
/// </summary>
public record FighterFightOddsVariantGalshe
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
    /// The nickname of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname")]
    public string? Nickname { get; init; }

    /// <summary>
    /// The fighter's weight class
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightClass")]
    public string? WeightClass { get; init; }

    /// <summary>
    /// The fighter's date of birth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// The height of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Height")]
    public double? Height { get; init; }

    /// <summary>
    /// The fighter's weight in pounds (lbs.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public double? Weight { get; init; }

    /// <summary>
    /// The fighter's reach
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reach")]
    public double? Reach { get; init; }

    /// <summary>
    /// The total number of wins the fighter has in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// Total number of losses by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// The total number of fights in the fighter's career that ended in a draw
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Draws")]
    public int? Draws { get; init; }

    /// <summary>
    /// The total number of fights in the fighter's career that ended in a no contest
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoContests")]
    public int? NoContests { get; init; }

    /// <summary>
    /// Total technical knockout (TKO) wins by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TechnicalKnockouts")]
    public int? TechnicalKnockouts { get; init; }

    /// <summary>
    /// Total technical knockout (TKO) losses by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TechnicalKnockoutLosses")]
    public int? TechnicalKnockoutLosses { get; init; }

    /// <summary>
    /// Total submission wins by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Submissions")]
    public int? Submissions { get; init; }

    /// <summary>
    /// Total submission losses by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubmissionLosses")]
    public int? SubmissionLosses { get; init; }

    /// <summary>
    /// Total title fight wins by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TitleWins")]
    public int? TitleWins { get; init; }

    /// <summary>
    /// Total title fight losses by the fighter in their career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TitleLosses")]
    public int? TitleLosses { get; init; }

    /// <summary>
    /// The fighter's title draws
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TitleDraws")]
    public int? TitleDraws { get; init; }

    /// <summary>
    /// The fighter's overall career stats
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CareerStats")]
    public CareerStatFighter? CareerStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
