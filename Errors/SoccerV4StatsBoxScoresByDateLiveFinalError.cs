using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsBoxScoresByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsBoxScoresByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsBoxScoresByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsBoxScoresByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsBoxScoresByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsBoxScoresByDateLiveFinalErrorResponse : IErrorResponse<SoccerV4StatsBoxScoresByDateLiveFinalError>
{
    public static SoccerV4StatsBoxScoresByDateLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsBoxScoresByDateLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsBoxScoresByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsBoxScoresByDateLiveFinalError.Create(response, ct);
}
