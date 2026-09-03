using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayersDetailsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayersDetailsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayersDetailsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayersDetailsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayersDetailsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayersDetailsByTeamErrorResponse : IErrorResponse<MlbV3ScoresPlayersDetailsByTeamError>
{
    public static MlbV3ScoresPlayersDetailsByTeamErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayersDetailsByTeamErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayersDetailsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayersDetailsByTeamError.Create(response, ct);
}
