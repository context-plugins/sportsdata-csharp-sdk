using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError>
{
    public static NbaV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError.Create(response, ct);
}
