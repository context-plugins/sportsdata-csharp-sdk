using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3NewsRotoballerPremiumNewsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3NewsRotoballerPremiumNewsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3NewsRotoballerPremiumNewsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3NewsRotoballerPremiumNewsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3NewsRotoballerPremiumNewsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3NewsRotoballerPremiumNewsErrorResponse : IErrorResponse<NflV3NewsRotoballerPremiumNewsError>
{
    public static NflV3NewsRotoballerPremiumNewsErrorResponse Instance { get; } = new();

    private NflV3NewsRotoballerPremiumNewsErrorResponse()
    {
    }

    public Task<NflV3NewsRotoballerPremiumNewsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3NewsRotoballerPremiumNewsError.Create(response, ct);
}
