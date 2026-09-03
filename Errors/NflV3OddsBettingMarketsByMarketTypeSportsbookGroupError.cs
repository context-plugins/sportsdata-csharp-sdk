using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError>
{
    public static NflV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Create(response, ct);
}
