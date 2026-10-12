using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Headshots;

/// <summary>
/// The inputs of the NflV3HeadshotsHeadshots operation.
/// </summary>
public sealed record NflV3HeadshotsHeadshotsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
