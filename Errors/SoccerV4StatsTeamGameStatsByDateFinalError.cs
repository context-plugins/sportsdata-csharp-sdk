using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsTeamGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsTeamGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsTeamGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsTeamGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsTeamGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsTeamGameStatsByDateFinalErrorResponse : IErrorResponse<SoccerV4StatsTeamGameStatsByDateFinalError>
{
    public static SoccerV4StatsTeamGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsTeamGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsTeamGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsTeamGameStatsByDateFinalError.Create(response, ct);
}
