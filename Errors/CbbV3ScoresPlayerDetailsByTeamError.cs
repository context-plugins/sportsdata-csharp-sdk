using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresPlayerDetailsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresPlayerDetailsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresPlayerDetailsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresPlayerDetailsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresPlayerDetailsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresPlayerDetailsByTeamErrorResponse : IErrorResponse<CbbV3ScoresPlayerDetailsByTeamError>
{
    public static CbbV3ScoresPlayerDetailsByTeamErrorResponse Instance { get; } = new();

    private CbbV3ScoresPlayerDetailsByTeamErrorResponse()
    {
    }

    public Task<CbbV3ScoresPlayerDetailsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresPlayerDetailsByTeamError.Create(response, ct);
}
