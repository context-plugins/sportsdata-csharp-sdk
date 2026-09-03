using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScore6
{
    /// <summary>
    /// The game details associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Game25? Game { get; init; }

    /// <summary>
    /// The coach of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamCoach")]
    public Coach3? AwayTeamCoach { get; init; }

    /// <summary>
    /// The coach of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamCoach")]
    public Coach1? HomeTeamCoach { get; init; }

    /// <summary>
    /// The main referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MainReferee")]
    public Referee8? MainReferee { get; init; }

    /// <summary>
    /// The first assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistantReferee1")]
    public Referee11? AssistantReferee1 { get; init; }

    /// <summary>
    /// The second assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistantReferee2")]
    public Referee21? AssistantReferee2 { get; init; }

    /// <summary>
    /// The information about the fourth referee working the match
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthReferee")]
    public Referee3? FourthReferee { get; init; }

    /// <summary>
    /// The first additional assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAssistantReferee1")]
    public Referee4? AdditionalAssistantReferee1 { get; init; }

    /// <summary>
    /// The second additional assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAssistantReferee2")]
    public Referee5? AdditionalAssistantReferee2 { get; init; }

    /// <summary>
    /// The details of the lineups for each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lineups")]
    public IReadOnlyList<Lineup4>? Lineups { get; init; }

    /// <summary>
    /// The details of the goals scored during this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Goals")]
    public IReadOnlyList<Goal>? Goals { get; init; }

    /// <summary>
    /// The details of the bookings (yellow/red cards) recorded during this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bookings")]
    public IReadOnlyList<Booking>? Bookings { get; init; }

    /// <summary>
    /// The details of the penalty shootouts recorded during this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyShootouts")]
    public IReadOnlyList<PenaltyShootout>? PenaltyShootouts { get; init; }

    /// <summary>
    /// The stats by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGame7>? TeamGames { get; init; }

    /// <summary>
    /// The player stats for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGame7>? PlayerGames { get; init; }

    /// <summary>
    /// The name of the referee in charge of the video reviews (VAR)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoAssistantReferee")]
    public Referee6? VideoAssistantReferee { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
