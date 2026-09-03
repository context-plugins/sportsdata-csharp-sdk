using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresPlayerDetailsByInjuredError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresPlayerDetailsByInjuredError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresPlayerDetailsByInjuredError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresPlayerDetailsByInjuredError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresPlayerDetailsByInjuredError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresPlayerDetailsByInjuredErrorResponse : IErrorResponse<CbbV3ScoresPlayerDetailsByInjuredError>
{
    public static CbbV3ScoresPlayerDetailsByInjuredErrorResponse Instance { get; } = new();

    private CbbV3ScoresPlayerDetailsByInjuredErrorResponse()
    {
    }

    public Task<CbbV3ScoresPlayerDetailsByInjuredError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresPlayerDetailsByInjuredError.Create(response, ct);
}
