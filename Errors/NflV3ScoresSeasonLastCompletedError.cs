using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresSeasonLastCompletedError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresSeasonLastCompletedError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresSeasonLastCompletedError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresSeasonLastCompletedError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresSeasonLastCompletedError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresSeasonLastCompletedErrorResponse : IErrorResponse<NflV3ScoresSeasonLastCompletedError>
{
    public static NflV3ScoresSeasonLastCompletedErrorResponse Instance { get; } = new();

    private NflV3ScoresSeasonLastCompletedErrorResponse()
    {
    }

    public Task<NflV3ScoresSeasonLastCompletedError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresSeasonLastCompletedError.Create(response, ct);
}
