using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingFuturesBySeasonSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingFuturesBySeasonSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingFuturesBySeasonSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingFuturesBySeasonSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingFuturesBySeasonSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse : IErrorResponse<NflV3OddsBettingFuturesBySeasonSportsbookGroupError>
{
    public static NflV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse Instance { get; } = new();

    private NflV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse()
    {
    }

    public Task<NflV3OddsBettingFuturesBySeasonSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3OddsBettingFuturesBySeasonSportsbookGroupError.Create(response, ct);
}
