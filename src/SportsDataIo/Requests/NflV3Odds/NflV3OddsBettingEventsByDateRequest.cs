using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsBettingEventsByDate operation.
/// </summary>
public sealed record NflV3OddsBettingEventsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2020-09-10&lt;/code&gt;, &lt;code&gt;2020-09-13&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
