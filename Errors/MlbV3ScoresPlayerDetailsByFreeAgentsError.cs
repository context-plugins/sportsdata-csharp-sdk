using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayerDetailsByFreeAgentsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayerDetailsByFreeAgentsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayerDetailsByFreeAgentsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayerDetailsByFreeAgentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayerDetailsByFreeAgentsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayerDetailsByFreeAgentsErrorResponse : IErrorResponse<MlbV3ScoresPlayerDetailsByFreeAgentsError>
{
    public static MlbV3ScoresPlayerDetailsByFreeAgentsErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayerDetailsByFreeAgentsErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayerDetailsByFreeAgentsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayerDetailsByFreeAgentsError.Create(response, ct);
}
