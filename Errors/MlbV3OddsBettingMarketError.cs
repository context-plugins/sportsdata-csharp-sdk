using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingMarketError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingMarketError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingMarketError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingMarketError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingMarketError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingMarketErrorResponse : IErrorResponse<MlbV3OddsBettingMarketError>
{
    public static MlbV3OddsBettingMarketErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingMarketErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingMarketError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingMarketError.Create(response, ct);
}
