using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresTeamGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresTeamGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresTeamGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresTeamGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresTeamGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresTeamGameStatsByDateLiveFinalErrorResponse : IErrorResponse<SoccerV4ScoresTeamGameStatsByDateLiveFinalError>
{
    public static SoccerV4ScoresTeamGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4ScoresTeamGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4ScoresTeamGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresTeamGameStatsByDateLiveFinalError.Create(response, ct);
}
