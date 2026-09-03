using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>
{
    public static CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
