using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsInGameOddsByDateSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsInGameOddsByDateSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsInGameOddsByDateSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsInGameOddsByDateSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsInGameOddsByDateSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsInGameOddsByDateSportsbookGroupErrorResponse : IErrorResponse<MlbV3OddsInGameOddsByDateSportsbookGroupError>
{
    public static MlbV3OddsInGameOddsByDateSportsbookGroupErrorResponse Instance { get; } = new();

    private MlbV3OddsInGameOddsByDateSportsbookGroupErrorResponse()
    {
    }

    public Task<MlbV3OddsInGameOddsByDateSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3OddsInGameOddsByDateSportsbookGroupError.Create(response, ct);
}
