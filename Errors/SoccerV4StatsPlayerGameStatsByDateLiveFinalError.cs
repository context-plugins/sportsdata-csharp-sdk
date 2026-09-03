using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsPlayerGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsPlayerGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsPlayerGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsPlayerGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsPlayerGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsPlayerGameStatsByDateLiveFinalErrorResponse : IErrorResponse<SoccerV4StatsPlayerGameStatsByDateLiveFinalError>
{
    public static SoccerV4StatsPlayerGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsPlayerGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsPlayerGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4StatsPlayerGameStatsByDateLiveFinalError.Create(response, ct);
}
