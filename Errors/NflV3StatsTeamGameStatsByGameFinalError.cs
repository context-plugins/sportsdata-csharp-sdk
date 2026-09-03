using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsTeamGameStatsByGameFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsTeamGameStatsByGameFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsTeamGameStatsByGameFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsTeamGameStatsByGameFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsTeamGameStatsByGameFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsTeamGameStatsByGameFinalErrorResponse : IErrorResponse<NflV3StatsTeamGameStatsByGameFinalError>
{
    public static NflV3StatsTeamGameStatsByGameFinalErrorResponse Instance { get; } = new();

    private NflV3StatsTeamGameStatsByGameFinalErrorResponse()
    {
    }

    public Task<NflV3StatsTeamGameStatsByGameFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsTeamGameStatsByGameFinalError.Create(response, ct);
}
