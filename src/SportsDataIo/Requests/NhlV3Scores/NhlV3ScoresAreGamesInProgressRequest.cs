using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Scores;

/// <summary>
/// The inputs of the NhlV3ScoresAreGamesInProgress operation.
/// </summary>
public sealed record NhlV3ScoresAreGamesInProgressRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
