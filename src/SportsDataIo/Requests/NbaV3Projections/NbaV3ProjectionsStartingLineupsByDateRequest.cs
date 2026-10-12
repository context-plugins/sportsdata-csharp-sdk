using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Projections;

/// <summary>
/// The inputs of the NbaV3ProjectionsStartingLineupsByDate operation.
/// </summary>
public sealed record NbaV3ProjectionsStartingLineupsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s). &lt;br&gt; Examples: &lt;code&gt;2021-OCT-12&lt;/code&gt;, &lt;code&gt;2021-DEC-09&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
