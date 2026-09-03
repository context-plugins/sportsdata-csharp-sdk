using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresSeasonTypeCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresSeasonTypeCurrentError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresSeasonTypeCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresSeasonTypeCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresSeasonTypeCurrentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresSeasonTypeCurrentErrorResponse : IErrorResponse<CfbV3ScoresSeasonTypeCurrentError>
{
    public static CfbV3ScoresSeasonTypeCurrentErrorResponse Instance { get; } = new();

    private CfbV3ScoresSeasonTypeCurrentErrorResponse()
    {
    }

    public Task<CfbV3ScoresSeasonTypeCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresSeasonTypeCurrentError.Create(response, ct);
}
