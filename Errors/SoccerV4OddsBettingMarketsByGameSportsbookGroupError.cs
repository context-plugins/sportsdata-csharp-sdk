using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingMarketsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingMarketsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingMarketsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingMarketsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingMarketsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingMarketsByGameSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsBettingMarketsByGameSportsbookGroupError>
{
    public static SoccerV4OddsBettingMarketsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingMarketsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingMarketsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4OddsBettingMarketsByGameSportsbookGroupError.Create(response, ct);
}
