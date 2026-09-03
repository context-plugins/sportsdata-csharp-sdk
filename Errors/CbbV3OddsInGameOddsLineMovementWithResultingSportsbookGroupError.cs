using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>
{
    public static CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Create(response, ct);
}
