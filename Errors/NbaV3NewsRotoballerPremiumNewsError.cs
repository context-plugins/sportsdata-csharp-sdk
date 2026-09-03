using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3NewsRotoballerPremiumNewsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3NewsRotoballerPremiumNewsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3NewsRotoballerPremiumNewsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3NewsRotoballerPremiumNewsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3NewsRotoballerPremiumNewsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3NewsRotoballerPremiumNewsErrorResponse : IErrorResponse<NbaV3NewsRotoballerPremiumNewsError>
{
    public static NbaV3NewsRotoballerPremiumNewsErrorResponse Instance { get; } = new();

    private NbaV3NewsRotoballerPremiumNewsErrorResponse()
    {
    }

    public Task<NbaV3NewsRotoballerPremiumNewsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3NewsRotoballerPremiumNewsError.Create(response, ct);
}
