using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Odds;

/// <summary>
/// The inputs of the CbbV3OddsBettingTrendsByMatchup operation.
/// </summary>
public sealed record CbbV3OddsBettingTrendsByMatchupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;OU&lt;/code&gt;, &lt;code&gt;UK&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }

    /// <summary>
    /// The abbreviation of the requested opponent.
    /// &lt;br&gt;Examples: &lt;code&gt;OU&lt;/code&gt;, &lt;code&gt;UK&lt;/code&gt;.
    /// </summary>
    public required string Opponent { get; init; }
}
