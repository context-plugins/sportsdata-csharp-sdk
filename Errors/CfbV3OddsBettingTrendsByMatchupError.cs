using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingTrendsByMatchupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingTrendsByMatchupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingTrendsByMatchupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingTrendsByMatchupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingTrendsByMatchupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingTrendsByMatchupErrorResponse : IErrorResponse<CfbV3OddsBettingTrendsByMatchupError>
{
    public static CfbV3OddsBettingTrendsByMatchupErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingTrendsByMatchupErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingTrendsByMatchupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3OddsBettingTrendsByMatchupError.Create(response, ct);
}
