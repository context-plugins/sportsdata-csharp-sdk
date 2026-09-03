using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>
{
    public static NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.Create(response, ct);
}
