using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresTeamGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresTeamGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresTeamGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresTeamGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresTeamGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresTeamGameStatsByDateLiveFinalErrorResponse : IErrorResponse<NbaV3ScoresTeamGameStatsByDateLiveFinalError>
{
    public static NbaV3ScoresTeamGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private NbaV3ScoresTeamGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<NbaV3ScoresTeamGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3ScoresTeamGameStatsByDateLiveFinalError.Create(response, ct);
}
