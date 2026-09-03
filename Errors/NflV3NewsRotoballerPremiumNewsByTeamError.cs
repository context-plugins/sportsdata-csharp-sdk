using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3NewsRotoballerPremiumNewsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3NewsRotoballerPremiumNewsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3NewsRotoballerPremiumNewsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3NewsRotoballerPremiumNewsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3NewsRotoballerPremiumNewsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3NewsRotoballerPremiumNewsByTeamErrorResponse : IErrorResponse<NflV3NewsRotoballerPremiumNewsByTeamError>
{
    public static NflV3NewsRotoballerPremiumNewsByTeamErrorResponse Instance { get; } = new();

    private NflV3NewsRotoballerPremiumNewsByTeamErrorResponse()
    {
    }

    public Task<NflV3NewsRotoballerPremiumNewsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3NewsRotoballerPremiumNewsByTeamError.Create(response, ct);
}
