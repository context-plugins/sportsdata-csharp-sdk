using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError>
{
    public static GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError.Create(response, ct);
}
