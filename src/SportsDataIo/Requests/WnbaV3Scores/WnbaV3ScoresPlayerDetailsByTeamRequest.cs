using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresPlayerDetailsByTeam operation.
/// </summary>
public sealed record WnbaV3ScoresPlayerDetailsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;LA&lt;/code&gt;, &lt;code&gt;IND&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
