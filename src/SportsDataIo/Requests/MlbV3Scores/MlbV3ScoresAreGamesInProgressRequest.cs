using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Scores;

/// <summary>
/// The inputs of the MlbV3ScoresAreGamesInProgress operation.
/// </summary>
public sealed record MlbV3ScoresAreGamesInProgressRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
