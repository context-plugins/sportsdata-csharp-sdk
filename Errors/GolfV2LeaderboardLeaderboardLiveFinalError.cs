using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2LeaderboardLeaderboardLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2LeaderboardLeaderboardLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2LeaderboardLeaderboardLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2LeaderboardLeaderboardLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2LeaderboardLeaderboardLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2LeaderboardLeaderboardLiveFinalErrorResponse : IErrorResponse<GolfV2LeaderboardLeaderboardLiveFinalError>
{
    public static GolfV2LeaderboardLeaderboardLiveFinalErrorResponse Instance { get; } = new();

    private GolfV2LeaderboardLeaderboardLiveFinalErrorResponse()
    {
    }

    public Task<GolfV2LeaderboardLeaderboardLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2LeaderboardLeaderboardLiveFinalError.Create(response, ct);
}
