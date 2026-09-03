using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsFantasyPointsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsFantasyPointsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsFantasyPointsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsFantasyPointsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsFantasyPointsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsFantasyPointsByDateErrorResponse : IErrorResponse<MlbV3StatsFantasyPointsByDateError>
{
    public static MlbV3StatsFantasyPointsByDateErrorResponse Instance { get; } = new();

    private MlbV3StatsFantasyPointsByDateErrorResponse()
    {
    }

    public Task<MlbV3StatsFantasyPointsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsFantasyPointsByDateError.Create(response, ct);
}
