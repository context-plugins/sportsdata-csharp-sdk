using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Scores;

/// <summary>
/// The inputs of the MlbV3ScoresPlayerProfilesByTeam operation.
/// </summary>
public sealed record MlbV3ScoresPlayerProfilesByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
