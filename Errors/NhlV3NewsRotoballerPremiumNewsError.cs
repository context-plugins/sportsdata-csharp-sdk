using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3NewsRotoballerPremiumNewsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3NewsRotoballerPremiumNewsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3NewsRotoballerPremiumNewsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3NewsRotoballerPremiumNewsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3NewsRotoballerPremiumNewsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3NewsRotoballerPremiumNewsErrorResponse : IErrorResponse<NhlV3NewsRotoballerPremiumNewsError>
{
    public static NhlV3NewsRotoballerPremiumNewsErrorResponse Instance { get; } = new();

    private NhlV3NewsRotoballerPremiumNewsErrorResponse()
    {
    }

    public Task<NhlV3NewsRotoballerPremiumNewsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3NewsRotoballerPremiumNewsError.Create(response, ct);
}
