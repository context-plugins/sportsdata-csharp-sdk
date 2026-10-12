using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Scores;

/// <summary>
/// The inputs of the SoccerV4ScoresMembershipsByRecentlyChanged operation.
/// </summary>
public sealed record SoccerV4ScoresMembershipsByRecentlyChangedRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// An indication of a soccer competition/league. This value can be the CompetitionId or the Competition Key. Possible values include: &lt;code&gt;EPL&lt;/code&gt;, &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;MLS&lt;/code&gt;, &lt;code&gt;8&lt;/code&gt;, etc.
    /// </summary>
    public required string Competition { get; init; }

    /// <summary>
    /// The number of days since memberships were updated. For example, if you pass &lt;code&gt;3&lt;/code&gt;, you'll receive all memberships that have been updated in the past 3 days. Valid entries are: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt; ... &lt;code&gt;30&lt;/code&gt;
    /// </summary>
    public required string Days { get; init; }
}
