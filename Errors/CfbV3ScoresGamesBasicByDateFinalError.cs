using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresGamesBasicByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresGamesBasicByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresGamesBasicByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresGamesBasicByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresGamesBasicByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresGamesBasicByDateFinalErrorResponse : IErrorResponse<CfbV3ScoresGamesBasicByDateFinalError>
{
    public static CfbV3ScoresGamesBasicByDateFinalErrorResponse Instance { get; } = new();

    private CfbV3ScoresGamesBasicByDateFinalErrorResponse()
    {
    }

    public Task<CfbV3ScoresGamesBasicByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresGamesBasicByDateFinalError.Create(response, ct);
}
