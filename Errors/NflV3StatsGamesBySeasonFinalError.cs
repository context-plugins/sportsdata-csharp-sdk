using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsGamesBySeasonFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsGamesBySeasonFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsGamesBySeasonFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsGamesBySeasonFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsGamesBySeasonFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsGamesBySeasonFinalErrorResponse : IErrorResponse<NflV3StatsGamesBySeasonFinalError>
{
    public static NflV3StatsGamesBySeasonFinalErrorResponse Instance { get; } = new();

    private NflV3StatsGamesBySeasonFinalErrorResponse()
    {
    }

    public Task<NflV3StatsGamesBySeasonFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsGamesBySeasonFinalError.Create(response, ct);
}
