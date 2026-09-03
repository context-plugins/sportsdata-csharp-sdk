using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsPeriodGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsPeriodGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsPeriodGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsPeriodGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsPeriodGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsPeriodGameOddsLineMovementErrorResponse : IErrorResponse<NbaV3OddsPeriodGameOddsLineMovementError>
{
    public static NbaV3OddsPeriodGameOddsLineMovementErrorResponse Instance { get; } = new();

    private NbaV3OddsPeriodGameOddsLineMovementErrorResponse()
    {
    }

    public Task<NbaV3OddsPeriodGameOddsLineMovementError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsPeriodGameOddsLineMovementError.Create(response, ct);
}
