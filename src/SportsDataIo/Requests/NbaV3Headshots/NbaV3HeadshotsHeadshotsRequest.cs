using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Headshots;

/// <summary>
/// The inputs of the NbaV3HeadshotsHeadshots operation.
/// </summary>
public sealed record NbaV3HeadshotsHeadshotsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
