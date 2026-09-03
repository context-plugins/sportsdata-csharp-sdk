using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresPlayersProfilesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresPlayersProfilesByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresPlayersProfilesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresPlayersProfilesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresPlayersProfilesByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresPlayersProfilesByTeamErrorResponse : IErrorResponse<NhlV3ScoresPlayersProfilesByTeamError>
{
    public static NhlV3ScoresPlayersProfilesByTeamErrorResponse Instance { get; } = new();

    private NhlV3ScoresPlayersProfilesByTeamErrorResponse()
    {
    }

    public Task<NhlV3ScoresPlayersProfilesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresPlayersProfilesByTeamError.Create(response, ct);
}
