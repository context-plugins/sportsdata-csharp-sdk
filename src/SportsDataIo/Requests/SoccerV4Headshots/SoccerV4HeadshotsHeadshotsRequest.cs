using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Headshots;

/// <summary>
/// The inputs of the SoccerV4HeadshotsHeadshots operation.
/// </summary>
public sealed record SoccerV4HeadshotsHeadshotsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
