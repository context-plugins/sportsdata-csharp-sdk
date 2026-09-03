using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsPlayerGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsPlayerGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsPlayerGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsPlayerGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsPlayerGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsPlayerGameStatsByDateFinalErrorResponse : IErrorResponse<SoccerV4StatsPlayerGameStatsByDateFinalError>
{
    public static SoccerV4StatsPlayerGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private SoccerV4StatsPlayerGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<SoccerV4StatsPlayerGameStatsByDateFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4StatsPlayerGameStatsByDateFinalError.Create(response, ct);
}
