using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3NewsRotoballerPremiumNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3NewsRotoballerPremiumNewsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3NewsRotoballerPremiumNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3NewsRotoballerPremiumNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3NewsRotoballerPremiumNewsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3NewsRotoballerPremiumNewsByDateErrorResponse : IErrorResponse<MlbV3NewsRotoballerPremiumNewsByDateError>
{
    public static MlbV3NewsRotoballerPremiumNewsByDateErrorResponse Instance { get; } = new();

    private MlbV3NewsRotoballerPremiumNewsByDateErrorResponse()
    {
    }

    public Task<MlbV3NewsRotoballerPremiumNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3NewsRotoballerPremiumNewsByDateError.Create(response, ct);
}
