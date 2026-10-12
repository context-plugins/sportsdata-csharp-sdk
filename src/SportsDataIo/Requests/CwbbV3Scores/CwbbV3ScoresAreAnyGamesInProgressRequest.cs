using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CwbbV3Scores;

/// <summary>
/// The inputs of the CwbbV3ScoresAreAnyGamesInProgress operation.
/// </summary>
public sealed record CwbbV3ScoresAreAnyGamesInProgressRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
