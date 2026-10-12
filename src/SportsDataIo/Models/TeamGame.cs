using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamGame
{
    /// <summary>
    /// A 9 digit unique code identifying the game that this record corresponds to. The GameID is composed of Season; SeasonType; Week and HomeTeam. Note: This value will be NULL for bye weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameKey")]
    public string? GameKey { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public string? Date { get; init; }

    /// <summary>
    /// The type of season that this team corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The NFL week of the game (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to 4). For seasons prior to 2021 there will be 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// Whether the team is home or away
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

    /// <summary>
    /// The final score of the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    /// <summary>
    /// The final score of the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScore")]
    public int? OpponentScore { get; init; }

    /// <summary>
    /// The total points scored by both teams in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public int? TotalScore { get; init; }

    /// <summary>
    /// Stadium of the event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stadium")]
    public string? Stadium { get; init; }

    /// <summary>
    /// The playing surface of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayingSurface")]
    public string? PlayingSurface { get; init; }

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
    /// The total points line (over/under) for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnder")]
    public double? OverUnder { get; init; }

    /// <summary>
    /// The oddsmaker point spread at game start from the perspective of the team (negative numbers indicate the HomeTeam is favored; positive numbers indicate the AwayTeam is favored)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointSpread")]
    public double? PointSpread { get; init; }

    /// <summary>
    /// Points scored during Quarter 1 for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreQuarter1")]
    public int? ScoreQuarter1 { get; init; }

    /// <summary>
    /// Points scored during Quarter 2 for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreQuarter2")]
    public int? ScoreQuarter2 { get; init; }

    /// <summary>
    /// Points scored during Quarter 3 for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreQuarter3")]
    public int? ScoreQuarter3 { get; init; }

    /// <summary>
    /// Points scored during Quarter 4 for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreQuarter4")]
    public int? ScoreQuarter4 { get; init; }

    /// <summary>
    /// Points scored during overtime for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreOvertime")]
    public int? ScoreOvertime { get; init; }

    /// <summary>
    /// Total time of possession (minutes) by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOfPossessionMinutes")]
    public int? TimeOfPossessionMinutes { get; init; }

    /// <summary>
    /// Total time of possession (seconds) by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOfPossessionSeconds")]
    public int? TimeOfPossessionSeconds { get; init; }

    /// <summary>
    /// Total time of possession by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOfPossession")]
    public string? TimeOfPossession { get; init; }

    /// <summary>
    /// Total first downs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstDowns")]
    public int? FirstDowns { get; init; }

    /// <summary>
    /// Total rushing first downs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstDownsByRushing")]
    public int? FirstDownsByRushing { get; init; }

    /// <summary>
    /// Total passing first downs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstDownsByPassing")]
    public int? FirstDownsByPassing { get; init; }

    /// <summary>
    /// Total first downs by opponent's penalty by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstDownsByPenalty")]
    public int? FirstDownsByPenalty { get; init; }

    /// <summary>
    /// Number of offensive plays run by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensivePlays")]
    public int? OffensivePlays { get; init; }

    /// <summary>
    /// Total offensive yards gained by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveYards")]
    public int? OffensiveYards { get; init; }

    /// <summary>
    /// Average yards gained per offensive play by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveYardsPerPlay")]
    public double? OffensiveYardsPerPlay { get; init; }

    /// <summary>
    /// Total touchdowns scored by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Touchdowns")]
    public int? Touchdowns { get; init; }

    /// <summary>
    /// Total rushing attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingAttempts")]
    public int? RushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYards")]
    public int? RushingYards { get; init; }

    /// <summary>
    /// Total rushing yards per attempt by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYardsPerAttempt")]
    public double? RushingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total rushing touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingTouchdowns")]
    public int? RushingTouchdowns { get; init; }

    /// <summary>
    /// Total passes thrown by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingAttempts")]
    public int? PassingAttempts { get; init; }

    /// <summary>
    /// Total passes completed by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletions")]
    public int? PassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYards")]
    public int? PassingYards { get; init; }

    /// <summary>
    /// Total passing touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingTouchdowns")]
    public int? PassingTouchdowns { get; init; }

    /// <summary>
    /// Total interceptions thrown by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptions")]
    public int? PassingInterceptions { get; init; }

    /// <summary>
    /// Total average passing yards per attempt by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerAttempt")]
    public double? PassingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total average passing yards per completion by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerCompletion")]
    public double? PassingYardsPerCompletion { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletionPercentage")]
    public double? CompletionPercentage { get; init; }

    /// <summary>
    /// The team's passer rating in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PasserRating")]
    public double? PasserRating { get; init; }

    /// <summary>
    /// Total third down attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownAttempts")]
    public int? ThirdDownAttempts { get; init; }

    /// <summary>
    /// Total percentage of third downs converted by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownConversions")]
    public int? ThirdDownConversions { get; init; }

    /// <summary>
    /// Percentage of third downs converted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownPercentage")]
    public double? ThirdDownPercentage { get; init; }

    /// <summary>
    /// Total fourth down attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownAttempts")]
    public int? FourthDownAttempts { get; init; }

    /// <summary>
    /// Total fourth down conversions by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownConversions")]
    public int? FourthDownConversions { get; init; }

    /// <summary>
    /// Percentage of fourth downs converted by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownPercentage")]
    public double? FourthDownPercentage { get; init; }

    /// <summary>
    /// Total red zone opportunities by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedZoneAttempts")]
    public int? RedZoneAttempts { get; init; }

    /// <summary>
    /// Total red zone opportunities converted into touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedZoneConversions")]
    public int? RedZoneConversions { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalToGoAttempts")]
    public int? GoalToGoAttempts { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalToGoConversions")]
    public int? GoalToGoConversions { get; init; }

    /// <summary>
    /// Total punt and defensive return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnYards")]
    public int? ReturnYards { get; init; }

    /// <summary>
    /// Total penalties committed by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Penalties")]
    public int? Penalties { get; init; }

    /// <summary>
    /// Total penalty yards enforced against the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyYards")]
    public int? PenaltyYards { get; init; }

    /// <summary>
    /// Total fumbles by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fumbles")]
    public int? Fumbles { get; init; }

    /// <summary>
    /// Total fumbles lost by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesLost")]
    public int? FumblesLost { get; init; }

    /// <summary>
    /// Total number of sacks allowed by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimesSacked")]
    public int? TimesSacked { get; init; }

    /// <summary>
    /// Total sack yards allowed by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimesSackedYards")]
    public int? TimesSackedYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the team in the game. Note: This is a defensive stat that includes sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHits")]
    public int? QuarterbackHits { get; init; }

    /// <summary>
    /// Total tackles for loss by the team in the game. Note: These are tackles behind the line of scrimmage for loss of yards (including sacks)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public int? TacklesForLoss { get; init; }

    /// <summary>
    /// Total defensive safeties scored by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public int? Safeties { get; init; }

    /// <summary>
    /// Total number of punts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Punts")]
    public int? Punts { get; init; }

    /// <summary>
    /// Total punt yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntYards")]
    public int? PuntYards { get; init; }

    /// <summary>
    /// The average number of yards per punt by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntAverage")]
    public double? PuntAverage { get; init; }

    /// <summary>
    /// Total number of giveaways by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Giveaways")]
    public int? Giveaways { get; init; }

    /// <summary>
    /// Total takeaways by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Takeaways")]
    public int? Takeaways { get; init; }

    /// <summary>
    /// Total turnover differential (takeaways minus giveaways) by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TurnoverDifferential")]
    public int? TurnoverDifferential { get; init; }

    /// <summary>
    /// Points scored during Quarter 1 for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScoreQuarter1")]
    public int? OpponentScoreQuarter1 { get; init; }

    /// <summary>
    /// Points scored during Quarter 2 for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScoreQuarter2")]
    public int? OpponentScoreQuarter2 { get; init; }

    /// <summary>
    /// Points scored during Quarter 3 for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScoreQuarter3")]
    public int? OpponentScoreQuarter3 { get; init; }

    /// <summary>
    /// Points scored during Quarter 4 for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScoreQuarter4")]
    public int? OpponentScoreQuarter4 { get; init; }

    /// <summary>
    /// Points scored during overtime for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentScoreOvertime")]
    public int? OpponentScoreOvertime { get; init; }

    /// <summary>
    /// Total time of possession minutes for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimeOfPossessionMinutes")]
    public int? OpponentTimeOfPossessionMinutes { get; init; }

    /// <summary>
    /// Total time of possession seconds for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimeOfPossessionSeconds")]
    public int? OpponentTimeOfPossessionSeconds { get; init; }

    /// <summary>
    /// Total time of possession for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimeOfPossession")]
    public string? OpponentTimeOfPossession { get; init; }

    /// <summary>
    /// Total first downs converted by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFirstDowns")]
    public int? OpponentFirstDowns { get; init; }

    /// <summary>
    /// Total rushing first downs by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFirstDownsByRushing")]
    public int? OpponentFirstDownsByRushing { get; init; }

    /// <summary>
    /// Total passing first downs converted by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFirstDownsByPassing")]
    public int? OpponentFirstDownsByPassing { get; init; }

    /// <summary>
    /// Total first downs by penalty for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFirstDownsByPenalty")]
    public int? OpponentFirstDownsByPenalty { get; init; }

    /// <summary>
    /// Total offensive plays by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentOffensivePlays")]
    public int? OpponentOffensivePlays { get; init; }

    /// <summary>
    /// Total offensive yards gained by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentOffensiveYards")]
    public int? OpponentOffensiveYards { get; init; }

    /// <summary>
    /// Average yards gained per offensive play by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentOffensiveYardsPerPlay")]
    public double? OpponentOffensiveYardsPerPlay { get; init; }

    /// <summary>
    /// Total touchdowns scored by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTouchdowns")]
    public int? OpponentTouchdowns { get; init; }

    /// <summary>
    /// Total rushing attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRushingAttempts")]
    public int? OpponentRushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRushingYards")]
    public int? OpponentRushingYards { get; init; }

    /// <summary>
    /// Average rushing yards gained per attempt by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRushingYardsPerAttempt")]
    public double? OpponentRushingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total rushing touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRushingTouchdowns")]
    public int? OpponentRushingTouchdowns { get; init; }

    /// <summary>
    /// Total passes thrown by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingAttempts")]
    public int? OpponentPassingAttempts { get; init; }

    /// <summary>
    /// Total passing completions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingCompletions")]
    public int? OpponentPassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingYards")]
    public int? OpponentPassingYards { get; init; }

    /// <summary>
    /// Total passing touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingTouchdowns")]
    public int? OpponentPassingTouchdowns { get; init; }

    /// <summary>
    /// Total interceptions thrown by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingInterceptions")]
    public int? OpponentPassingInterceptions { get; init; }

    /// <summary>
    /// Average passing yards gained per attempt by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingYardsPerAttempt")]
    public double? OpponentPassingYardsPerAttempt { get; init; }

    /// <summary>
    /// Average passing yards gained per completion by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingYardsPerCompletion")]
    public double? OpponentPassingYardsPerCompletion { get; init; }

    /// <summary>
    /// Total completion percentage of the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentCompletionPercentage")]
    public double? OpponentCompletionPercentage { get; init; }

    /// <summary>
    /// Total passer rating by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPasserRating")]
    public double? OpponentPasserRating { get; init; }

    /// <summary>
    /// Total third down attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentThirdDownAttempts")]
    public int? OpponentThirdDownAttempts { get; init; }

    /// <summary>
    /// Total third down conversions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentThirdDownConversions")]
    public int? OpponentThirdDownConversions { get; init; }

    /// <summary>
    /// Total third down percentage by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentThirdDownPercentage")]
    public double? OpponentThirdDownPercentage { get; init; }

    /// <summary>
    /// Total fourth downs attempted by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFourthDownAttempts")]
    public int? OpponentFourthDownAttempts { get; init; }

    /// <summary>
    /// Total fourth downs converted by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFourthDownConversions")]
    public int? OpponentFourthDownConversions { get; init; }

    /// <summary>
    /// Total fourth down conversion percentage by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFourthDownPercentage")]
    public double? OpponentFourthDownPercentage { get; init; }

    /// <summary>
    /// Total red zone opportunities by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRedZoneAttempts")]
    public int? OpponentRedZoneAttempts { get; init; }

    /// <summary>
    /// Total red zone opportunities converted to touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRedZoneConversions")]
    public int? OpponentRedZoneConversions { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentGoalToGoAttempts")]
    public int? OpponentGoalToGoAttempts { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentGoalToGoConversions")]
    public int? OpponentGoalToGoConversions { get; init; }

    /// <summary>
    /// Total punt and defensive return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentReturnYards")]
    public int? OpponentReturnYards { get; init; }

    /// <summary>
    /// Total penalties enforced against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPenalties")]
    public int? OpponentPenalties { get; init; }

    /// <summary>
    /// Total penalty yards enforced against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPenaltyYards")]
    public int? OpponentPenaltyYards { get; init; }

    /// <summary>
    /// Total offensive fumbles by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumbles")]
    public int? OpponentFumbles { get; init; }

    /// <summary>
    /// Total fumbles lost by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumblesLost")]
    public int? OpponentFumblesLost { get; init; }

    /// <summary>
    /// Total sacks allowed by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimesSacked")]
    public int? OpponentTimesSacked { get; init; }

    /// <summary>
    /// Total yards as a result of a sack allowed by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimesSackedYards")]
    public int? OpponentTimesSackedYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentQuarterbackHits")]
    public int? OpponentQuarterbackHits { get; init; }

    /// <summary>
    /// Total tackles for loss by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTacklesForLoss")]
    public int? OpponentTacklesForLoss { get; init; }

    /// <summary>
    /// Total safeties recorded by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentSafeties")]
    public int? OpponentSafeties { get; init; }

    /// <summary>
    /// Total punts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPunts")]
    public int? OpponentPunts { get; init; }

    /// <summary>
    /// Total punt yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntYards")]
    public int? OpponentPuntYards { get; init; }

    /// <summary>
    /// Average number of yards per punt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntAverage")]
    public double? OpponentPuntAverage { get; init; }

    /// <summary>
    /// Total giveaways by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentGiveaways")]
    public int? OpponentGiveaways { get; init; }

    /// <summary>
    /// Total takeaways by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTakeaways")]
    public int? OpponentTakeaways { get; init; }

    /// <summary>
    /// Total turnover differential by the opponent team in the game (takeaways minus giveaways)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTurnoverDifferential")]
    public int? OpponentTurnoverDifferential { get; init; }

    /// <summary>
    /// Total percentage of red zone opportunities converted into touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedZonePercentage")]
    public double? RedZonePercentage { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoalToGoPercentage")]
    public double? GoalToGoPercentage { get; init; }

    /// <summary>
    /// The quarterback hits differential of the team in the game. Note: Determined by hits on opposing quarterback minus hits on own quarterback
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHitsDifferential")]
    public int? QuarterbackHitsDifferential { get; init; }

    /// <summary>
    /// Total tackles for loss differential by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLossDifferential")]
    public int? TacklesForLossDifferential { get; init; }

    /// <summary>
    /// Total sack differential of the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackSacksDifferential")]
    public int? QuarterbackSacksDifferential { get; init; }

    /// <summary>
    /// Total percentage of plays defended that resulted in a tackle for loss by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLossPercentage")]
    public double? TacklesForLossPercentage { get; init; }

    /// <summary>
    /// Total percentage of opposing quarterback dropbacks that resulted in a quarterback hit by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHitsPercentage")]
    public double? QuarterbackHitsPercentage { get; init; }

    /// <summary>
    /// Total percentage of drop backs that resulted in a sack by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimesSackedPercentage")]
    public double? TimesSackedPercentage { get; init; }

    /// <summary>
    /// Percentage of opponent's red zone opportunities converted into touchdowns in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRedZonePercentage")]
    public double? OpponentRedZonePercentage { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentGoalToGoPercentage")]
    public double? OpponentGoalToGoPercentage { get; init; }

    /// <summary>
    /// Total quarterback hits differential by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentQuarterbackHitsDifferential")]
    public int? OpponentQuarterbackHitsDifferential { get; init; }

    /// <summary>
    /// Total tackles for loss differential by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTacklesForLossDifferential")]
    public int? OpponentTacklesForLossDifferential { get; init; }

    /// <summary>
    /// Total quarterback sacks differential by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentQuarterbackSacksDifferential")]
    public int? OpponentQuarterbackSacksDifferential { get; init; }

    /// <summary>
    /// Total percentage of tackles for loss by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTacklesForLossPercentage")]
    public double? OpponentTacklesForLossPercentage { get; init; }

    /// <summary>
    /// Total quarterback hits percentage by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentQuarterbackHitsPercentage")]
    public double? OpponentQuarterbackHitsPercentage { get; init; }

    /// <summary>
    /// Total percentage of dropbacks that resulted in a sack allowed by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTimesSackedPercentage")]
    public double? OpponentTimesSackedPercentage { get; init; }

    /// <summary>
    /// Total number of kickoffs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kickoffs")]
    public int? Kickoffs { get; init; }

    /// <summary>
    /// Total kickoffs that went into the end zone by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickoffsInEndZone")]
    public int? KickoffsInEndZone { get; init; }

    /// <summary>
    /// Total kickoffs that resulted in touchbacks by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickoffTouchbacks")]
    public int? KickoffTouchbacks { get; init; }

    /// <summary>
    /// Total punts by the team that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntsHadBlocked")]
    public int? PuntsHadBlocked { get; init; }

    /// <summary>
    /// The average net yards per punt by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntNetAverage")]
    public double? PuntNetAverage { get; init; }

    /// <summary>
    /// Total extra point kick attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointKickingAttempts")]
    public int? ExtraPointKickingAttempts { get; init; }

    /// <summary>
    /// Total extra point kicks made by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointKickingConversions")]
    public int? ExtraPointKickingConversions { get; init; }

    /// <summary>
    /// Total extra point kick attempts by the team that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsHadBlocked")]
    public int? ExtraPointsHadBlocked { get; init; }

    /// <summary>
    /// Total two point conversions passing conversions by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointPassingAttempts")]
    public int? ExtraPointPassingAttempts { get; init; }

    /// <summary>
    /// Total two point conversions passing conversions by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointPassingConversions")]
    public int? ExtraPointPassingConversions { get; init; }

    /// <summary>
    /// Total two point conversion rushing attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointRushingAttempts")]
    public int? ExtraPointRushingAttempts { get; init; }

    /// <summary>
    /// Total two point conversion rushing conversions in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointRushingConversions")]
    public int? ExtraPointRushingConversions { get; init; }

    /// <summary>
    /// Total field goal attempts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalAttempts")]
    public int? FieldGoalAttempts { get; init; }

    /// <summary>
    /// Total field goals made by the team in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public int? FieldGoalsMade { get; init; }

    /// <summary>
    /// Total field goals by the team that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsHadBlocked")]
    public int? FieldGoalsHadBlocked { get; init; }

    /// <summary>
    /// Total punt returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public int? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public int? PuntReturnYards { get; init; }

    /// <summary>
    /// Total kickoff returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public int? KickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public int? KickReturnYards { get; init; }

    /// <summary>
    /// Total defensive interception returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturns")]
    public int? InterceptionReturns { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public int? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total kickoffs by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickoffs")]
    public int? OpponentKickoffs { get; init; }

    /// <summary>
    /// Total kickoffs that went into the end zone by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickoffsInEndZone")]
    public int? OpponentKickoffsInEndZone { get; init; }

    /// <summary>
    /// Total kickoffs that resulted in touchbacks by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickoffTouchbacks")]
    public int? OpponentKickoffTouchbacks { get; init; }

    /// <summary>
    /// Total punt yard that were blocked for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntsHadBlocked")]
    public int? OpponentPuntsHadBlocked { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntNetAverage")]
    public double? OpponentPuntNetAverage { get; init; }

    /// <summary>
    /// Total extra point kick attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointKickingAttempts")]
    public int? OpponentExtraPointKickingAttempts { get; init; }

    /// <summary>
    /// Total extra point kicks made by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointKickingConversions")]
    public int? OpponentExtraPointKickingConversions { get; init; }

    /// <summary>
    /// Total extra point kick attempts that were blocked against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointsHadBlocked")]
    public int? OpponentExtraPointsHadBlocked { get; init; }

    /// <summary>
    /// Total two point conversion passing attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointPassingAttempts")]
    public int? OpponentExtraPointPassingAttempts { get; init; }

    /// <summary>
    /// Total two point conversion passing conversions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointPassingConversions")]
    public int? OpponentExtraPointPassingConversions { get; init; }

    /// <summary>
    /// Total two point conversion rushing attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointRushingAttempts")]
    public int? OpponentExtraPointRushingAttempts { get; init; }

    /// <summary>
    /// Total two point conversion rushing conversions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointRushingConversions")]
    public int? OpponentExtraPointRushingConversions { get; init; }

    /// <summary>
    /// Total field goal attempts by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalAttempts")]
    public int? OpponentFieldGoalAttempts { get; init; }

    /// <summary>
    /// Total field goals made by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalsMade")]
    public int? OpponentFieldGoalsMade { get; init; }

    /// <summary>
    /// Total blocked field goals against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalsHadBlocked")]
    public int? OpponentFieldGoalsHadBlocked { get; init; }

    /// <summary>
    /// Total punt returns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntReturns")]
    public int? OpponentPuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntReturnYards")]
    public int? OpponentPuntReturnYards { get; init; }

    /// <summary>
    /// Total kickoff returns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickReturns")]
    public int? OpponentKickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickReturnYards")]
    public int? OpponentKickReturnYards { get; init; }

    /// <summary>
    /// Total defensive interceptions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentInterceptionReturns")]
    public int? OpponentInterceptionReturns { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentInterceptionReturnYards")]
    public int? OpponentInterceptionReturnYards { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public int? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public int? AssistedTackles { get; init; }

    /// <summary>
    /// Total defensive sacks by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public int? Sacks { get; init; }

    /// <summary>
    /// Total defensive sack yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public int? SackYards { get; init; }

    /// <summary>
    /// Total passes defended by the team's defense in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public int? PassesDefended { get; init; }

    /// <summary>
    /// Total fumbles forced on defense by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public int? FumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public int? FumblesRecovered { get; init; }

    /// <summary>
    /// Total fumble return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public int? FumbleReturnYards { get; init; }

    /// <summary>
    /// Total fumble return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public int? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interception return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public int? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks by the team in the game. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKicks")]
    public int? BlockedKicks { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public int? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// The longest punt return by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public int? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public int? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public int? KickReturnLong { get; init; }

    /// <summary>
    /// Total blocked kick recovery return yards for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public int? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total blocked kick recovery return touchdowns for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public int? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return yards by the team in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public int? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the team in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public int? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// The net yards of the punts by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntNetYards")]
    public int? PuntNetYards { get; init; }

    /// <summary>
    /// Total defensive solo tackles by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentSoloTackles")]
    public int? OpponentSoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentAssistedTackles")]
    public int? OpponentAssistedTackles { get; init; }

    /// <summary>
    /// Total defensive sacks by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentSacks")]
    public int? OpponentSacks { get; init; }

    /// <summary>
    /// Total defensive sack yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentSackYards")]
    public int? OpponentSackYards { get; init; }

    /// <summary>
    /// Total passes defended by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassesDefended")]
    public int? OpponentPassesDefended { get; init; }

    /// <summary>
    /// Total defensive fumbles forced by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumblesForced")]
    public int? OpponentFumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumblesRecovered")]
    public int? OpponentFumblesRecovered { get; init; }

    /// <summary>
    /// Total defensive fumbles return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumbleReturnYards")]
    public int? OpponentFumbleReturnYards { get; init; }

    /// <summary>
    /// Total defensive fumbles return touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFumbleReturnTouchdowns")]
    public int? OpponentFumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interception touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentInterceptionReturnTouchdowns")]
    public int? OpponentInterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentBlockedKicks")]
    public int? OpponentBlockedKicks { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntReturnTouchdowns")]
    public int? OpponentPuntReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest punt return by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntReturnLong")]
    public int? OpponentPuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickReturnTouchdowns")]
    public int? OpponentKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickReturnLong")]
    public int? OpponentKickReturnLong { get; init; }

    /// <summary>
    /// Total blocked kick return yards by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentBlockedKickReturnYards")]
    public int? OpponentBlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total blocked kick return touchdowns by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentBlockedKickReturnTouchdowns")]
    public int? OpponentBlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return yards by the opponent team in the game. Note: Excludes blocked field goals (only for straight misses that are returned)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalReturnYards")]
    public int? OpponentFieldGoalReturnYards { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the opponent team in the game. Note: Excludes blocked field goals (only for straight misses that are returned)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalReturnTouchdowns")]
    public int? OpponentFieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntNetYards")]
    public int? OpponentPuntNetYards { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsGameOver")]
    public bool? IsGameOver { get; init; }

    /// <summary>
    /// The full name of the team (e.g. New England Patriots; Los Angeles Chargers)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamName")]
    public string? TeamName { get; init; }

    /// <summary>
    /// The day of the week this game was played on (e.g. Sunday; Monday; Thursday)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayOfWeek")]
    public string? DayOfWeek { get; init; }

    /// <summary>
    /// Total number of times the team dropped back to pass in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingDropbacks")]
    public int? PassingDropbacks { get; init; }

    /// <summary>
    /// Total passing dropbacks by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingDropbacks")]
    public int? OpponentPassingDropbacks { get; init; }

    /// <summary>
    /// Unique ID of this TeamGame record (subject to change; although it very rarely does). For a guaranteed static ID; use a combination of GameKey and Team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGameID")]
    public int? TeamGameId { get; init; }

    /// <summary>
    /// The team's total point differential in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointDifferential")]
    public int? PointDifferential { get; init; }

    /// <summary>
    /// The team's percentage of passes that were intercepted by the defense in the game. Note: This refers to the offensive team's passes that were intercepted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptionPercentage")]
    public double? PassingInterceptionPercentage { get; init; }

    /// <summary>
    /// The average punt return yardage for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnAverage")]
    public double? PuntReturnAverage { get; init; }

    /// <summary>
    /// Average kick return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnAverage")]
    public double? KickReturnAverage { get; init; }

    /// <summary>
    /// Team's percentage of extra points made in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointPercentage")]
    public double? ExtraPointPercentage { get; init; }

    /// <summary>
    /// Team's percentage of field goals made in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalPercentage")]
    public double? FieldGoalPercentage { get; init; }

    /// <summary>
    /// Percentage of passes that were intercepted against the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPassingInterceptionPercentage")]
    public double? OpponentPassingInterceptionPercentage { get; init; }

    /// <summary>
    /// Punt return average of the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPuntReturnAverage")]
    public double? OpponentPuntReturnAverage { get; init; }

    /// <summary>
    /// Kick return average of the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentKickReturnAverage")]
    public double? OpponentKickReturnAverage { get; init; }

    /// <summary>
    /// Total extra point percentage by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentExtraPointPercentage")]
    public double? OpponentExtraPointPercentage { get; init; }

    /// <summary>
    /// Total field goal percentage by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentFieldGoalPercentage")]
    public double? OpponentFieldGoalPercentage { get; init; }

    /// <summary>
    /// The team's penalty yard differential in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyYardDifferential")]
    public int? PenaltyYardDifferential { get; init; }

    /// <summary>
    /// Punt return yard differential for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYardDifferential")]
    public int? PuntReturnYardDifferential { get; init; }

    /// <summary>
    /// Total kick return yard differential by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYardDifferential")]
    public int? KickReturnYardDifferential { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public int? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Total two point attempt returns converted by the defense for the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentTwoPointConversionReturns")]
    public int? OpponentTwoPointConversionReturns { get; init; }

    /// <summary>
    /// The unique ID of this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// Total defensive interceptions by the opponent team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The date of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for this team's opponent. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentID")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// Unique ID of the score/game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
