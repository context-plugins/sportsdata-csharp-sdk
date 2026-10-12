using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Scores;

/// <summary>
/// The inputs of the MmaV3ScoresFighterProfilesBasicAll operation.
/// </summary>
public sealed record MmaV3ScoresFighterProfilesBasicAllRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
