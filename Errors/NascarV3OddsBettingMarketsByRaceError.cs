using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsBettingMarketsByRaceError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsBettingMarketsByRaceError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsBettingMarketsByRaceError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsBettingMarketsByRaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsBettingMarketsByRaceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsBettingMarketsByRaceErrorResponse : IErrorResponse<NascarV3OddsBettingMarketsByRaceError>
{
    public static NascarV3OddsBettingMarketsByRaceErrorResponse Instance { get; } = new();

    private NascarV3OddsBettingMarketsByRaceErrorResponse()
    {
    }

    public Task<NascarV3OddsBettingMarketsByRaceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsBettingMarketsByRaceError.Create(response, ct);
}
