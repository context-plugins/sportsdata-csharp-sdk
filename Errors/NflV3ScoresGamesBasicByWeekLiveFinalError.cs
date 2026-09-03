using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresGamesBasicByWeekLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresGamesBasicByWeekLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresGamesBasicByWeekLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresGamesBasicByWeekLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresGamesBasicByWeekLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresGamesBasicByWeekLiveFinalErrorResponse : IErrorResponse<NflV3ScoresGamesBasicByWeekLiveFinalError>
{
    public static NflV3ScoresGamesBasicByWeekLiveFinalErrorResponse Instance { get; } = new();

    private NflV3ScoresGamesBasicByWeekLiveFinalErrorResponse()
    {
    }

    public Task<NflV3ScoresGamesBasicByWeekLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresGamesBasicByWeekLiveFinalError.Create(response, ct);
}
