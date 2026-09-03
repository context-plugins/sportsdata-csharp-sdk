using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresPlayerDetailsByFreeAgentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresPlayerDetailsByFreeAgentError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresPlayerDetailsByFreeAgentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresPlayerDetailsByFreeAgentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresPlayerDetailsByFreeAgentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresPlayerDetailsByFreeAgentErrorResponse : IErrorResponse<NbaV3ScoresPlayerDetailsByFreeAgentError>
{
    public static NbaV3ScoresPlayerDetailsByFreeAgentErrorResponse Instance { get; } = new();

    private NbaV3ScoresPlayerDetailsByFreeAgentErrorResponse()
    {
    }

    public Task<NbaV3ScoresPlayerDetailsByFreeAgentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresPlayerDetailsByFreeAgentError.Create(response, ct);
}
