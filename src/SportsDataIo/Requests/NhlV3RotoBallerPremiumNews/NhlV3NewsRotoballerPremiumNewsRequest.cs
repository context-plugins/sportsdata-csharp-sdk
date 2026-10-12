using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the NhlV3NewsRotoballerPremiumNews operation.
/// </summary>
public sealed record NhlV3NewsRotoballerPremiumNewsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
