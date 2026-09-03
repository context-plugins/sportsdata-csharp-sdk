using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsBettingMarketsByMarketTypeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsBettingMarketsByMarketTypeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsBettingMarketsByMarketTypeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsBettingMarketsByMarketTypeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsBettingMarketsByMarketTypeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsBettingMarketsByMarketTypeErrorResponse : IErrorResponse<NascarV3OddsBettingMarketsByMarketTypeError>
{
    public static NascarV3OddsBettingMarketsByMarketTypeErrorResponse Instance { get; } = new();

    private NascarV3OddsBettingMarketsByMarketTypeErrorResponse()
    {
    }

    public Task<NascarV3OddsBettingMarketsByMarketTypeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsBettingMarketsByMarketTypeError.Create(response, ct);
}
