using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingMarketsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingMarketsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingMarketsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingMarketsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingMarketsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingMarketsByGameErrorResponse : IErrorResponse<NbaV3OddsBettingMarketsByGameError>
{
    public static NbaV3OddsBettingMarketsByGameErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingMarketsByGameErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingMarketsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsBettingMarketsByGameError.Create(response, ct);
}
