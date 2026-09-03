using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsInGameOddsByWeekSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsInGameOddsByWeekSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsInGameOddsByWeekSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsInGameOddsByWeekSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsInGameOddsByWeekSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsInGameOddsByWeekSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsInGameOddsByWeekSportsbookGroupError>
{
    public static CfbV3OddsInGameOddsByWeekSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsInGameOddsByWeekSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsInGameOddsByWeekSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3OddsInGameOddsByWeekSportsbookGroupError.Create(response, ct);
}
