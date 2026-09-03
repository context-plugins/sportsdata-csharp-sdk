using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse : IErrorResponse<GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError>
{
    public static GolfV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse Instance { get; } = new();

    private GolfV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse()
    {
    }

    public Task<GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError.Create(response, ct);
}
