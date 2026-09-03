using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingMarketsByEventError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingMarketsByEventError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingMarketsByEventError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingMarketsByEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingMarketsByEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingMarketsByEventErrorResponse : IErrorResponse<CbbV3OddsBettingMarketsByEventError>
{
    public static CbbV3OddsBettingMarketsByEventErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingMarketsByEventErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingMarketsByEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingMarketsByEventError.Create(response, ct);
}
