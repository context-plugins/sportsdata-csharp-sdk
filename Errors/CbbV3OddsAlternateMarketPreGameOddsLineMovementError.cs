using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsAlternateMarketPreGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsAlternateMarketPreGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsAlternateMarketPreGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsAlternateMarketPreGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsAlternateMarketPreGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsAlternateMarketPreGameOddsLineMovementErrorResponse : IErrorResponse<CbbV3OddsAlternateMarketPreGameOddsLineMovementError>
{
    public static CbbV3OddsAlternateMarketPreGameOddsLineMovementErrorResponse Instance { get; } = new();

    private CbbV3OddsAlternateMarketPreGameOddsLineMovementErrorResponse()
    {
    }

    public Task<CbbV3OddsAlternateMarketPreGameOddsLineMovementError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsAlternateMarketPreGameOddsLineMovementError.Create(response, ct);
}
