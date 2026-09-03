using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingPlayerPropsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingPlayerPropsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingPlayerPropsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingPlayerPropsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingPlayerPropsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingPlayerPropsByGameErrorResponse : IErrorResponse<CbbV3OddsBettingPlayerPropsByGameError>
{
    public static CbbV3OddsBettingPlayerPropsByGameErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingPlayerPropsByGameErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingPlayerPropsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingPlayerPropsByGameError.Create(response, ct);
}
