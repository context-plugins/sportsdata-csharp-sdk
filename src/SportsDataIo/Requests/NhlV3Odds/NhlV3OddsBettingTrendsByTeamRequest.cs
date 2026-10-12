using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Odds;

/// <summary>
/// The inputs of the NhlV3OddsBettingTrendsByTeam operation.
/// </summary>
public sealed record NhlV3OddsBettingTrendsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;PHI&lt;/code&gt;, &lt;code&gt;MIN&lt;/code&gt;, &lt;code&gt;DET&lt;/code&gt;, etc.
    /// </summary>
    public required string Team { get; init; }
}
