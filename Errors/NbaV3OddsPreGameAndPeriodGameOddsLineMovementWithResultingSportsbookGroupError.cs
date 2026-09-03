using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>
{
    public static NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Create(response, ct);
}
