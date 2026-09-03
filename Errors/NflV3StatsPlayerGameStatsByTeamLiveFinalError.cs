using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameStatsByTeamLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameStatsByTeamLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameStatsByTeamLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameStatsByTeamLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameStatsByTeamLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameStatsByTeamLiveFinalErrorResponse : IErrorResponse<NflV3StatsPlayerGameStatsByTeamLiveFinalError>
{
    public static NflV3StatsPlayerGameStatsByTeamLiveFinalErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameStatsByTeamLiveFinalErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameStatsByTeamLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsPlayerGameStatsByTeamLiveFinalError.Create(response, ct);
}
