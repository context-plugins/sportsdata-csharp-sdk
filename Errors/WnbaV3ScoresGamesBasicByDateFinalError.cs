using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresGamesBasicByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresGamesBasicByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresGamesBasicByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresGamesBasicByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresGamesBasicByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresGamesBasicByDateFinalErrorResponse : IErrorResponse<WnbaV3ScoresGamesBasicByDateFinalError>
{
    public static WnbaV3ScoresGamesBasicByDateFinalErrorResponse Instance { get; } = new();

    private WnbaV3ScoresGamesBasicByDateFinalErrorResponse()
    {
    }

    public Task<WnbaV3ScoresGamesBasicByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresGamesBasicByDateFinalError.Create(response, ct);
}
