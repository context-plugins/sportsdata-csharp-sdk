using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingTrendsByMatchupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingTrendsByMatchupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingTrendsByMatchupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingTrendsByMatchupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingTrendsByMatchupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingTrendsByMatchupErrorResponse : IErrorResponse<MlbV3OddsBettingTrendsByMatchupError>
{
    public static MlbV3OddsBettingTrendsByMatchupErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingTrendsByMatchupErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingTrendsByMatchupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingTrendsByMatchupError.Create(response, ct);
}
