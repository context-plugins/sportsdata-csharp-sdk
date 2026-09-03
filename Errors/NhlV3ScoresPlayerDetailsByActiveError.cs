using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresPlayerDetailsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresPlayerDetailsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresPlayerDetailsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresPlayerDetailsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresPlayerDetailsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresPlayerDetailsByActiveErrorResponse : IErrorResponse<NhlV3ScoresPlayerDetailsByActiveError>
{
    public static NhlV3ScoresPlayerDetailsByActiveErrorResponse Instance { get; } = new();

    private NhlV3ScoresPlayerDetailsByActiveErrorResponse()
    {
    }

    public Task<NhlV3ScoresPlayerDetailsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresPlayerDetailsByActiveError.Create(response, ct);
}
