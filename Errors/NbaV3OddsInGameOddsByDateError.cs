using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsInGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsInGameOddsByDateError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsInGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsInGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsInGameOddsByDateError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsInGameOddsByDateErrorResponse : IErrorResponse<NbaV3OddsInGameOddsByDateError>
{
    public static NbaV3OddsInGameOddsByDateErrorResponse Instance { get; } = new();

    private NbaV3OddsInGameOddsByDateErrorResponse()
    {
    }

    public Task<NbaV3OddsInGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsInGameOddsByDateError.Create(response, ct);
}
