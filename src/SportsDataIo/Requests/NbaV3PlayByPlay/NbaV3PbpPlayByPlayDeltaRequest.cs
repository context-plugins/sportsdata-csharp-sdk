using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3PlayByPlay;

/// <summary>
/// The inputs of the NbaV3PbpPlayByPlayDelta operation.
/// </summary>
public sealed record NbaV3PbpPlayByPlayDeltaRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    /// &lt;br&gt;Examples: &lt;code&gt;2016-OCT-31&lt;/code&gt;, &lt;code&gt;2017-JAN-15&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }

    /// <summary>
    /// Only returns plays that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:
    /// &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt; ... &lt;code&gt;all&lt;/code&gt;.
    /// </summary>
    public required string Minutes { get; init; }
}
