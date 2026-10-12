using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Scores;

/// <summary>
/// The inputs of the CfbV3ScoresGamesBasicByDateFinal operation.
/// </summary>
public sealed record CfbV3ScoresGamesBasicByDateFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the games.&lt;br&gt;Examples: &lt;code&gt;2021-SEP-12&lt;/code&gt;, &lt;code&gt;2021-NOV-28&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
