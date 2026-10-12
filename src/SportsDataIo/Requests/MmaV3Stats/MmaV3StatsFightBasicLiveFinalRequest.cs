using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Stats;

/// <summary>
/// The inputs of the MmaV3StatsFightBasicLiveFinal operation.
/// </summary>
public sealed record MmaV3StatsFightBasicLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The unique ID of this fight. &lt;br&gt; Examples: &lt;code&gt;1100&lt;/code&gt;, etc.
    /// </summary>
    public required string Fightid { get; init; }
}
