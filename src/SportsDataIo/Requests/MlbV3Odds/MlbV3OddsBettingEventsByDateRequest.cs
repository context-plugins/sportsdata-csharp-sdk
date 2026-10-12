using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Odds;

/// <summary>
/// The inputs of the MlbV3OddsBettingEventsByDate operation.
/// </summary>
public sealed record MlbV3OddsBettingEventsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2020-08-20&lt;/code&gt;, &lt;code&gt;2020-08-23&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
