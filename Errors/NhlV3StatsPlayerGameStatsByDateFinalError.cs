using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3StatsPlayerGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3StatsPlayerGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3StatsPlayerGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3StatsPlayerGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3StatsPlayerGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3StatsPlayerGameStatsByDateFinalErrorResponse : IErrorResponse<NhlV3StatsPlayerGameStatsByDateFinalError>
{
    public static NhlV3StatsPlayerGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private NhlV3StatsPlayerGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<NhlV3StatsPlayerGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3StatsPlayerGameStatsByDateFinalError.Create(response, ct);
}
