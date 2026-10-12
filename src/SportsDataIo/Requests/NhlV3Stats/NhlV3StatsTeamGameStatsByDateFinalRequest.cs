using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Stats;

/// <summary>
/// The inputs of the NhlV3StatsTeamGameStatsByDateFinal operation.
/// </summary>
public sealed record NhlV3StatsTeamGameStatsByDateFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    ///  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
