using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsInGameOddsLineMovementSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsInGameOddsLineMovementSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsInGameOddsLineMovementSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsInGameOddsLineMovementSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsInGameOddsLineMovementSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsInGameOddsLineMovementSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsInGameOddsLineMovementSportsbookGroupError>
{
    public static NflV3OddsInGameOddsLineMovementSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsInGameOddsLineMovementSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsInGameOddsLineMovementSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3OddsInGameOddsLineMovementSportsbookGroupError.Create(response, ct);
}
