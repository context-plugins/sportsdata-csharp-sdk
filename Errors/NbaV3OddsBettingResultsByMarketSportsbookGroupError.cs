using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingResultsByMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingResultsByMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingResultsByMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingResultsByMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingResultsByMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingResultsByMarketSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsBettingResultsByMarketSportsbookGroupError>
{
    public static NbaV3OddsBettingResultsByMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingResultsByMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingResultsByMarketSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3OddsBettingResultsByMarketSportsbookGroupError.Create(response, ct);
}
