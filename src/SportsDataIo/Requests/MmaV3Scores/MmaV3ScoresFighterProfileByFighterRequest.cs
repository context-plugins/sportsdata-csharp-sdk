using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Scores;

/// <summary>
/// The inputs of the MmaV3ScoresFighterProfileByFighter operation.
/// </summary>
public sealed record MmaV3ScoresFighterProfileByFighterRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Each fighter has a unique ID assigned by FantasyData. Fighter IDs can be determined by pulling player related data. Example: &lt;code&gt;140000098&lt;/code&gt;
    /// </summary>
    public required string Fighterid { get; init; }
}
