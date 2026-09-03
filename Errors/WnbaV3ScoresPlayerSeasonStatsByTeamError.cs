using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresPlayerSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresPlayerSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresPlayerSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresPlayerSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresPlayerSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresPlayerSeasonStatsByTeamErrorResponse : IErrorResponse<WnbaV3ScoresPlayerSeasonStatsByTeamError>
{
    public static WnbaV3ScoresPlayerSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private WnbaV3ScoresPlayerSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<WnbaV3ScoresPlayerSeasonStatsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresPlayerSeasonStatsByTeamError.Create(response, ct);
}
