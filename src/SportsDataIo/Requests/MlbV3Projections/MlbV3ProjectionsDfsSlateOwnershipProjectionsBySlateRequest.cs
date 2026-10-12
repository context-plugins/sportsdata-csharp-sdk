using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Projections;

/// <summary>
/// The inputs of the MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate operation.
/// </summary>
public sealed record MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// SlateID of the DFS Slate you wish to get ownership projections for. Will have an empty SlateOwnershipProjections if this slate was not projected
    /// </summary>
    public required int SlateId { get; init; }
}
