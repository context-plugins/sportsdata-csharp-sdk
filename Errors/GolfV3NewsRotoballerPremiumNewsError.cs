using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3NewsRotoballerPremiumNewsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3NewsRotoballerPremiumNewsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3NewsRotoballerPremiumNewsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3NewsRotoballerPremiumNewsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3NewsRotoballerPremiumNewsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3NewsRotoballerPremiumNewsErrorResponse : IErrorResponse<GolfV3NewsRotoballerPremiumNewsError>
{
    public static GolfV3NewsRotoballerPremiumNewsErrorResponse Instance { get; } = new();

    private GolfV3NewsRotoballerPremiumNewsErrorResponse()
    {
    }

    public Task<GolfV3NewsRotoballerPremiumNewsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3NewsRotoballerPremiumNewsError.Create(response, ct);
}
