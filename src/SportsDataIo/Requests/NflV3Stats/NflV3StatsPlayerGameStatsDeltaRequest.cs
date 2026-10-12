using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Stats;

/// <summary>
/// The inputs of the NflV3StatsPlayerGameStatsDelta operation.
/// </summary>
public sealed record NflV3StatsPlayerGameStatsDeltaRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:
    ///           &lt;code&gt;1&lt;/code&gt; or &lt;code&gt;2&lt;/code&gt;.
    /// </summary>
    public required string Minutes { get; init; }
}
