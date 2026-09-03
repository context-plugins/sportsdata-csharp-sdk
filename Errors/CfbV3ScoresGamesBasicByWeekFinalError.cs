using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresGamesBasicByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresGamesBasicByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresGamesBasicByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresGamesBasicByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresGamesBasicByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresGamesBasicByWeekFinalErrorResponse : IErrorResponse<CfbV3ScoresGamesBasicByWeekFinalError>
{
    public static CfbV3ScoresGamesBasicByWeekFinalErrorResponse Instance { get; } = new();

    private CfbV3ScoresGamesBasicByWeekFinalErrorResponse()
    {
    }

    public Task<CfbV3ScoresGamesBasicByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresGamesBasicByWeekFinalError.Create(response, ct);
}
