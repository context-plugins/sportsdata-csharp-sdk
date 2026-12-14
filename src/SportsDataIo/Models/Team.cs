using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Team
{
    /// <summary>
    /// Abbreviation [Key] of the team (e.g. PHI; NE; IND; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The auto-generated unique ID of the Team; that avoids collisions with PlayerIDs. This is useful when combining players and fantasy defenses to create fantasy teams
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The city/location of the team (e.g. Minnesota; Philadelphia; New England; Indianapolis; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The mascot of the team (e.g. Eagles; Patriots; Colts; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The conference of the team (e.g. AFC or NFC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The division of the team (e.g. East, North, South, West)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// The full name of the team (e.g. New England Patriots)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// The unique ID of the team's current home stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// The bye week of the team in the upcoming or current regular season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ByeWeek")]
    public int? ByeWeek { get; init; }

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
    /// The current head coach of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeadCoach")]
    public string? HeadCoach { get; init; }

    /// <summary>
    /// The current offensive coordinator of the team. Note: field will be NULL if team doesn't have an OFF coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveCoordinator")]
    public string? OffensiveCoordinator { get; init; }

    /// <summary>
    /// The current offensive coordinator of the team. Note: field will be NULL if team doesn't have an DEF coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveCoordinator")]
    public string? DefensiveCoordinator { get; init; }

    /// <summary>
    /// The current special teams coordinator of the team. Note: field will be NULL if team doesn't have an ST coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsCoach")]
    public string? SpecialTeamsCoach { get; init; }

    /// <summary>
    /// The offensive scheme this team runs (PRO, 2TE, 3WR).  This is decided at our discretion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveScheme")]
    public string? OffensiveScheme { get; init; }

    /// <summary>
    /// The current defensive scheme this team runs (3-4, 4-3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveScheme")]
    public string? DefensiveScheme { get; init; }

    /// <summary>
    /// The team's DEF/ST salary for the upcoming week in accordance with a $50,000 salary cap. This is used for daily fantasy sports salary cap contests. Salaries represent those published by DraftKings. When DraftKings doesn't publish a salary for a given game; the most recent DraftKings salary is used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingSalary")]
    public int? UpcomingSalary { get; init; }

    /// <summary>
    /// The opponent team the team is playing against in the upcoming week
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingOpponent")]
    public string? UpcomingOpponent { get; init; }

    /// <summary>
    /// The team's upcoming opponent's rank in DEF/ST fantasy points allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingOpponentRank")]
    public int? UpcomingOpponentRank { get; init; }

    /// <summary>
    /// The team's upcoming opponent's rank in DEF/ST fantasy points allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingOpponentPositionRank")]
    public int? UpcomingOpponentPositionRank { get; init; }

    /// <summary>
    /// The team's DEF/ST DraftKings salary for the upcoming week. Note: We recommend using our new DFS endpoints instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingFanDuelSalary")]
    public int? UpcomingFanDuelSalary { get; init; }

    /// <summary>
    /// The team's DEF/ST DraftKings salary for the upcoming week. Note: We recommend using our new DFS endpoints instead
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingDraftKingsSalary")]
    public int? UpcomingDraftKingsSalary { get; init; }

    /// <summary>
    /// The team's DEF/ST Yahoo salary for the upcoming week
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingYahooSalary")]
    public int? UpcomingYahooSalary { get; init; }

    /// <summary>
    /// The team's primary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryColor")]
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// The team's secondary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryColor")]
    public string? SecondaryColor { get; init; }

    /// <summary>
    /// The team's tertiary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TertiaryColor")]
    public string? TertiaryColor { get; init; }

    /// <summary>
    /// The team's quaternary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuaternaryColor")]
    public string? QuaternaryColor { get; init; }

    /// <summary>
    /// The link to the team's logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaLogoUrl")]
    public string? WikipediaLogoUrl { get; init; }

    /// <summary>
    /// The link to the team's wordmark logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaWordMarkUrl")]
    public string? WikipediaWordMarkUrl { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Team's D/ST name on DraftKings daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsName")]
    public string? DraftKingsName { get; init; }

    /// <summary>
    /// Team's D/ST player ID on DraftKings daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPlayerID")]
    public int? DraftKingsPlayerId { get; init; }

    /// <summary>
    /// Team's D/ST name on FanDuel daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelName")]
    public string? FanDuelName { get; init; }

    /// <summary>
    /// Team's DST player ID on FanDuel daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPlayerID")]
    public int? FanDuelPlayerId { get; init; }

    /// <summary>
    /// Team's D/ST name on daily FantasyDraft daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftName")]
    public string? FantasyDraftName { get; init; }

    /// <summary>
    /// Team's D/ST player ID on daily FantasyDraft daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPlayerID")]
    public int? FantasyDraftPlayerId { get; init; }

    /// <summary>
    /// Team's D/ST name on Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooName")]
    public string? YahooName { get; init; }

    /// <summary>
    /// Team's D/ST player ID on Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPlayerID")]
    public int? YahooPlayerId { get; init; }

    /// <summary>
    /// The details of this team's home stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumDetails")]
    public StadiumTeam? StadiumDetails { get; init; }

    /// <summary>
    /// The average draft position of the team (DST) in 2 Quarterback leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition2QB")]
    public double? AverageDraftPosition2Qb { get; init; }

    /// <summary>
    /// The average draft position of this team (DST) in dynasty leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionDynasty")]
    public double? AverageDraftPositionDynasty { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
