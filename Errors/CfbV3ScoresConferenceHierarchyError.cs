using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresConferenceHierarchyError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresConferenceHierarchyError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresConferenceHierarchyError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresConferenceHierarchyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresConferenceHierarchyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresConferenceHierarchyErrorResponse : IErrorResponse<CfbV3ScoresConferenceHierarchyError>
{
    public static CfbV3ScoresConferenceHierarchyErrorResponse Instance { get; } = new();

    private CfbV3ScoresConferenceHierarchyErrorResponse()
    {
    }

    public Task<CfbV3ScoresConferenceHierarchyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresConferenceHierarchyError.Create(response, ct);
}
