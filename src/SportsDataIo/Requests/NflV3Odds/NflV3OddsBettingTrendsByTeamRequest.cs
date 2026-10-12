using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsBettingTrendsByTeam operation.
/// </summary>
public sealed record NflV3OddsBettingTrendsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Abbreviation of a team. Example: &lt;code&gt;PHI&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
