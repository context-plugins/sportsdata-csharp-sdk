using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>
{
    public static NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Create(response, ct);
}
