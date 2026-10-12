using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Scores;

/// <summary>
/// The inputs of the CbbV3ScoresPlayerDetailsByActive operation.
/// </summary>
public sealed record CbbV3ScoresPlayerDetailsByActiveRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
