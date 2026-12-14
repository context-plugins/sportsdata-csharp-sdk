using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamSeasonCfbApi
{
    /// <summary>
    /// The unique ID of the stats associated with the team in this season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatID")]
    public int? StatId { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The college football season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The team's full name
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
    /// Total number of wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// The total number of losses by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// Total points scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsFor")]
    public int? PointsFor { get; init; }

    /// <summary>
    /// Total points scored against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAgainst")]
    public int? PointsAgainst { get; init; }

    /// <summary>
    /// The total number of conference wins by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceWins")]
    public int? ConferenceWins { get; init; }

    /// <summary>
    /// The total number of conference losses by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceLosses")]
    public int? ConferenceLosses { get; init; }

    /// <summary>
    /// Total conference points scored by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferencePointsFor")]
    public int? ConferencePointsFor { get; init; }

    /// <summary>
    /// Total conference points against the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferencePointsAgainst")]
    public int? ConferencePointsAgainst { get; init; }

    /// <summary>
    /// Total home wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeWins")]
    public int? HomeWins { get; init; }

    /// <summary>
    /// Total home losses by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLosses")]
    public int? HomeLosses { get; init; }

    /// <summary>
    /// Total road wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoadWins")]
    public int? RoadWins { get; init; }

    /// <summary>
    /// Total road losses by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoadLosses")]
    public int? RoadLosses { get; init; }

    /// <summary>
    /// The current winning or losing streak of the team in the season. A positive number indicates a winning streak, and a negative number indicates a losing streak.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streak")]
    public int? Streak { get; init; }

    /// <summary>
    /// Total points scored by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    /// <summary>
    /// Total points scored by the opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScore")]
    public int? OpponentScore { get; init; }

    /// <summary>
    /// Total first downs converted by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstDowns")]
    public int? FirstDowns { get; init; }

    /// <summary>
    /// Total third down conversions by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownConversions")]
    public int? ThirdDownConversions { get; init; }

    /// <summary>
    /// Total third down attempts by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownAttempts")]
    public int? ThirdDownAttempts { get; init; }

    /// <summary>
    /// Total fourth down conversions by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownConversions")]
    public int? FourthDownConversions { get; init; }

    /// <summary>
    /// Total fourth down attempts by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownAttempts")]
    public int? FourthDownAttempts { get; init; }

    /// <summary>
    /// Total penalties committed by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Penalties")]
    public int? Penalties { get; init; }

    /// <summary>
    /// Total penalties yards enforced against the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyYards")]
    public int? PenaltyYards { get; init; }

    /// <summary>
    /// Total number of minutes the team possessed the ball for in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOfPossessionMinutes")]
    public int? TimeOfPossessionMinutes { get; init; }

    /// <summary>
    /// Total number of seconds the team possessed the ball for in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOfPossessionSeconds")]
    public int? TimeOfPossessionSeconds { get; init; }

    /// <summary>
    /// A globally unique ID for the team. Note: This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// This field is deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceRank")]
    public int? ConferenceRank { get; init; }

    /// <summary>
    /// This field is deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionRank")]
    public int? DivisionRank { get; init; }

    /// <summary>
    /// The updated date and time of the stat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The date and time of the created stat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// Indicates whether or not a player has recorded any stats for a given game.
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
    /// Total passing attempts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingAttempts")]
    public double? PassingAttempts { get; init; }

    /// <summary>
    /// Total passing completions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletions")]
    public double? PassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYards")]
    public double? PassingYards { get; init; }

    /// <summary>
    /// Total passing completion percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletionPercentage")]
    public double? PassingCompletionPercentage { get; init; }

    /// <summary>
    /// Total passing yards per attempts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerAttempt")]
    public double? PassingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total passing yards per completion
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerCompletion")]
    public double? PassingYardsPerCompletion { get; init; }

    /// <summary>
    /// Total passing touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingTouchdowns")]
    public double? PassingTouchdowns { get; init; }

    /// <summary>
    /// Total passing interceptions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptions")]
    public double? PassingInterceptions { get; init; }

    /// <summary>
    /// Total passing rating
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingRating")]
    public double? PassingRating { get; init; }

    /// <summary>
    /// Total rushing attempts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingAttempts")]
    public double? RushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYards")]
    public double? RushingYards { get; init; }

    /// <summary>
    /// Total rushing yards per attempt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYardsPerAttempt")]
    public double? RushingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total rushing touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingTouchdowns")]
    public double? RushingTouchdowns { get; init; }

    /// <summary>
    /// Longest rushing attempt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingLong")]
    public double? RushingLong { get; init; }

    /// <summary>
    /// Total receptions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Receptions")]
    public double? Receptions { get; init; }

    /// <summary>
    /// Total receiving yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYards")]
    public double? ReceivingYards { get; init; }

    /// <summary>
    /// Total receiving yards per reception
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYardsPerReception")]
    public double? ReceivingYardsPerReception { get; init; }

    /// <summary>
    /// Total receiving touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTouchdowns")]
    public double? ReceivingTouchdowns { get; init; }

    /// <summary>
    /// Long receiving reception
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingLong")]
    public double? ReceivingLong { get; init; }

    /// <summary>
    /// Total punt returns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public double? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public double? PuntReturnYards { get; init; }

    /// <summary>
    /// Total punt return yards per attempt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYardsPerAttempt")]
    public double? PuntReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total punt return touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public double? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest punt return
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public double? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kick returns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public double? KickReturns { get; init; }

    /// <summary>
    /// Total kick return yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public double? KickReturnYards { get; init; }

    /// <summary>
    /// Total kick return yards per attempt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYardsPerAttempt")]
    public double? KickReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total kick return touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public double? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public double? KickReturnLong { get; init; }

    /// <summary>
    /// Total punts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Punts")]
    public double? Punts { get; init; }

    /// <summary>
    /// Total punt yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntYards")]
    public double? PuntYards { get; init; }

    /// <summary>
    /// Total punt average
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntAverage")]
    public double? PuntAverage { get; init; }

    /// <summary>
    /// Longest punt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntLong")]
    public double? PuntLong { get; init; }

    /// <summary>
    /// Total field goals attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsAttempted")]
    public double? FieldGoalsAttempted { get; init; }

    /// <summary>
    /// Total field goals made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public double? FieldGoalsMade { get; init; }

    /// <summary>
    /// Total field goal percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalPercentage")]
    public double? FieldGoalPercentage { get; init; }

    /// <summary>
    /// Longest field goal made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsLongestMade")]
    public double? FieldGoalsLongestMade { get; init; }

    /// <summary>
    /// Total extra points attempted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsAttempted")]
    public double? ExtraPointsAttempted { get; init; }

    /// <summary>
    /// Total extra points made
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsMade")]
    public double? ExtraPointsMade { get; init; }

    /// <summary>
    /// Total interceptions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total interception return yards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public double? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total interception return touchdowns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public double? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total Solo Tackles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public double? SoloTackles { get; init; }

    /// <summary>
    /// Total Assisted Tackles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public double? AssistedTackles { get; init; }

    /// <summary>
    /// Total Tackles for a loss of yardage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public double? TacklesForLoss { get; init; }

    /// <summary>
    /// Total Quarterback Sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total Passes Defended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public double? PassesDefended { get; init; }

    /// <summary>
    /// Total Fumble Recoveries
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public double? FumblesRecovered { get; init; }

    /// <summary>
    /// Total Fumbles Recovered and returned for a touchdown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public double? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total Quarterback Hurries. NOTE: This field is deprecated as of 2021.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHurries")]
    public double? QuarterbackHurries { get; init; }

    /// <summary>
    /// Total Fumbles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fumbles")]
    public double? Fumbles { get; init; }

    /// <summary>
    /// Total Fumbles Lost
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesLost")]
    public double? FumblesLost { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
