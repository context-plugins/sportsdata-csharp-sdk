using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsInjuriesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsInjuriesByTeamError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsInjuriesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsInjuriesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsInjuriesByTeamError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsInjuriesByTeamErrorResponse : IErrorResponse<NflV3StatsInjuriesByTeamError>
{
    public static NflV3StatsInjuriesByTeamErrorResponse Instance { get; } = new();

    private NflV3StatsInjuriesByTeamErrorResponse()
    {
    }

    public Task<NflV3StatsInjuriesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsInjuriesByTeamError.Create(response, ct);
}
