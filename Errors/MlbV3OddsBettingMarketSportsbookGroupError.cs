using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingMarketSportsbookGroupErrorResponse : IErrorResponse<MlbV3OddsBettingMarketSportsbookGroupError>
{
    public static MlbV3OddsBettingMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingMarketSportsbookGroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingMarketSportsbookGroupError.Create(response, ct);
}
