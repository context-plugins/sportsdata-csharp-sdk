using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2RaceresultfinalLeaderboardFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2RaceresultfinalLeaderboardFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2RaceresultfinalLeaderboardFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2RaceresultfinalLeaderboardFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2RaceresultfinalLeaderboardFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2RaceresultfinalLeaderboardFinalErrorResponse : IErrorResponse<NascarV2RaceresultfinalLeaderboardFinalError>
{
    public static NascarV2RaceresultfinalLeaderboardFinalErrorResponse Instance { get; } = new();

    private NascarV2RaceresultfinalLeaderboardFinalErrorResponse()
    {
    }

    public Task<NascarV2RaceresultfinalLeaderboardFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NascarV2RaceresultfinalLeaderboardFinalError.Create(response, ct);
}
