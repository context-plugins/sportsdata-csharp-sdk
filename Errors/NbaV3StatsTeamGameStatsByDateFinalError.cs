using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsTeamGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsTeamGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsTeamGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsTeamGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsTeamGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsTeamGameStatsByDateFinalErrorResponse : IErrorResponse<NbaV3StatsTeamGameStatsByDateFinalError>
{
    public static NbaV3StatsTeamGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private NbaV3StatsTeamGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<NbaV3StatsTeamGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsTeamGameStatsByDateFinalError.Create(response, ct);
}
