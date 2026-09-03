using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingResultsByMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingResultsByMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingResultsByMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingResultsByMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingResultsByMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsBettingResultsByMarketSportsbookGroupError>
{
    public static CbbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingResultsByMarketSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsBettingResultsByMarketSportsbookGroupError.Create(response, ct);
}
