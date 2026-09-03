using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupErrorResponse : IErrorResponse<WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError>
{
    public static WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError.Create(response, ct);
}
