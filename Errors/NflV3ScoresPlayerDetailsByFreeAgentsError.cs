using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresPlayerDetailsByFreeAgentsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresPlayerDetailsByFreeAgentsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresPlayerDetailsByFreeAgentsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresPlayerDetailsByFreeAgentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresPlayerDetailsByFreeAgentsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresPlayerDetailsByFreeAgentsErrorResponse : IErrorResponse<NflV3ScoresPlayerDetailsByFreeAgentsError>
{
    public static NflV3ScoresPlayerDetailsByFreeAgentsErrorResponse Instance { get; } = new();

    private NflV3ScoresPlayerDetailsByFreeAgentsErrorResponse()
    {
    }

    public Task<NflV3ScoresPlayerDetailsByFreeAgentsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresPlayerDetailsByFreeAgentsError.Create(response, ct);
}
