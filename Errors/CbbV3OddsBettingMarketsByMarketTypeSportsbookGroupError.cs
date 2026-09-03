using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>
{
    public static CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Create(response, ct);
}
