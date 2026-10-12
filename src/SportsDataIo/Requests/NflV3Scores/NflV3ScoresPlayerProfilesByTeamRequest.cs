using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Scores;

/// <summary>
/// The inputs of the NflV3ScoresPlayerProfilesByTeam operation.
/// </summary>
public sealed record NflV3ScoresPlayerProfilesByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Abbreviation of the team. Example: &lt;code&gt;WAS&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
