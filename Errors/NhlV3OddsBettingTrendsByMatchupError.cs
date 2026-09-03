using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingTrendsByMatchupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingTrendsByMatchupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingTrendsByMatchupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingTrendsByMatchupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingTrendsByMatchupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingTrendsByMatchupErrorResponse : IErrorResponse<NhlV3OddsBettingTrendsByMatchupError>
{
    public static NhlV3OddsBettingTrendsByMatchupErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingTrendsByMatchupErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingTrendsByMatchupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsBettingTrendsByMatchupError.Create(response, ct);
}
