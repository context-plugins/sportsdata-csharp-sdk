using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsBoxScoreLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsBoxScoreLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsBoxScoreLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsBoxScoreLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsBoxScoreLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsBoxScoreLiveFinalErrorResponse : IErrorResponse<SoccerV4StatsBoxScoreLiveFinalError>
{
    public static SoccerV4StatsBoxScoreLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsBoxScoreLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsBoxScoreLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsBoxScoreLiveFinalError.Create(response, ct);
}
