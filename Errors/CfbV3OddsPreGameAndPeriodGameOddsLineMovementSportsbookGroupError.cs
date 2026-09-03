using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>
{
    public static CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
