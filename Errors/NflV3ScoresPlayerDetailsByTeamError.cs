using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresPlayerDetailsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresPlayerDetailsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresPlayerDetailsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresPlayerDetailsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresPlayerDetailsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresPlayerDetailsByTeamErrorResponse : IErrorResponse<NflV3ScoresPlayerDetailsByTeamError>
{
    public static NflV3ScoresPlayerDetailsByTeamErrorResponse Instance { get; } = new();

    private NflV3ScoresPlayerDetailsByTeamErrorResponse()
    {
    }

    public Task<NflV3ScoresPlayerDetailsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresPlayerDetailsByTeamError.Create(response, ct);
}
