using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the MlbV3NewsRotoballerPremiumNews operation.
/// </summary>
public sealed record MlbV3NewsRotoballerPremiumNewsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
