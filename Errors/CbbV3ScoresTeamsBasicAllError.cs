using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresTeamsBasicAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresTeamsBasicAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresTeamsBasicAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresTeamsBasicAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresTeamsBasicAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresTeamsBasicAllErrorResponse : IErrorResponse<CbbV3ScoresTeamsBasicAllError>
{
    public static CbbV3ScoresTeamsBasicAllErrorResponse Instance { get; } = new();

    private CbbV3ScoresTeamsBasicAllErrorResponse()
    {
    }

    public Task<CbbV3ScoresTeamsBasicAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresTeamsBasicAllError.Create(response, ct);
}
