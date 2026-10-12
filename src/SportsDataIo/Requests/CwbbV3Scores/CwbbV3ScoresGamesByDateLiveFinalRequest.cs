using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CwbbV3Scores;

/// <summary>
/// The inputs of the CwbbV3ScoresGamesByDateLiveFinal operation.
/// </summary>
public sealed record CwbbV3ScoresGamesByDateLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).&lt;br&gt;Examples: &lt;code&gt;2020-FEB-27&lt;/code&gt;, &lt;code&gt;2019-DEC-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
