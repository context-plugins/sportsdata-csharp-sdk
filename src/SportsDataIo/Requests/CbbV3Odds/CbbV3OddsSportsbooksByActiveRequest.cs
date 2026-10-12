using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Odds;

/// <summary>
/// The inputs of the CbbV3OddsSportsbooksByActive operation.
/// </summary>
public sealed record CbbV3OddsSportsbooksByActiveRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
