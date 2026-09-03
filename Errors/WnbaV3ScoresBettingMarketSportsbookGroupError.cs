using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingMarketSportsbookGroupErrorResponse : IErrorResponse<WnbaV3ScoresBettingMarketSportsbookGroupError>
{
    public static WnbaV3ScoresBettingMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingMarketSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => WnbaV3ScoresBettingMarketSportsbookGroupError.Create(response, ct);
}
