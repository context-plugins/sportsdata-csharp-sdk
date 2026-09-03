using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsFantasyDefenseSeasonStatsAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsFantasyDefenseSeasonStatsAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsFantasyDefenseSeasonStatsAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsFantasyDefenseSeasonStatsAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsFantasyDefenseSeasonStatsAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsFantasyDefenseSeasonStatsAllErrorResponse : IErrorResponse<NflV3StatsFantasyDefenseSeasonStatsAllError>
{
    public static NflV3StatsFantasyDefenseSeasonStatsAllErrorResponse Instance { get; } = new();

    private NflV3StatsFantasyDefenseSeasonStatsAllErrorResponse()
    {
    }

    public Task<NflV3StatsFantasyDefenseSeasonStatsAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsFantasyDefenseSeasonStatsAllError.Create(response, ct);
}
