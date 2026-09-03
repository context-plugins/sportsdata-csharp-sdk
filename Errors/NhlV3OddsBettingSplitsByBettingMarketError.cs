using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingSplitsByBettingMarketError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingSplitsByBettingMarketError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingSplitsByBettingMarketError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingSplitsByBettingMarketError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingSplitsByBettingMarketError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingSplitsByBettingMarketErrorResponse : IErrorResponse<NhlV3OddsBettingSplitsByBettingMarketError>
{
    public static NhlV3OddsBettingSplitsByBettingMarketErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingSplitsByBettingMarketErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingSplitsByBettingMarketError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsBettingSplitsByBettingMarketError.Create(response, ct);
}
