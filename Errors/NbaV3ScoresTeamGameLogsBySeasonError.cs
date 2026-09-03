using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresTeamGameLogsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresTeamGameLogsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresTeamGameLogsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresTeamGameLogsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresTeamGameLogsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresTeamGameLogsBySeasonErrorResponse : IErrorResponse<NbaV3ScoresTeamGameLogsBySeasonError>
{
    public static NbaV3ScoresTeamGameLogsBySeasonErrorResponse Instance { get; } = new();

    private NbaV3ScoresTeamGameLogsBySeasonErrorResponse()
    {
    }

    public Task<NbaV3ScoresTeamGameLogsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresTeamGameLogsBySeasonError.Create(response, ct);
}
