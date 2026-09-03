using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresNewsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresNewsByDateError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresNewsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresNewsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresNewsByDateError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresNewsByDateErrorResponse : IErrorResponse<NhlV3ScoresNewsByDateError>
{
    public static NhlV3ScoresNewsByDateErrorResponse Instance { get; } = new();

    private NhlV3ScoresNewsByDateErrorResponse()
    {
    }

    public Task<NhlV3ScoresNewsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresNewsByDateError.Create(response, ct);
}
