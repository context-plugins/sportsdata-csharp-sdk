using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsPlayerGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsPlayerGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsPlayerGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsPlayerGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsPlayerGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse : IErrorResponse<MlbV3StatsPlayerGameStatsByDateLiveFinalError>
{
    public static MlbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private MlbV3StatsPlayerGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<MlbV3StatsPlayerGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3StatsPlayerGameStatsByDateLiveFinalError.Create(response, ct);
}
