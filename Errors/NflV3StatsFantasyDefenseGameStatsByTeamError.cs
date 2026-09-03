using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsFantasyDefenseGameStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsFantasyDefenseGameStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsFantasyDefenseGameStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsFantasyDefenseGameStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsFantasyDefenseGameStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsFantasyDefenseGameStatsByTeamErrorResponse : IErrorResponse<NflV3StatsFantasyDefenseGameStatsByTeamError>
{
    public static NflV3StatsFantasyDefenseGameStatsByTeamErrorResponse Instance { get; } = new();

    private NflV3StatsFantasyDefenseGameStatsByTeamErrorResponse()
    {
    }

    public Task<NflV3StatsFantasyDefenseGameStatsByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsFantasyDefenseGameStatsByTeamError.Create(response, ct);
}
