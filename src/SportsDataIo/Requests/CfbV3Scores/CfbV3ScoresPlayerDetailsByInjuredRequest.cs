using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Scores;

/// <summary>
/// The inputs of the CfbV3ScoresPlayerDetailsByInjured operation.
/// </summary>
public sealed record CfbV3ScoresPlayerDetailsByInjuredRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
