using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsInGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsInGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsInGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsInGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsInGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsInGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsInGameOddsByDateSportsbookGroupError>
{
    public static NbaV3OddsInGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsInGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsInGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3OddsInGameOddsByDateSportsbookGroupError.Create(response, ct);
}
