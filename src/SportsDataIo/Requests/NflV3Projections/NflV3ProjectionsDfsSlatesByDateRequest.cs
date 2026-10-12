using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Projections;

/// <summary>
/// The inputs of the NflV3ProjectionsDfsSlatesByDate operation.
/// </summary>
public sealed record NflV3ProjectionsDfsSlatesByDateRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the slates.
    /// &lt;br&gt;Examples: &lt;code&gt;2017-SEP-25&lt;/code&gt;, &lt;code&gt;2017-10-31&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
