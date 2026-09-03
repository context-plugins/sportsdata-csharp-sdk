using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>
{
    public static CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.Create(response, ct);
}
