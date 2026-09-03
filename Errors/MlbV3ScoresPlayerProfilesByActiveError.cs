using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayerProfilesByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayerProfilesByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayerProfilesByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayerProfilesByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayerProfilesByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayerProfilesByActiveErrorResponse : IErrorResponse<MlbV3ScoresPlayerProfilesByActiveError>
{
    public static MlbV3ScoresPlayerProfilesByActiveErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayerProfilesByActiveErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayerProfilesByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayerProfilesByActiveError.Create(response, ct);
}
