using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingPlayerPropsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingPlayerPropsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingPlayerPropsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingPlayerPropsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingPlayerPropsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsBettingPlayerPropsByGameSportsbookGroupError>
{
    public static NflV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsBettingPlayerPropsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3OddsBettingPlayerPropsByGameSportsbookGroupError.Create(response, ct);
}
