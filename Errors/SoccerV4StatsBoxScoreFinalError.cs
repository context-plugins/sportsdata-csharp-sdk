using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsBoxScoreFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsBoxScoreFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsBoxScoreFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsBoxScoreFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsBoxScoreFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsBoxScoreFinalErrorResponse : IErrorResponse<SoccerV4StatsBoxScoreFinalError>
{
    public static SoccerV4StatsBoxScoreFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsBoxScoreFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsBoxScoreFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsBoxScoreFinalError.Create(response, ct);
}
