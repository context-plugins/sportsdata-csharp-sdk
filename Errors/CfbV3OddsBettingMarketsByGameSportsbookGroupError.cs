using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingMarketsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingMarketsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingMarketsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingMarketsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingMarketsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingMarketsByGameSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsBettingMarketsByGameSportsbookGroupError>
{
    public static CfbV3OddsBettingMarketsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingMarketsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingMarketsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3OddsBettingMarketsByGameSportsbookGroupError.Create(response, ct);
}
