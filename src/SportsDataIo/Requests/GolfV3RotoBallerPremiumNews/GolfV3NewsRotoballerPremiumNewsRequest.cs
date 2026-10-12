using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the GolfV3NewsRotoballerPremiumNews operation.
/// </summary>
public sealed record GolfV3NewsRotoballerPremiumNewsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
