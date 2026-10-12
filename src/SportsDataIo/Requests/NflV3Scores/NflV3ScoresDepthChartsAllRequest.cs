using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Scores;

/// <summary>
/// The inputs of the NflV3ScoresDepthChartsAll operation.
/// </summary>
public sealed record NflV3ScoresDepthChartsAllRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
