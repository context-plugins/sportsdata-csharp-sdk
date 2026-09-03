using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresSchedulesBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresSchedulesBasicError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresSchedulesBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresSchedulesBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresSchedulesBasicError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresSchedulesBasicErrorResponse : IErrorResponse<CbbV3ScoresSchedulesBasicError>
{
    public static CbbV3ScoresSchedulesBasicErrorResponse Instance { get; } = new();

    private CbbV3ScoresSchedulesBasicErrorResponse()
    {
    }

    public Task<CbbV3ScoresSchedulesBasicError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresSchedulesBasicError.Create(response, ct);
}
