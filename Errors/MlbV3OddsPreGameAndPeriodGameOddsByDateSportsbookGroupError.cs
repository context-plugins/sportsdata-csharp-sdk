using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>
{
    public static MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Create(response, ct);
}
