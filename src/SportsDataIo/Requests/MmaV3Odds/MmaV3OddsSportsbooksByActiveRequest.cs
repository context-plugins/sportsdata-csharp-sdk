using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Odds;

/// <summary>
/// The inputs of the MmaV3OddsSportsbooksByActive operation.
/// </summary>
public sealed record MmaV3OddsSportsbooksByActiveRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
