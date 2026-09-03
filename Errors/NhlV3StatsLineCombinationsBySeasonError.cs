using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3StatsLineCombinationsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3StatsLineCombinationsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3StatsLineCombinationsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3StatsLineCombinationsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3StatsLineCombinationsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3StatsLineCombinationsBySeasonErrorResponse : IErrorResponse<NhlV3StatsLineCombinationsBySeasonError>
{
    public static NhlV3StatsLineCombinationsBySeasonErrorResponse Instance { get; } = new();

    private NhlV3StatsLineCombinationsBySeasonErrorResponse()
    {
    }

    public Task<NhlV3StatsLineCombinationsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3StatsLineCombinationsBySeasonError.Create(response, ct);
}
