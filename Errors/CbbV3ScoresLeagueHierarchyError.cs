using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresLeagueHierarchyError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresLeagueHierarchyError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresLeagueHierarchyError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresLeagueHierarchyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresLeagueHierarchyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresLeagueHierarchyErrorResponse : IErrorResponse<CbbV3ScoresLeagueHierarchyError>
{
    public static CbbV3ScoresLeagueHierarchyErrorResponse Instance { get; } = new();

    private CbbV3ScoresLeagueHierarchyErrorResponse()
    {
    }

    public Task<CbbV3ScoresLeagueHierarchyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresLeagueHierarchyError.Create(response, ct);
}
