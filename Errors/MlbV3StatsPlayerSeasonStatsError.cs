using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsPlayerSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsPlayerSeasonStatsErrorResponse : IErrorResponse<MlbV3StatsPlayerSeasonStatsError>
{
    public static MlbV3StatsPlayerSeasonStatsErrorResponse Instance { get; } = new();

    private MlbV3StatsPlayerSeasonStatsErrorResponse()
    {
    }

    public Task<MlbV3StatsPlayerSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsPlayerSeasonStatsError.Create(response, ct);
}
