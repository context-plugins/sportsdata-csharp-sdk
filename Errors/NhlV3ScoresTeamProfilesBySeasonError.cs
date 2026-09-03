using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresTeamProfilesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresTeamProfilesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresTeamProfilesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresTeamProfilesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresTeamProfilesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresTeamProfilesBySeasonErrorResponse : IErrorResponse<NhlV3ScoresTeamProfilesBySeasonError>
{
    public static NhlV3ScoresTeamProfilesBySeasonErrorResponse Instance { get; } = new();

    private NhlV3ScoresTeamProfilesBySeasonErrorResponse()
    {
    }

    public Task<NhlV3ScoresTeamProfilesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresTeamProfilesBySeasonError.Create(response, ct);
}
