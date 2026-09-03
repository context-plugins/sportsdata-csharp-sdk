using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsBettingMarketsByTournamentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsBettingMarketsByTournamentError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsBettingMarketsByTournamentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsBettingMarketsByTournamentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsBettingMarketsByTournamentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsBettingMarketsByTournamentErrorResponse : IErrorResponse<GolfV3OddsBettingMarketsByTournamentError>
{
    public static GolfV3OddsBettingMarketsByTournamentErrorResponse Instance { get; } = new();

    private GolfV3OddsBettingMarketsByTournamentErrorResponse()
    {
    }

    public Task<GolfV3OddsBettingMarketsByTournamentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3OddsBettingMarketsByTournamentError.Create(response, ct);
}
