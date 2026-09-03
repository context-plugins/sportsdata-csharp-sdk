using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresTeamProfilesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresTeamProfilesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresTeamProfilesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresTeamProfilesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresTeamProfilesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresTeamProfilesBySeasonErrorResponse : IErrorResponse<NflV3ScoresTeamProfilesBySeasonError>
{
    public static NflV3ScoresTeamProfilesBySeasonErrorResponse Instance { get; } = new();

    private NflV3ScoresTeamProfilesBySeasonErrorResponse()
    {
    }

    public Task<NflV3ScoresTeamProfilesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresTeamProfilesBySeasonError.Create(response, ct);
}
