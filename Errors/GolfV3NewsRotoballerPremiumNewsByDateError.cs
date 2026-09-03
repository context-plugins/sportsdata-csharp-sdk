using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3NewsRotoballerPremiumNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3NewsRotoballerPremiumNewsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3NewsRotoballerPremiumNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3NewsRotoballerPremiumNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3NewsRotoballerPremiumNewsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3NewsRotoballerPremiumNewsByDateErrorResponse : IErrorResponse<GolfV3NewsRotoballerPremiumNewsByDateError>
{
    public static GolfV3NewsRotoballerPremiumNewsByDateErrorResponse Instance { get; } = new();

    private GolfV3NewsRotoballerPremiumNewsByDateErrorResponse()
    {
    }

    public Task<GolfV3NewsRotoballerPremiumNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3NewsRotoballerPremiumNewsByDateError.Create(response, ct);
}
