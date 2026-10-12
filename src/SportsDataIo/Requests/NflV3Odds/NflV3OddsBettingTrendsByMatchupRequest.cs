using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsBettingTrendsByMatchup operation.
/// </summary>
public sealed record NflV3OddsBettingTrendsByMatchupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Abbreviation of a team. Example: &lt;code&gt;PHI&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }

    /// <summary>
    /// Abbreviation of an opponent. Example: &lt;code&gt;NE&lt;/code&gt;.
    /// </summary>
    public required string Opponent { get; init; }
}
