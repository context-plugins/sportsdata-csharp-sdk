using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalErrorResponse : IErrorResponse<GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError>
{
    public static GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalErrorResponse Instance { get; } = new();

    private GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalErrorResponse()
    {
    }

    public Task<GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError.Create(response, ct);
}
