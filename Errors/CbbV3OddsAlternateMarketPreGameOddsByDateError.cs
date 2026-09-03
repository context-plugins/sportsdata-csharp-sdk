using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsAlternateMarketPreGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsAlternateMarketPreGameOddsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsAlternateMarketPreGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsAlternateMarketPreGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsAlternateMarketPreGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsAlternateMarketPreGameOddsByDateErrorResponse : IErrorResponse<CbbV3OddsAlternateMarketPreGameOddsByDateError>
{
    public static CbbV3OddsAlternateMarketPreGameOddsByDateErrorResponse Instance { get; } = new();

    private CbbV3OddsAlternateMarketPreGameOddsByDateErrorResponse()
    {
    }

    public Task<CbbV3OddsAlternateMarketPreGameOddsByDateError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsAlternateMarketPreGameOddsByDateError.Create(response, ct);
}
