using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresGamesByDateLiveFinal operation.
/// </summary>
public sealed record WnbaV3ScoresGamesByDateLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).&lt;br&gt;Examples: &lt;code&gt;2019-MAY-16&lt;/code&gt;, &lt;code&gt;2019-MAY-25&lt;/code&gt;, etc.
    /// </summary>
    public required string Date { get; init; }
}
