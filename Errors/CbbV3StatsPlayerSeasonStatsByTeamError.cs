using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsPlayerSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsPlayerSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsPlayerSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsPlayerSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsPlayerSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsPlayerSeasonStatsByTeamErrorResponse : IErrorResponse<CbbV3StatsPlayerSeasonStatsByTeamError>
{
    public static CbbV3StatsPlayerSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private CbbV3StatsPlayerSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<CbbV3StatsPlayerSeasonStatsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsPlayerSeasonStatsByTeamError.Create(response, ct);
}
