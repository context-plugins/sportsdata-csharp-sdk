using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingFuturesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingFuturesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingFuturesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingFuturesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingFuturesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingFuturesBySeasonErrorResponse : IErrorResponse<CbbV3OddsBettingFuturesBySeasonError>
{
    public static CbbV3OddsBettingFuturesBySeasonErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingFuturesBySeasonErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingFuturesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingFuturesBySeasonError.Create(response, ct);
}
