using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CwbbV3ScoresLeagueHierarchyError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CwbbV3ScoresLeagueHierarchyError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CwbbV3ScoresLeagueHierarchyError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CwbbV3ScoresLeagueHierarchyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CwbbV3ScoresLeagueHierarchyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CwbbV3ScoresLeagueHierarchyErrorResponse : IErrorResponse<CwbbV3ScoresLeagueHierarchyError>
{
    public static CwbbV3ScoresLeagueHierarchyErrorResponse Instance { get; } = new();

    private CwbbV3ScoresLeagueHierarchyErrorResponse()
    {
    }

    public Task<CwbbV3ScoresLeagueHierarchyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CwbbV3ScoresLeagueHierarchyError.Create(response, ct);
}
