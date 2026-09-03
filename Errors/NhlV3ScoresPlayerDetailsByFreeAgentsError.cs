using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresPlayerDetailsByFreeAgentsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresPlayerDetailsByFreeAgentsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresPlayerDetailsByFreeAgentsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresPlayerDetailsByFreeAgentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresPlayerDetailsByFreeAgentsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresPlayerDetailsByFreeAgentsErrorResponse : IErrorResponse<NhlV3ScoresPlayerDetailsByFreeAgentsError>
{
    public static NhlV3ScoresPlayerDetailsByFreeAgentsErrorResponse Instance { get; } = new();

    private NhlV3ScoresPlayerDetailsByFreeAgentsErrorResponse()
    {
    }

    public Task<NhlV3ScoresPlayerDetailsByFreeAgentsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresPlayerDetailsByFreeAgentsError.Create(response, ct);
}
