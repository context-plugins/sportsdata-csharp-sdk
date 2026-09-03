using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingMarketsByEventSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingMarketsByEventSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingMarketsByEventSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingMarketsByEventSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingMarketsByEventSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingMarketsByEventSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsBettingMarketsByEventSportsbookGroupError>
{
    public static CbbV3OddsBettingMarketsByEventSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingMarketsByEventSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingMarketsByEventSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsBettingMarketsByEventSportsbookGroupError.Create(response, ct);
}
