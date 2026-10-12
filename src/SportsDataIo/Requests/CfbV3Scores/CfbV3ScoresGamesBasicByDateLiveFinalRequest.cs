using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Scores;

/// <summary>
/// The inputs of the CfbV3ScoresGamesBasicByDateLiveFinal operation.
/// </summary>
public sealed record CfbV3ScoresGamesBasicByDateLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    ///           &lt;br&gt;Examples: &lt;code&gt;2016-SEP-01&lt;/code&gt;, &lt;code&gt;2017-SEP-10&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
