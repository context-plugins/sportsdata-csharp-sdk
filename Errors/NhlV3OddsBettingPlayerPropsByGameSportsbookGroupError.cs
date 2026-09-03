using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError>
{
    public static NhlV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError.Create(response, ct);
}
