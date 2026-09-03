using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresPlayerProfilesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresPlayerProfilesByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresPlayerProfilesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresPlayerProfilesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresPlayerProfilesByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresPlayerProfilesByTeamErrorResponse : IErrorResponse<CbbV3ScoresPlayerProfilesByTeamError>
{
    public static CbbV3ScoresPlayerProfilesByTeamErrorResponse Instance { get; } = new();

    private CbbV3ScoresPlayerProfilesByTeamErrorResponse()
    {
    }

    public Task<CbbV3ScoresPlayerProfilesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresPlayerProfilesByTeamError.Create(response, ct);
}
