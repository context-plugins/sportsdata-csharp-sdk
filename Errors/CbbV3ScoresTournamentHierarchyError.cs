using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresTournamentHierarchyError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresTournamentHierarchyError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresTournamentHierarchyError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresTournamentHierarchyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresTournamentHierarchyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresTournamentHierarchyErrorResponse : IErrorResponse<CbbV3ScoresTournamentHierarchyError>
{
    public static CbbV3ScoresTournamentHierarchyErrorResponse Instance { get; } = new();

    private CbbV3ScoresTournamentHierarchyErrorResponse()
    {
    }

    public Task<CbbV3ScoresTournamentHierarchyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresTournamentHierarchyError.Create(response, ct);
}
