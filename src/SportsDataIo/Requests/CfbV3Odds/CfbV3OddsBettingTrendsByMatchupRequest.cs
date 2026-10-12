using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Odds;

/// <summary>
/// The inputs of the CfbV3OddsBettingTrendsByMatchup operation.
/// </summary>
public sealed record CfbV3OddsBettingTrendsByMatchupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;ND&lt;/code&gt;, &lt;code&gt;PITT&lt;/code&gt;, etc.
    /// </summary>
    public required string Team { get; init; }

    /// <summary>
    /// The abbreviation of the requested opponent. &lt;br&gt; Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;ND&lt;/code&gt;, &lt;code&gt;PITT&lt;/code&gt;, etc.
    /// </summary>
    public required string Opponent { get; init; }
}
