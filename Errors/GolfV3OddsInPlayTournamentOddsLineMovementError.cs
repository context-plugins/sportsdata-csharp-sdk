using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsInPlayTournamentOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsInPlayTournamentOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsInPlayTournamentOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsInPlayTournamentOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsInPlayTournamentOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsInPlayTournamentOddsLineMovementErrorResponse : IErrorResponse<GolfV3OddsInPlayTournamentOddsLineMovementError>
{
    public static GolfV3OddsInPlayTournamentOddsLineMovementErrorResponse Instance { get; } = new();

    private GolfV3OddsInPlayTournamentOddsLineMovementErrorResponse()
    {
    }

    public Task<GolfV3OddsInPlayTournamentOddsLineMovementError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV3OddsInPlayTournamentOddsLineMovementError.Create(response, ct);
}
