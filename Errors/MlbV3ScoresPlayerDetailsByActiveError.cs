using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresPlayerDetailsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresPlayerDetailsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresPlayerDetailsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresPlayerDetailsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresPlayerDetailsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresPlayerDetailsByActiveErrorResponse : IErrorResponse<MlbV3ScoresPlayerDetailsByActiveError>
{
    public static MlbV3ScoresPlayerDetailsByActiveErrorResponse Instance { get; } = new();

    private MlbV3ScoresPlayerDetailsByActiveErrorResponse()
    {
    }

    public Task<MlbV3ScoresPlayerDetailsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresPlayerDetailsByActiveError.Create(response, ct);
}
