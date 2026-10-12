using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Scores;

/// <summary>
/// The inputs of the CbbV3ScoresPlayerProfilesByTeam operation.
/// </summary>
public sealed record CbbV3ScoresPlayerProfilesByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;SMU&lt;/code&gt;, &lt;code&gt;UCLA&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
