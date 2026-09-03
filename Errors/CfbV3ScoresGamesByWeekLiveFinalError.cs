using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresGamesByWeekLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresGamesByWeekLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresGamesByWeekLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresGamesByWeekLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresGamesByWeekLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresGamesByWeekLiveFinalErrorResponse : IErrorResponse<CfbV3ScoresGamesByWeekLiveFinalError>
{
    public static CfbV3ScoresGamesByWeekLiveFinalErrorResponse Instance { get; } = new();

    private CfbV3ScoresGamesByWeekLiveFinalErrorResponse()
    {
    }

    public Task<CfbV3ScoresGamesByWeekLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresGamesByWeekLiveFinalError.Create(response, ct);
}
