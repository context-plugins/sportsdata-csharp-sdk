using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV2;

/// <summary>
/// The inputs of the GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate operation.
/// </summary>
public sealed record GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest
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
