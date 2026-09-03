using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3NewsRotoballerPremiumNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3NewsRotoballerPremiumNewsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3NewsRotoballerPremiumNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3NewsRotoballerPremiumNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3NewsRotoballerPremiumNewsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3NewsRotoballerPremiumNewsByDateErrorResponse : IErrorResponse<NbaV3NewsRotoballerPremiumNewsByDateError>
{
    public static NbaV3NewsRotoballerPremiumNewsByDateErrorResponse Instance { get; } = new();

    private NbaV3NewsRotoballerPremiumNewsByDateErrorResponse()
    {
    }

    public Task<NbaV3NewsRotoballerPremiumNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3NewsRotoballerPremiumNewsByDateError.Create(response, ct);
}
