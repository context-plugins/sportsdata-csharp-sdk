using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV3Odds;

/// <summary>
/// The inputs of the NascarV3OddsBettingEventsByDate operation.
/// </summary>
public sealed record NascarV3OddsBettingEventsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the race(s).
    /// Examples: 2023-02-19.
    /// </summary>
    public required string Date { get; init; }
}
