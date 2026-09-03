using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse : IErrorResponse<NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError>
{
    public static NascarV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse Instance { get; } = new();

    private NascarV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse()
    {
    }

    public Task<NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError.Create(response, ct);
}
