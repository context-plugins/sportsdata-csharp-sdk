using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV3Odds;

/// <summary>
/// The inputs of the NascarV3OddsBettingEventsBySeason operation.
/// </summary>
public sealed record NascarV3OddsBettingEventsBySeasonRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The season to get BettingEvents. Valid entries are formatted as years such as &lt;code&gt;2023&lt;/code&gt;
    /// </summary>
    public required string Season { get; init; }
}
