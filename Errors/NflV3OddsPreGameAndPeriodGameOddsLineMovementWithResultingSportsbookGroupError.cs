using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>
{
    public static NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Create(response, ct);
}
