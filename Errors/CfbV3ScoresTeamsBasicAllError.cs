using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresTeamsBasicAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresTeamsBasicAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresTeamsBasicAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresTeamsBasicAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresTeamsBasicAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresTeamsBasicAllErrorResponse : IErrorResponse<CfbV3ScoresTeamsBasicAllError>
{
    public static CfbV3ScoresTeamsBasicAllErrorResponse Instance { get; } = new();

    private CfbV3ScoresTeamsBasicAllErrorResponse()
    {
    }

    public Task<CfbV3ScoresTeamsBasicAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresTeamsBasicAllError.Create(response, ct);
}
