using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>
{
    public static NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Create(response, ct);
}
