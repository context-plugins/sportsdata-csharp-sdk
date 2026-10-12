using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Scores;

/// <summary>
/// The inputs of the MlbV3ScoresPlayerProfilesByActive operation.
/// </summary>
public sealed record MlbV3ScoresPlayerProfilesByActiveRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
