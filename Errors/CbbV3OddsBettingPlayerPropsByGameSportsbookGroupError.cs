using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError>
{
    public static CbbV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError.Create(response, ct);
}
