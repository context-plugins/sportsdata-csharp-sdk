using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the GolfV3NewsRotoballerPremiumNewsByDate operation.
/// </summary>
public sealed record GolfV3NewsRotoballerPremiumNewsByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the news.
    /// &lt;br&gt;Examples: &lt;code&gt;2021-JAN-06&lt;/code&gt;, &lt;code&gt;2021-JAN-31&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
