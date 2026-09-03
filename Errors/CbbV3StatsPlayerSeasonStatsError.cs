using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsPlayerSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsPlayerSeasonStatsErrorResponse : IErrorResponse<CbbV3StatsPlayerSeasonStatsError>
{
    public static CbbV3StatsPlayerSeasonStatsErrorResponse Instance { get; } = new();

    private CbbV3StatsPlayerSeasonStatsErrorResponse()
    {
    }

    public Task<CbbV3StatsPlayerSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsPlayerSeasonStatsError.Create(response, ct);
}
