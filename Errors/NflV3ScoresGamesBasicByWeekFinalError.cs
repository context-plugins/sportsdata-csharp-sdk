using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresGamesBasicByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresGamesBasicByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresGamesBasicByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresGamesBasicByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresGamesBasicByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresGamesBasicByWeekFinalErrorResponse : IErrorResponse<NflV3ScoresGamesBasicByWeekFinalError>
{
    public static NflV3ScoresGamesBasicByWeekFinalErrorResponse Instance { get; } = new();

    private NflV3ScoresGamesBasicByWeekFinalErrorResponse()
    {
    }

    public Task<NflV3ScoresGamesBasicByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresGamesBasicByWeekFinalError.Create(response, ct);
}
