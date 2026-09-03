using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsPlayerSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsPlayerSeasonStatsErrorResponse : IErrorResponse<SoccerV4StatsPlayerSeasonStatsError>
{
    public static SoccerV4StatsPlayerSeasonStatsErrorResponse Instance { get; } = new();

    private SoccerV4StatsPlayerSeasonStatsErrorResponse()
    {
    }

    public Task<SoccerV4StatsPlayerSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsPlayerSeasonStatsError.Create(response, ct);
}
