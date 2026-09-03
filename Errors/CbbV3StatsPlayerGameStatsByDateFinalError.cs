using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsPlayerGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsPlayerGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsPlayerGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsPlayerGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsPlayerGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsPlayerGameStatsByDateFinalErrorResponse : IErrorResponse<CbbV3StatsPlayerGameStatsByDateFinalError>
{
    public static CbbV3StatsPlayerGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private CbbV3StatsPlayerGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<CbbV3StatsPlayerGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsPlayerGameStatsByDateFinalError.Create(response, ct);
}
