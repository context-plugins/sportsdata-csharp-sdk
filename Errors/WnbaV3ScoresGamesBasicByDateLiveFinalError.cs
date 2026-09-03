using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresGamesBasicByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresGamesBasicByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresGamesBasicByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresGamesBasicByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresGamesBasicByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresGamesBasicByDateLiveFinalErrorResponse : IErrorResponse<WnbaV3ScoresGamesBasicByDateLiveFinalError>
{
    public static WnbaV3ScoresGamesBasicByDateLiveFinalErrorResponse Instance { get; } = new();

    private WnbaV3ScoresGamesBasicByDateLiveFinalErrorResponse()
    {
    }

    public Task<WnbaV3ScoresGamesBasicByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresGamesBasicByDateLiveFinalError.Create(response, ct);
}
