using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresPlayerProfilesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresPlayerProfilesByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresPlayerProfilesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresPlayerProfilesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresPlayerProfilesByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresPlayerProfilesByTeamErrorResponse : IErrorResponse<NflV3ScoresPlayerProfilesByTeamError>
{
    public static NflV3ScoresPlayerProfilesByTeamErrorResponse Instance { get; } = new();

    private NflV3ScoresPlayerProfilesByTeamErrorResponse()
    {
    }

    public Task<NflV3ScoresPlayerProfilesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresPlayerProfilesByTeamError.Create(response, ct);
}
