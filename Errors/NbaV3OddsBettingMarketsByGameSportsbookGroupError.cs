using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingMarketsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingMarketsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingMarketsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingMarketsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingMarketsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingMarketsByGameSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsBettingMarketsByGameSportsbookGroupError>
{
    public static NbaV3OddsBettingMarketsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingMarketsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingMarketsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3OddsBettingMarketsByGameSportsbookGroupError.Create(response, ct);
}
