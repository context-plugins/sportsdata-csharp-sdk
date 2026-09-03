using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingTrendsByMatchupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingTrendsByMatchupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingTrendsByMatchupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingTrendsByMatchupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingTrendsByMatchupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingTrendsByMatchupErrorResponse : IErrorResponse<NflV3OddsBettingTrendsByMatchupError>
{
    public static NflV3OddsBettingTrendsByMatchupErrorResponse Instance { get; } = new();

    private NflV3OddsBettingTrendsByMatchupErrorResponse()
    {
    }

    public Task<NflV3OddsBettingTrendsByMatchupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsBettingTrendsByMatchupError.Create(response, ct);
}
