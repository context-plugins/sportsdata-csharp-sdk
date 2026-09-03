using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingResultsByMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingResultsByMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingResultsByMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingResultsByMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingResultsByMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsBettingResultsByMarketSportsbookGroupError>
{
    public static CfbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingResultsByMarketSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3OddsBettingResultsByMarketSportsbookGroupError.Create(response, ct);
}
