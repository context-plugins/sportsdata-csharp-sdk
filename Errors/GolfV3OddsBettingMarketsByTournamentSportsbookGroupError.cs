using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsBettingMarketsByTournamentSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsBettingMarketsByTournamentSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsBettingMarketsByTournamentSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsBettingMarketsByTournamentSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsBettingMarketsByTournamentSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsBettingMarketsByTournamentSportsbookGroupErrorResponse : IErrorResponse<GolfV3OddsBettingMarketsByTournamentSportsbookGroupError>
{
    public static GolfV3OddsBettingMarketsByTournamentSportsbookGroupErrorResponse Instance { get; } = new();

    private GolfV3OddsBettingMarketsByTournamentSportsbookGroupErrorResponse()
    {
    }

    public Task<GolfV3OddsBettingMarketsByTournamentSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV3OddsBettingMarketsByTournamentSportsbookGroupError.Create(response, ct);
}
