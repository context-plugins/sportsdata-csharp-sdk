using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayerProfilesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayerProfilesByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayerProfilesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayerProfilesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayerProfilesByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayerProfilesByTeamErrorResponse : IErrorResponse<MlbV3ScoresPlayerProfilesByTeamError>
{
    public static MlbV3ScoresPlayerProfilesByTeamErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayerProfilesByTeamErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayerProfilesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayerProfilesByTeamError.Create(response, ct);
}
