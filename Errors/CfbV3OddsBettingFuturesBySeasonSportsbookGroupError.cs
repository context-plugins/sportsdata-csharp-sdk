using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingFuturesBySeasonSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingFuturesBySeasonSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingFuturesBySeasonSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingFuturesBySeasonSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingFuturesBySeasonSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsBettingFuturesBySeasonSportsbookGroupError>
{
    public static CfbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingFuturesBySeasonSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3OddsBettingFuturesBySeasonSportsbookGroupError.Create(response, ct);
}
