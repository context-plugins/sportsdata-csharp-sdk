using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>
{
    public static SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Create(response, ct);
}
