using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingMarketsByEventSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingMarketsByEventSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingMarketsByEventSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingMarketsByEventSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingMarketsByEventSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingMarketsByEventSportsbookGroupErrorResponse : IErrorResponse<WnbaV3ScoresBettingMarketsByEventSportsbookGroupError>
{
    public static WnbaV3ScoresBettingMarketsByEventSportsbookGroupErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingMarketsByEventSportsbookGroupErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingMarketsByEventSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => WnbaV3ScoresBettingMarketsByEventSportsbookGroupError.Create(response, ct);
}
