using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the NbaV3NewsRotoballerPremiumNewsByDate operation.
/// </summary>
public sealed record NbaV3NewsRotoballerPremiumNewsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the news.
    /// &lt;br&gt;Examples: &lt;code&gt;2017-JUL-31&lt;/code&gt;, &lt;code&gt;2017-SEP-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
