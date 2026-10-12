using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV3Odds;

/// <summary>
/// The inputs of the NascarV3OddsSportsbooksByActive operation.
/// </summary>
public sealed record NascarV3OddsSportsbooksByActiveRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
