using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresWeekLastCompletedError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresWeekLastCompletedError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresWeekLastCompletedError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresWeekLastCompletedError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresWeekLastCompletedError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresWeekLastCompletedErrorResponse : IErrorResponse<NflV3ScoresWeekLastCompletedError>
{
    public static NflV3ScoresWeekLastCompletedErrorResponse Instance { get; } = new();

    private NflV3ScoresWeekLastCompletedErrorResponse()
    {
    }

    public Task<NflV3ScoresWeekLastCompletedError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresWeekLastCompletedError.Create(response, ct);
}
