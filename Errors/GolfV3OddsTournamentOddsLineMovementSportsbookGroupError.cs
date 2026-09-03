using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsTournamentOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsTournamentOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsTournamentOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsTournamentOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsTournamentOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsTournamentOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<GolfV3OddsTournamentOddsLineMovementSportsbookGroupError>
{
    public static GolfV3OddsTournamentOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private GolfV3OddsTournamentOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<GolfV3OddsTournamentOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV3OddsTournamentOddsLineMovementSportsbookGroupError.Create(response, ct);
}
