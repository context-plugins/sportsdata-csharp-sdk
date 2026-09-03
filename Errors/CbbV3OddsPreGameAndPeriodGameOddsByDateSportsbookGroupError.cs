using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>
{
    public static CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Create(response, ct);
}
