using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3NewsRotoballerPremiumNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3NewsRotoballerPremiumNewsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3NewsRotoballerPremiumNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3NewsRotoballerPremiumNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3NewsRotoballerPremiumNewsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3NewsRotoballerPremiumNewsByDateErrorResponse : IErrorResponse<NhlV3NewsRotoballerPremiumNewsByDateError>
{
    public static NhlV3NewsRotoballerPremiumNewsByDateErrorResponse Instance { get; } = new();

    private NhlV3NewsRotoballerPremiumNewsByDateErrorResponse()
    {
    }

    public Task<NhlV3NewsRotoballerPremiumNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3NewsRotoballerPremiumNewsByDateError.Create(response, ct);
}
