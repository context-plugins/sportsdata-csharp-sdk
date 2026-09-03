using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingMarketsByEventError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingMarketsByEventError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingMarketsByEventError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingMarketsByEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingMarketsByEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingMarketsByEventErrorResponse : IErrorResponse<WnbaV3ScoresBettingMarketsByEventError>
{
    public static WnbaV3ScoresBettingMarketsByEventErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingMarketsByEventErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingMarketsByEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresBettingMarketsByEventError.Create(response, ct);
}
