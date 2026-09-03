using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsPlayerSeasonStatsByAwayError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsPlayerSeasonStatsByAwayError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsPlayerSeasonStatsByAwayError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsPlayerSeasonStatsByAwayError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsPlayerSeasonStatsByAwayError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsPlayerSeasonStatsByAwayErrorResponse : IErrorResponse<MlbV3StatsPlayerSeasonStatsByAwayError>
{
    public static MlbV3StatsPlayerSeasonStatsByAwayErrorResponse Instance { get; } = new();

    private MlbV3StatsPlayerSeasonStatsByAwayErrorResponse()
    {
    }

    public Task<MlbV3StatsPlayerSeasonStatsByAwayError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsPlayerSeasonStatsByAwayError.Create(response, ct);
}
