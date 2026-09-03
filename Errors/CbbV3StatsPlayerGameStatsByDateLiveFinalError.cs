using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsPlayerGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsPlayerGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsPlayerGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsPlayerGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsPlayerGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse : IErrorResponse<CbbV3StatsPlayerGameStatsByDateLiveFinalError>
{
    public static CbbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private CbbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<CbbV3StatsPlayerGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3StatsPlayerGameStatsByDateLiveFinalError.Create(response, ct);
}
