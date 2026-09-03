using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresGamesBasicByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresGamesBasicByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresGamesBasicByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresGamesBasicByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresGamesBasicByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresGamesBasicByDateFinalErrorResponse : IErrorResponse<MlbV3ScoresGamesBasicByDateFinalError>
{
    public static MlbV3ScoresGamesBasicByDateFinalErrorResponse Instance { get; } = new();

    private MlbV3ScoresGamesBasicByDateFinalErrorResponse()
    {
    }

    public Task<MlbV3ScoresGamesBasicByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresGamesBasicByDateFinalError.Create(response, ct);
}
