using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresPlayersProfilesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresPlayersProfilesByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresPlayersProfilesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresPlayersProfilesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresPlayersProfilesByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresPlayersProfilesByTeamErrorResponse : IErrorResponse<NbaV3ScoresPlayersProfilesByTeamError>
{
    public static NbaV3ScoresPlayersProfilesByTeamErrorResponse Instance { get; } = new();

    private NbaV3ScoresPlayersProfilesByTeamErrorResponse()
    {
    }

    public Task<NbaV3ScoresPlayersProfilesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresPlayersProfilesByTeamError.Create(response, ct);
}
