using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalErrorResponse : IErrorResponse<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError>
{
    public static GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalErrorResponse Instance { get; } = new();

    private GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalErrorResponse()
    {
    }

    public Task<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError.Create(response, ct);
}
