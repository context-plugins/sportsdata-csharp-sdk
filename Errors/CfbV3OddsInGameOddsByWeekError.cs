using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core.ErrorResponse;
using SportsData.Core.Models;
using SportsData.Models;

namespace SportsData.Errors;

public sealed class CfbV3OddsInGameOddsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsInGameOddsByWeekError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsInGameOddsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsInGameOddsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsInGameOddsByWeekError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsInGameOddsByWeekErrorResponse : IErrorResponse<CfbV3OddsInGameOddsByWeekError>
{
    public static CfbV3OddsInGameOddsByWeekErrorResponse Instance { get; } = new();

    private CfbV3OddsInGameOddsByWeekErrorResponse()
    {
    }

    public Task<CfbV3OddsInGameOddsByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3OddsInGameOddsByWeekError.Create(response, ct);
}
