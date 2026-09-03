using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingSplitsByBettingMarketError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingSplitsByBettingMarketError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingSplitsByBettingMarketError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingSplitsByBettingMarketError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingSplitsByBettingMarketError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingSplitsByBettingMarketErrorResponse : IErrorResponse<MlbV3OddsBettingSplitsByBettingMarketError>
{
    public static MlbV3OddsBettingSplitsByBettingMarketErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingSplitsByBettingMarketErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingSplitsByBettingMarketError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingSplitsByBettingMarketError.Create(response, ct);
}
