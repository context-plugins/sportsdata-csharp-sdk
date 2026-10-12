using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Stats;

/// <summary>
/// The inputs of the MlbV3StatsPlayerGameStatsByDateLiveFinal operation.
/// </summary>
public sealed record MlbV3StatsPlayerGameStatsByDateLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    /// &lt;br&gt;Examples: &lt;code&gt;2017-JUL-31&lt;/code&gt;, &lt;code&gt;2017-SEP-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
