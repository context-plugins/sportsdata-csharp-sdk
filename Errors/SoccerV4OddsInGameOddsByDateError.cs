using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsInGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsInGameOddsByDateError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsInGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsInGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsInGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsInGameOddsByDateErrorResponse : IErrorResponse<SoccerV4OddsInGameOddsByDateError>
{
    public static SoccerV4OddsInGameOddsByDateErrorResponse Instance { get; } = new();

    private SoccerV4OddsInGameOddsByDateErrorResponse()
    {
    }

    public Task<SoccerV4OddsInGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4OddsInGameOddsByDateError.Create(response, ct);
}
