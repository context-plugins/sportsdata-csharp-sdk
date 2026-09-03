using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsBettingEventsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsBettingEventsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsBettingEventsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsBettingEventsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsBettingEventsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsBettingEventsBySeasonErrorResponse : IErrorResponse<CbbV3OddsBettingEventsBySeasonError>
{
    public static CbbV3OddsBettingEventsBySeasonErrorResponse Instance { get; } = new();

    private CbbV3OddsBettingEventsBySeasonErrorResponse()
    {
    }

    public Task<CbbV3OddsBettingEventsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsBettingEventsBySeasonError.Create(response, ct);
}
