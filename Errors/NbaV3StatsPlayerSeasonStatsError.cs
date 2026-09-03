using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsPlayerSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsPlayerSeasonStatsErrorResponse : IErrorResponse<NbaV3StatsPlayerSeasonStatsError>
{
    public static NbaV3StatsPlayerSeasonStatsErrorResponse Instance { get; } = new();

    private NbaV3StatsPlayerSeasonStatsErrorResponse()
    {
    }

    public Task<NbaV3StatsPlayerSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsPlayerSeasonStatsError.Create(response, ct);
}
