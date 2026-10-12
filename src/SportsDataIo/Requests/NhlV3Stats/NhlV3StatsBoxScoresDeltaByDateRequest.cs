using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Stats;

/// <summary>
/// The inputs of the NhlV3StatsBoxScoresDeltaByDate operation.
/// </summary>
public sealed record NhlV3StatsBoxScoresDeltaByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    ///  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }

    /// <summary>
    /// Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:
    ///  &lt;code&gt;1&lt;/code&gt; or &lt;code&gt;2&lt;/code&gt;.
    /// </summary>
    public required string Minutes { get; init; }
}
