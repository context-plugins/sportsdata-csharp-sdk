using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingMarketsByEventError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingMarketsByEventError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingMarketsByEventError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingMarketsByEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingMarketsByEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingMarketsByEventErrorResponse : IErrorResponse<MlbV3OddsBettingMarketsByEventError>
{
    public static MlbV3OddsBettingMarketsByEventErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingMarketsByEventErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingMarketsByEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingMarketsByEventError.Create(response, ct);
}
