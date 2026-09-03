using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>
{
    public static NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
