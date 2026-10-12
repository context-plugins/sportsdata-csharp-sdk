using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV2;

/// <summary>
/// The inputs of the GolfV2PlayersPlayerProfilesAll operation.
/// </summary>
public sealed record GolfV2PlayersPlayerProfilesAllRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
