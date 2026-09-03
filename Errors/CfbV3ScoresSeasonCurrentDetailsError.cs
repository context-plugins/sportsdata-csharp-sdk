using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresSeasonCurrentDetailsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresSeasonCurrentDetailsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresSeasonCurrentDetailsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresSeasonCurrentDetailsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresSeasonCurrentDetailsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresSeasonCurrentDetailsErrorResponse : IErrorResponse<CfbV3ScoresSeasonCurrentDetailsError>
{
    public static CfbV3ScoresSeasonCurrentDetailsErrorResponse Instance { get; } = new();

    private CfbV3ScoresSeasonCurrentDetailsErrorResponse()
    {
    }

    public Task<CfbV3ScoresSeasonCurrentDetailsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresSeasonCurrentDetailsError.Create(response, ct);
}
