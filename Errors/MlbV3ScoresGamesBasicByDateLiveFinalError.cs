using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresGamesBasicByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresGamesBasicByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresGamesBasicByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresGamesBasicByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresGamesBasicByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresGamesBasicByDateLiveFinalErrorResponse : IErrorResponse<MlbV3ScoresGamesBasicByDateLiveFinalError>
{
    public static MlbV3ScoresGamesBasicByDateLiveFinalErrorResponse Instance { get; } = new();

    private MlbV3ScoresGamesBasicByDateLiveFinalErrorResponse()
    {
    }

    public Task<MlbV3ScoresGamesBasicByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresGamesBasicByDateLiveFinalError.Create(response, ct);
}
