using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>
{
    public static CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Create(response, ct);
}
