using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2LeaderboardbasicLeaderboardBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2LeaderboardbasicLeaderboardBasicError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2LeaderboardbasicLeaderboardBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2LeaderboardbasicLeaderboardBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2LeaderboardbasicLeaderboardBasicError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2LeaderboardbasicLeaderboardBasicErrorResponse : IErrorResponse<GolfV2LeaderboardbasicLeaderboardBasicError>
{
    public static GolfV2LeaderboardbasicLeaderboardBasicErrorResponse Instance { get; } = new();

    private GolfV2LeaderboardbasicLeaderboardBasicErrorResponse()
    {
    }

    public Task<GolfV2LeaderboardbasicLeaderboardBasicError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2LeaderboardbasicLeaderboardBasicError.Create(response, ct);
}
