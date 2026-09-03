using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsPreGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsPreGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsPreGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsPreGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsPreGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsPreGameOddsLineMovementErrorResponse : IErrorResponse<SoccerV4OddsPreGameOddsLineMovementError>
{
    public static SoccerV4OddsPreGameOddsLineMovementErrorResponse Instance { get; } = new();

    private SoccerV4OddsPreGameOddsLineMovementErrorResponse()
    {
    }

    public Task<SoccerV4OddsPreGameOddsLineMovementError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4OddsPreGameOddsLineMovementError.Create(response, ct);
}
