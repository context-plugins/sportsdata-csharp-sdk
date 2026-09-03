using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresPlayerDetailsByRookieDraftYearError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresPlayerDetailsByRookieDraftYearError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresPlayerDetailsByRookieDraftYearError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresPlayerDetailsByRookieDraftYearError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresPlayerDetailsByRookieDraftYearError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresPlayerDetailsByRookieDraftYearErrorResponse : IErrorResponse<NflV3ScoresPlayerDetailsByRookieDraftYearError>
{
    public static NflV3ScoresPlayerDetailsByRookieDraftYearErrorResponse Instance { get; } = new();

    private NflV3ScoresPlayerDetailsByRookieDraftYearErrorResponse()
    {
    }

    public Task<NflV3ScoresPlayerDetailsByRookieDraftYearError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ScoresPlayerDetailsByRookieDraftYearError.Create(response, ct);
}
