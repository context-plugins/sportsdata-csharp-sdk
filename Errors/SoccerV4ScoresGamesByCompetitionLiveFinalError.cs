using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresGamesByCompetitionLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresGamesByCompetitionLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresGamesByCompetitionLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresGamesByCompetitionLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresGamesByCompetitionLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresGamesByCompetitionLiveFinalErrorResponse : IErrorResponse<SoccerV4ScoresGamesByCompetitionLiveFinalError>
{
    public static SoccerV4ScoresGamesByCompetitionLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4ScoresGamesByCompetitionLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4ScoresGamesByCompetitionLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresGamesByCompetitionLiveFinalError.Create(response, ct);
}
