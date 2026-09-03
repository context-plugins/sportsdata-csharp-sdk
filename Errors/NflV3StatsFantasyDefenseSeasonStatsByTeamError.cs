using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsFantasyDefenseSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsFantasyDefenseSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsFantasyDefenseSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsFantasyDefenseSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsFantasyDefenseSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsFantasyDefenseSeasonStatsByTeamErrorResponse : IErrorResponse<NflV3StatsFantasyDefenseSeasonStatsByTeamError>
{
    public static NflV3StatsFantasyDefenseSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private NflV3StatsFantasyDefenseSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<NflV3StatsFantasyDefenseSeasonStatsByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsFantasyDefenseSeasonStatsByTeamError.Create(response, ct);
}
