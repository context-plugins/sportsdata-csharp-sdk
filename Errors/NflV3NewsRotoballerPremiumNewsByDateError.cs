using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3NewsRotoballerPremiumNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3NewsRotoballerPremiumNewsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3NewsRotoballerPremiumNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3NewsRotoballerPremiumNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3NewsRotoballerPremiumNewsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3NewsRotoballerPremiumNewsByDateErrorResponse : IErrorResponse<NflV3NewsRotoballerPremiumNewsByDateError>
{
    public static NflV3NewsRotoballerPremiumNewsByDateErrorResponse Instance { get; } = new();

    private NflV3NewsRotoballerPremiumNewsByDateErrorResponse()
    {
    }

    public Task<NflV3NewsRotoballerPremiumNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3NewsRotoballerPremiumNewsByDateError.Create(response, ct);
}
