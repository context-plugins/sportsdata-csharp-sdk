using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core.ErrorResponse;
using SportsData.Core.Models;
using SportsData.Models;

namespace SportsData.Errors;

public sealed class CfbV3StatsPlayerSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3StatsPlayerSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3StatsPlayerSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3StatsPlayerSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3StatsPlayerSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3StatsPlayerSeasonStatsByTeamErrorResponse : IErrorResponse<CfbV3StatsPlayerSeasonStatsByTeamError>
{
    public static CfbV3StatsPlayerSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private CfbV3StatsPlayerSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<CfbV3StatsPlayerSeasonStatsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3StatsPlayerSeasonStatsByTeamError.Create(response, ct);
}
