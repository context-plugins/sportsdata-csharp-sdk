using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core.ErrorResponse;
using SportsData.Core.Models;
using SportsData.Models;

namespace SportsData.Errors;

public sealed class CbbV3OddsBettingSplitsByBettingMarketError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingSplitsByBettingMarketError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingSplitsByBettingMarketError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingSplitsByBettingMarketError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingSplitsByBettingMarketError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingSplitsByBettingMarketErrorResponse : IErrorResponse<CbbV3OddsBettingSplitsByBettingMarketError>
{
    public static CbbV3OddsBettingSplitsByBettingMarketErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingSplitsByBettingMarketErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingSplitsByBettingMarketError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingSplitsByBettingMarketError.Create(response, ct);
}
