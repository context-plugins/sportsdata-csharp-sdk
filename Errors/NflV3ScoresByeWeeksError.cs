using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresByeWeeksError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresByeWeeksError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresByeWeeksError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresByeWeeksError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresByeWeeksError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresByeWeeksErrorResponse : IErrorResponse<NflV3ScoresByeWeeksError>
{
    public static NflV3ScoresByeWeeksErrorResponse Instance { get; } = new();

    private NflV3ScoresByeWeeksErrorResponse()
    {
    }

    public Task<NflV3ScoresByeWeeksError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresByeWeeksError.Create(response, ct);
}
