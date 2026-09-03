using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsPeriodGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsPeriodGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsPeriodGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsPeriodGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsPeriodGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsPeriodGameOddsLineMovementErrorResponse : IErrorResponse<CfbV3OddsPeriodGameOddsLineMovementError>
{
    public static CfbV3OddsPeriodGameOddsLineMovementErrorResponse Instance { get; } = new();

    private CfbV3OddsPeriodGameOddsLineMovementErrorResponse()
    {
    }

    public Task<CfbV3OddsPeriodGameOddsLineMovementError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3OddsPeriodGameOddsLineMovementError.Create(response, ct);
}
