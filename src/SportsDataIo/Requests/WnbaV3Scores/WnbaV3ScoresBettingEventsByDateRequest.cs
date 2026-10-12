using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresBettingEventsByDate operation.
/// </summary>
public sealed record WnbaV3ScoresBettingEventsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2025-05-30&lt;/code&gt;, &lt;code&gt;2025-MAY-28&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
