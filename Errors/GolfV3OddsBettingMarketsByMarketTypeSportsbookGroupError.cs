using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse : IErrorResponse<GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError>
{
    public static GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse Instance { get; } = new();

    private GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse()
    {
    }

    public Task<GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Create(response, ct);
}
