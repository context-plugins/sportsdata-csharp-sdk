using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Scores;

/// <summary>
/// The inputs of the NbaV3ScoresPlayersProfilesByTeam operation.
/// </summary>
public sealed record NbaV3ScoresPlayersProfilesByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team.&lt;br&gt;Examples: &lt;code&gt;PHI&lt;/code&gt;, &lt;code&gt;BKN&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
