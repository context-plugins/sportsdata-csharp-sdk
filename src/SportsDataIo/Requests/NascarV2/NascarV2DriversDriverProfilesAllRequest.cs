using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV2;

/// <summary>
/// The inputs of the NascarV2DriversDriverProfilesAll operation.
/// </summary>
public sealed record NascarV2DriversDriverProfilesAllRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
