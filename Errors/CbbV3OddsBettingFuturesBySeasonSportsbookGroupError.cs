using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingFuturesBySeasonSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingFuturesBySeasonSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingFuturesBySeasonSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingFuturesBySeasonSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingFuturesBySeasonSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse : IErrorResponse<CbbV3OddsBettingFuturesBySeasonSportsbookGroupError>
{
    public static CbbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingFuturesBySeasonSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3OddsBettingFuturesBySeasonSportsbookGroupError.Create(response, ct);
}
