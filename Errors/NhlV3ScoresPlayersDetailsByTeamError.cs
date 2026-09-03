using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresPlayersDetailsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresPlayersDetailsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresPlayersDetailsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresPlayersDetailsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresPlayersDetailsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresPlayersDetailsByTeamErrorResponse : IErrorResponse<NhlV3ScoresPlayersDetailsByTeamError>
{
    public static NhlV3ScoresPlayersDetailsByTeamErrorResponse Instance { get; } = new();

    private NhlV3ScoresPlayersDetailsByTeamErrorResponse()
    {
    }

    public Task<NhlV3ScoresPlayersDetailsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresPlayersDetailsByTeamError.Create(response, ct);
}
