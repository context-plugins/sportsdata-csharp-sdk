using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresGamesBySeasonLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresGamesBySeasonLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresGamesBySeasonLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresGamesBySeasonLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresGamesBySeasonLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresGamesBySeasonLiveFinalErrorResponse : IErrorResponse<NflV3ScoresGamesBySeasonLiveFinalError>
{
    public static NflV3ScoresGamesBySeasonLiveFinalErrorResponse Instance { get; } = new();

    private NflV3ScoresGamesBySeasonLiveFinalErrorResponse()
    {
    }

    public Task<NflV3ScoresGamesBySeasonLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresGamesBySeasonLiveFinalError.Create(response, ct);
}
