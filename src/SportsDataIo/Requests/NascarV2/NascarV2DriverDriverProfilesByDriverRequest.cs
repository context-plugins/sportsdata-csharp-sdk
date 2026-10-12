using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV2;

/// <summary>
/// The inputs of the NascarV2DriverDriverProfilesByDriver operation.
/// </summary>
public sealed record NascarV2DriverDriverProfilesByDriverRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Unique FantasyData Driver ID.
    /// Example:&lt;code&gt;80000268&lt;/code&gt;.
    /// </summary>
    public required string Driverid { get; init; }
}
