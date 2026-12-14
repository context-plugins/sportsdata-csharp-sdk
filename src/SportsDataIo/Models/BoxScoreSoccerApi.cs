using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreSoccerApi
{
    /// <summary>
    /// The game details associated with this box score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameBoxScoreSoccerApi? Game { get; init; }

    /// <summary>
    /// The coach of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamCoach")]
    public CoachBoxScoreVariantKueybl? AwayTeamCoach { get; init; }

    /// <summary>
    /// The coach of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamCoach")]
    public CoachBoxScore? HomeTeamCoach { get; init; }

    /// <summary>
    /// The main referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MainReferee")]
    public RefereeBoxScoreVariantNuecrk? MainReferee { get; init; }

    /// <summary>
    /// The first assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistantReferee1")]
    public RefereeBoxScore? AssistantReferee1 { get; init; }

    /// <summary>
    /// The second assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistantReferee2")]
    public RefereeBoxScoreVariantWsoxvo? AssistantReferee2 { get; init; }

    /// <summary>
    /// The information about the fourth referee working the match
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthReferee")]
    public RefereeBoxScoreVariantQuznkn? FourthReferee { get; init; }

    /// <summary>
    /// The first additional assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAssistantReferee1")]
    public RefereeBoxScoreVariantGywhoo? AdditionalAssistantReferee1 { get; init; }

    /// <summary>
    /// The second additional assistant referee
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAssistantReferee2")]
    public RefereeBoxScoreVariantFzzvzv? AdditionalAssistantReferee2 { get; init; }

    /// <summary>
    /// The details of the lineups for each team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lineups")]
    public IReadOnlyList<LineupSoccerApi>? Lineups { get; init; }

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
    public IReadOnlyList<TeamGameSoccerApi>? TeamGames { get; init; }

    /// <summary>
    /// The player stats for this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGameSoccerApi>? PlayerGames { get; init; }

    /// <summary>
    /// The name of the referee in charge of the video reviews (VAR)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoAssistantReferee")]
    public RefereeBoxScoreVariantLvvclw? VideoAssistantReferee { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreSoccerApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Game.ValueEquals(other.Game)
            && AwayTeamCoach.ValueEquals(other.AwayTeamCoach)
            && HomeTeamCoach.ValueEquals(other.HomeTeamCoach)
            && MainReferee.ValueEquals(other.MainReferee)
            && AssistantReferee1.ValueEquals(other.AssistantReferee1)
            && AssistantReferee2.ValueEquals(other.AssistantReferee2)
            && FourthReferee.ValueEquals(other.FourthReferee)
            && AdditionalAssistantReferee1.ValueEquals(other.AdditionalAssistantReferee1)
            && AdditionalAssistantReferee2.ValueEquals(other.AdditionalAssistantReferee2)
            && Lineups.ValueEquals(other.Lineups)
            && Goals.ValueEquals(other.Goals)
            && Bookings.ValueEquals(other.Bookings)
            && PenaltyShootouts.ValueEquals(other.PenaltyShootouts)
            && TeamGames.ValueEquals(other.TeamGames)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && VideoAssistantReferee.ValueEquals(other.VideoAssistantReferee)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Game);
        hash.AddValue(AwayTeamCoach);
        hash.AddValue(HomeTeamCoach);
        hash.AddValue(MainReferee);
        hash.AddValue(AssistantReferee1);
        hash.AddValue(AssistantReferee2);
        hash.AddValue(FourthReferee);
        hash.AddValue(AdditionalAssistantReferee1);
        hash.AddValue(AdditionalAssistantReferee2);
        hash.AddValue(Lineups);
        hash.AddValue(Goals);
        hash.AddValue(Bookings);
        hash.AddValue(PenaltyShootouts);
        hash.AddValue(TeamGames);
        hash.AddValue(PlayerGames);
        hash.AddValue(VideoAssistantReferee);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
