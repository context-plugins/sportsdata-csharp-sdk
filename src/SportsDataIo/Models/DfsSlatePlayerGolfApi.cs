using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlatePlayerGolfApi
{
    /// <summary>
    /// Unique ID of a SlatePlayer (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlatePlayerID")]
    public int? SlatePlayerId { get; init; }

    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The unique ID of a SlateTournament (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateTournamentID")]
    public int? SlateTournamentId { get; init; }

    /// <summary>
    /// The unique SportsDataIO ID of the golfer that this slate refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The unique ID for the player tournament projection that this SlatePlayer refers to. Note: This points to data in the respective sports' projected player game stats feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentProjectionID")]
    public int? PlayerTournamentProjectionId { get; init; }

    /// <summary>
    /// The unique ID of the golfer as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerID")]
    public string? OperatorPlayerId { get; init; }

    /// <summary>
    /// The unique ID of the SlatePlayer as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSlatePlayerID")]
    public string? OperatorSlatePlayerId { get; init; }

    /// <summary>
    /// The golfer's name as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerName")]
    public string? OperatorPlayerName { get; init; }

    /// <summary>
    /// The golfer's eligible positions for the contest as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPosition")]
    public string? OperatorPosition { get; init; }

    /// <summary>
    /// The golfer's salary for the contest as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSalary")]
    public int? OperatorSalary { get; init; }

    /// <summary>
    /// The golfer's eligible positions for the contest as assigned by the operator; This would include UTIL, etc. plays for those that are eligible
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorRosterSlots")]
    public IReadOnlyList<string?>? OperatorRosterSlots { get; init; }

    /// <summary>
    /// Indicates whether this player was removed/deleted by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DfsSlatePlayerGolfApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SlatePlayerId.ValueEquals(other.SlatePlayerId)
            && SlateId.ValueEquals(other.SlateId)
            && SlateTournamentId.ValueEquals(other.SlateTournamentId)
            && PlayerId.ValueEquals(other.PlayerId)
            && PlayerTournamentProjectionId.ValueEquals(other.PlayerTournamentProjectionId)
            && OperatorPlayerId.ValueEquals(other.OperatorPlayerId)
            && OperatorSlatePlayerId.ValueEquals(other.OperatorSlatePlayerId)
            && OperatorPlayerName.ValueEquals(other.OperatorPlayerName)
            && OperatorPosition.ValueEquals(other.OperatorPosition)
            && OperatorSalary.ValueEquals(other.OperatorSalary)
            && OperatorRosterSlots.ValueEquals(other.OperatorRosterSlots)
            && RemovedByOperator.ValueEquals(other.RemovedByOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SlatePlayerId);
        hash.AddValue(SlateId);
        hash.AddValue(SlateTournamentId);
        hash.AddValue(PlayerId);
        hash.AddValue(PlayerTournamentProjectionId);
        hash.AddValue(OperatorPlayerId);
        hash.AddValue(OperatorSlatePlayerId);
        hash.AddValue(OperatorPlayerName);
        hash.AddValue(OperatorPosition);
        hash.AddValue(OperatorSalary);
        hash.AddValue(OperatorRosterSlots);
        hash.AddValue(RemovedByOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
