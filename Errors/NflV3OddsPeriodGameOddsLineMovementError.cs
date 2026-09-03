using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsPeriodGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsPeriodGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsPeriodGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsPeriodGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsPeriodGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsPeriodGameOddsLineMovementErrorResponse : IErrorResponse<NflV3OddsPeriodGameOddsLineMovementError>
{
    public static NflV3OddsPeriodGameOddsLineMovementErrorResponse Instance { get; } = new();

    private NflV3OddsPeriodGameOddsLineMovementErrorResponse()
    {
    }

    public Task<NflV3OddsPeriodGameOddsLineMovementError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsPeriodGameOddsLineMovementError.Create(response, ct);
}
