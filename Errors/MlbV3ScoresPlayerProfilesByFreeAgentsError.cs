using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayerProfilesByFreeAgentsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayerProfilesByFreeAgentsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayerProfilesByFreeAgentsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayerProfilesByFreeAgentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayerProfilesByFreeAgentsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayerProfilesByFreeAgentsErrorResponse : IErrorResponse<MlbV3ScoresPlayerProfilesByFreeAgentsError>
{
    public static MlbV3ScoresPlayerProfilesByFreeAgentsErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayerProfilesByFreeAgentsErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayerProfilesByFreeAgentsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayerProfilesByFreeAgentsError.Create(response, ct);
}
