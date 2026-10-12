using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Odds;

/// <summary>
/// The inputs of the CfbV3OddsBettingSplitsByGame operation.
/// </summary>
public sealed record CfbV3OddsBettingSplitsByGameRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ID of the game for which you want to receive splits for. Example &lt;code&gt;11778&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
