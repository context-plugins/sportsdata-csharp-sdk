using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Odds;

/// <summary>
/// The inputs of the NbaV3OddsPeriodGameOddsByDate operation.
/// </summary>
public sealed record NbaV3OddsPeriodGameOddsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-06-20&lt;/code&gt;, &lt;code&gt;2018-06-23&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
