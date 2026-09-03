using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsInGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsInGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsInGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsInGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsInGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsInGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsInGameOddsByDateSportsbookGroupError>
{
    public static NhlV3OddsInGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsInGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsInGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3OddsInGameOddsByDateSportsbookGroupError.Create(response, ct);
}
