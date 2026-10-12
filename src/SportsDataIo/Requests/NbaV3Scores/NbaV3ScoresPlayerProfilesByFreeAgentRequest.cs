using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Scores;

/// <summary>
/// The inputs of the NbaV3ScoresPlayerProfilesByFreeAgent operation.
/// </summary>
public sealed record NbaV3ScoresPlayerProfilesByFreeAgentRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
