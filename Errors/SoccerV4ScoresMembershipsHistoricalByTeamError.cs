using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresMembershipsHistoricalByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresMembershipsHistoricalByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresMembershipsHistoricalByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresMembershipsHistoricalByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresMembershipsHistoricalByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresMembershipsHistoricalByTeamErrorResponse : IErrorResponse<SoccerV4ScoresMembershipsHistoricalByTeamError>
{
    public static SoccerV4ScoresMembershipsHistoricalByTeamErrorResponse Instance { get; } = new();

    private SoccerV4ScoresMembershipsHistoricalByTeamErrorResponse()
    {
    }

    public Task<SoccerV4ScoresMembershipsHistoricalByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresMembershipsHistoricalByTeamError.Create(response, ct);
}
