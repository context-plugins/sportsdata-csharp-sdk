using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Projections;

/// <summary>
/// The inputs of the MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming operation.
/// </summary>
public sealed record MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
