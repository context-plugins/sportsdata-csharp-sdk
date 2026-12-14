using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlatePlayer
{
    /// <summary>
    /// Unique ID of a SlatePlayer (assigned by SportsDataIO)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlatePlayerID")]
    public int? SlatePlayerId { get; init; }

    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// Unique ID of a SlateGame (assigned by SportsDataIO)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateGameID")]
    public int? SlateGameId { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO tied to this SlatePlayer. This points to data in the respective sports' player feeds Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The SportsDataIO StatID that this SlatePlayer refers to. This points to data in the respective sports' projected player game stats feeds. This field is only filled for Players. For the NFL feeds; this is the PlayerGameProjection.PlayerGameID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGameProjectionStatID")]
    public int? PlayerGameProjectionStatId { get; init; }

    /// <summary>
    /// The SportsDataIO StatID that this SlatePlayer refers to. This field is only filled for Defense/Special Teams. For the NFL feeds, this is the FantasyDefenseGameProjection.FantasyDefenseID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDefenseProjectionStatID")]
    public int? FantasyDefenseProjectionStatId { get; init; }

    /// <summary>
    /// Unique ID of the Player (assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerID")]
    public string? OperatorPlayerId { get; init; }

    /// <summary>
    /// Unique ID of the SlatePlayer (assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSlatePlayerID")]
    public string? OperatorSlatePlayerId { get; init; }

    /// <summary>
    /// The player's name (assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerName")]
    public string? OperatorPlayerName { get; init; }

    /// <summary>
    /// The player's eligible positions (assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPosition")]
    public string? OperatorPosition { get; init; }

    /// <summary>
    /// The player's eligible positions to be played in the contest (assigned by the operator).  Note: This would include FLEX; etc plays for those that are eligible
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorRosterSlots")]
    public IReadOnlyList<string?>? OperatorRosterSlots { get; init; }

    /// <summary>
    /// The player's salary for the contest (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSalary")]
    public int? OperatorSalary { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The unique ID of the team that the player is on. Note: If the player is a free agent; this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// Indicates whether this player was removed/deleted by the operator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DfsSlatePlayer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SlatePlayerId.ValueEquals(other.SlatePlayerId)
            && SlateId.ValueEquals(other.SlateId)
            && SlateGameId.ValueEquals(other.SlateGameId)
            && PlayerId.ValueEquals(other.PlayerId)
            && PlayerGameProjectionStatId.ValueEquals(other.PlayerGameProjectionStatId)
            && FantasyDefenseProjectionStatId.ValueEquals(other.FantasyDefenseProjectionStatId)
            && OperatorPlayerId.ValueEquals(other.OperatorPlayerId)
            && OperatorSlatePlayerId.ValueEquals(other.OperatorSlatePlayerId)
            && OperatorPlayerName.ValueEquals(other.OperatorPlayerName)
            && OperatorPosition.ValueEquals(other.OperatorPosition)
            && OperatorRosterSlots.ValueEquals(other.OperatorRosterSlots)
            && OperatorSalary.ValueEquals(other.OperatorSalary)
            && Team.ValueEquals(other.Team)
            && TeamId.ValueEquals(other.TeamId)
            && RemovedByOperator.ValueEquals(other.RemovedByOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SlatePlayerId);
        hash.AddValue(SlateId);
        hash.AddValue(SlateGameId);
        hash.AddValue(PlayerId);
        hash.AddValue(PlayerGameProjectionStatId);
        hash.AddValue(FantasyDefenseProjectionStatId);
        hash.AddValue(OperatorPlayerId);
        hash.AddValue(OperatorSlatePlayerId);
        hash.AddValue(OperatorPlayerName);
        hash.AddValue(OperatorPosition);
        hash.AddValue(OperatorRosterSlots);
        hash.AddValue(OperatorSalary);
        hash.AddValue(Team);
        hash.AddValue(TeamId);
        hash.AddValue(RemovedByOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
