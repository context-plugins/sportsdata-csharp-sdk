using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingTrendsByMatchupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingTrendsByMatchupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingTrendsByMatchupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingTrendsByMatchupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingTrendsByMatchupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingTrendsByMatchupErrorResponse : IErrorResponse<CbbV3OddsBettingTrendsByMatchupError>
{
    public static CbbV3OddsBettingTrendsByMatchupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingTrendsByMatchupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingTrendsByMatchupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingTrendsByMatchupError.Create(response, ct);
}
