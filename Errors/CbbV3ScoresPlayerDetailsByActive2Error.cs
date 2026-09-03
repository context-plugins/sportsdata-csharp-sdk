using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresPlayerDetailsByActive2Error : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresPlayerDetailsByActive2Error(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresPlayerDetailsByActive2Error AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresPlayerDetailsByActive2Error AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresPlayerDetailsByActive2Error> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresPlayerDetailsByActive2ErrorResponse : IErrorResponse<CbbV3ScoresPlayerDetailsByActive2Error>
{
    public static CbbV3ScoresPlayerDetailsByActive2ErrorResponse Instance { get; } = new();

    private CbbV3ScoresPlayerDetailsByActive2ErrorResponse()
    {
    }

    public Task<CbbV3ScoresPlayerDetailsByActive2Error> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresPlayerDetailsByActive2Error.Create(response, ct);
}
