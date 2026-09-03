using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresGamesByWeekLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresGamesByWeekLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresGamesByWeekLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresGamesByWeekLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresGamesByWeekLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresGamesByWeekLiveFinalErrorResponse : IErrorResponse<NflV3ScoresGamesByWeekLiveFinalError>
{
    public static NflV3ScoresGamesByWeekLiveFinalErrorResponse Instance { get; } = new();

    private NflV3ScoresGamesByWeekLiveFinalErrorResponse()
    {
    }

    public Task<NflV3ScoresGamesByWeekLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresGamesByWeekLiveFinalError.Create(response, ct);
}
