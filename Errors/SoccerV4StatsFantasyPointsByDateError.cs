using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4StatsFantasyPointsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4StatsFantasyPointsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4StatsFantasyPointsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4StatsFantasyPointsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4StatsFantasyPointsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4StatsFantasyPointsByDateErrorResponse : IErrorResponse<SoccerV4StatsFantasyPointsByDateError>
{
    public static SoccerV4StatsFantasyPointsByDateErrorResponse Instance { get; } = new();

    private SoccerV4StatsFantasyPointsByDateErrorResponse()
    {
    }

    public Task<SoccerV4StatsFantasyPointsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4StatsFantasyPointsByDateError.Create(response, ct);
}
