using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsPlayerSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsPlayerSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsPlayerSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsPlayerSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsPlayerSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsPlayerSeasonStatsByTeamErrorResponse : IErrorResponse<NbaV3StatsPlayerSeasonStatsByTeamError>
{
    public static NbaV3StatsPlayerSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private NbaV3StatsPlayerSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<NbaV3StatsPlayerSeasonStatsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsPlayerSeasonStatsByTeamError.Create(response, ct);
}
