using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Projections;

/// <summary>
/// The inputs of the NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming operation.
/// </summary>
public sealed record NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
