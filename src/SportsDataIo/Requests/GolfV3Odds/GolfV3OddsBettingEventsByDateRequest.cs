using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV3Odds;

/// <summary>
/// The inputs of the GolfV3OddsBettingEventsByDate operation.
/// </summary>
public sealed record GolfV3OddsBettingEventsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the tournament(s).  Can be any of the dates for the span of a tournament (i.e. Thursday through Sunday). &lt;br&gt;Examples: &lt;code&gt;2020-10-17&lt;/code&gt;
    /// </summary>
    public required string Date { get; init; }
}
