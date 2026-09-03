using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsInGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsInGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsInGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsInGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsInGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsInGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsInGameOddsLineMovementSportsbookGroupError>
{
    public static SoccerV4OddsInGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsInGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsInGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4OddsInGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
