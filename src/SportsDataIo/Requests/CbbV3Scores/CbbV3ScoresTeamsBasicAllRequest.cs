using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Scores;

/// <summary>
/// The inputs of the CbbV3ScoresTeamsBasicAll operation.
/// </summary>
public sealed record CbbV3ScoresTeamsBasicAllRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
