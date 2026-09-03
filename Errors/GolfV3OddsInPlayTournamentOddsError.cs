using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsInPlayTournamentOddsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsInPlayTournamentOddsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsInPlayTournamentOddsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsInPlayTournamentOddsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsInPlayTournamentOddsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsInPlayTournamentOddsErrorResponse : IErrorResponse<GolfV3OddsInPlayTournamentOddsError>
{
    public static GolfV3OddsInPlayTournamentOddsErrorResponse Instance { get; } = new();

    private GolfV3OddsInPlayTournamentOddsErrorResponse()
    {
    }

    public Task<GolfV3OddsInPlayTournamentOddsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3OddsInPlayTournamentOddsError.Create(response, ct);
}
