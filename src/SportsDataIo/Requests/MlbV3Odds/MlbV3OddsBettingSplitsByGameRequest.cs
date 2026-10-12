using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Odds;

/// <summary>
/// The inputs of the MlbV3OddsBettingSplitsByGame operation.
/// </summary>
public sealed record MlbV3OddsBettingSplitsByGameRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ID of the game for which you want to receive splits for. Example &lt;code&gt;63266&lt;/code&gt;.
    /// </summary>
    public required string GameId { get; init; }
}
