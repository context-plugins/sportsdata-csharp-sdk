using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsFantasyPointsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsFantasyPointsByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsFantasyPointsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsFantasyPointsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsFantasyPointsByWeekError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsFantasyPointsByWeekErrorResponse : IErrorResponse<NflV3StatsFantasyPointsByWeekError>
{
    public static NflV3StatsFantasyPointsByWeekErrorResponse Instance { get; } = new();

    private NflV3StatsFantasyPointsByWeekErrorResponse()
    {
    }

    public Task<NflV3StatsFantasyPointsByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsFantasyPointsByWeekError.Create(response, ct);
}
