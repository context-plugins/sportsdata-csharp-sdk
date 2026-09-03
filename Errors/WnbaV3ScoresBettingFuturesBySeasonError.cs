using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingFuturesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingFuturesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingFuturesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingFuturesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingFuturesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingFuturesBySeasonErrorResponse : IErrorResponse<WnbaV3ScoresBettingFuturesBySeasonError>
{
    public static WnbaV3ScoresBettingFuturesBySeasonErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingFuturesBySeasonErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingFuturesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresBettingFuturesBySeasonError.Create(response, ct);
}
