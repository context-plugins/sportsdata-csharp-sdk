using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresTimeframesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresTimeframesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresTimeframesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresTimeframesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresTimeframesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresTimeframesErrorResponse : IErrorResponse<NflV3ScoresTimeframesError>
{
    public static NflV3ScoresTimeframesErrorResponse Instance { get; } = new();

    private NflV3ScoresTimeframesErrorResponse()
    {
    }

    public Task<NflV3ScoresTimeframesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresTimeframesError.Create(response, ct);
}
