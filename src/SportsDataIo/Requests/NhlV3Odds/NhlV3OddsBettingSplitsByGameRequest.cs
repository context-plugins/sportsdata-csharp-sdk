using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Odds;

/// <summary>
/// The inputs of the NhlV3OddsBettingSplitsByGame operation.
/// </summary>
public sealed record NhlV3OddsBettingSplitsByGameRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ID of the game for which you want to receive splits for. GameIds are pulled from the Schedules and Games by Date endpoints.
    /// </summary>
    public required string GameId { get; init; }
}
