using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsTeamHittingVsStartingPitcherError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsTeamHittingVsStartingPitcherError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsTeamHittingVsStartingPitcherError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsTeamHittingVsStartingPitcherError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsTeamHittingVsStartingPitcherError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsTeamHittingVsStartingPitcherErrorResponse : IErrorResponse<MlbV3StatsTeamHittingVsStartingPitcherError>
{
    public static MlbV3StatsTeamHittingVsStartingPitcherErrorResponse Instance { get; } = new();

    private MlbV3StatsTeamHittingVsStartingPitcherErrorResponse()
    {
    }

    public Task<MlbV3StatsTeamHittingVsStartingPitcherError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsTeamHittingVsStartingPitcherError.Create(response, ct);
}
