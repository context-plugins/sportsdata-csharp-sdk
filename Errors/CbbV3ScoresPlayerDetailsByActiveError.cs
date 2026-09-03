using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresPlayerDetailsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresPlayerDetailsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresPlayerDetailsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresPlayerDetailsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresPlayerDetailsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresPlayerDetailsByActiveErrorResponse : IErrorResponse<CbbV3ScoresPlayerDetailsByActiveError>
{
    public static CbbV3ScoresPlayerDetailsByActiveErrorResponse Instance { get; } = new();

    private CbbV3ScoresPlayerDetailsByActiveErrorResponse()
    {
    }

    public Task<CbbV3ScoresPlayerDetailsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresPlayerDetailsByActiveError.Create(response, ct);
}
