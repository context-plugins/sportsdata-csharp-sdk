using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresTeamProfilesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresTeamProfilesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresTeamProfilesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresTeamProfilesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresTeamProfilesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresTeamProfilesBySeasonErrorResponse : IErrorResponse<NbaV3ScoresTeamProfilesBySeasonError>
{
    public static NbaV3ScoresTeamProfilesBySeasonErrorResponse Instance { get; } = new();

    private NbaV3ScoresTeamProfilesBySeasonErrorResponse()
    {
    }

    public Task<NbaV3ScoresTeamProfilesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresTeamProfilesBySeasonError.Create(response, ct);
}
