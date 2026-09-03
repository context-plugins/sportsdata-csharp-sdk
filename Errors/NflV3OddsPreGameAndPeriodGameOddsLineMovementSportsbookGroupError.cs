using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>
{
    public static NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
