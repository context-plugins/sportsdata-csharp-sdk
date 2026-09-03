using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsPlayerGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsPlayerGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsPlayerGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsPlayerGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsPlayerGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsPlayerGameStatsByDateFinalErrorResponse : IErrorResponse<MlbV3StatsPlayerGameStatsByDateFinalError>
{
    public static MlbV3StatsPlayerGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private MlbV3StatsPlayerGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<MlbV3StatsPlayerGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsPlayerGameStatsByDateFinalError.Create(response, ct);
}
