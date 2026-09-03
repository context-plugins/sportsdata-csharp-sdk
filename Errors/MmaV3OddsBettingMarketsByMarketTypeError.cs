using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3OddsBettingMarketsByMarketTypeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3OddsBettingMarketsByMarketTypeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3OddsBettingMarketsByMarketTypeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3OddsBettingMarketsByMarketTypeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3OddsBettingMarketsByMarketTypeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3OddsBettingMarketsByMarketTypeErrorResponse : IErrorResponse<MmaV3OddsBettingMarketsByMarketTypeError>
{
    public static MmaV3OddsBettingMarketsByMarketTypeErrorResponse Instance { get; } = new();

    private MmaV3OddsBettingMarketsByMarketTypeErrorResponse()
    {
    }

    public Task<MmaV3OddsBettingMarketsByMarketTypeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3OddsBettingMarketsByMarketTypeError.Create(response, ct);
}
