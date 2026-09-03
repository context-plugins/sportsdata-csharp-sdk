using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsInGameOddsByWeekSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsInGameOddsByWeekSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsInGameOddsByWeekSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsInGameOddsByWeekSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsInGameOddsByWeekSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsInGameOddsByWeekSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsInGameOddsByWeekSportsbookGroupError>
{
    public static NflV3OddsInGameOddsByWeekSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsInGameOddsByWeekSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsInGameOddsByWeekSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3OddsInGameOddsByWeekSportsbookGroupError.Create(response, ct);
}
