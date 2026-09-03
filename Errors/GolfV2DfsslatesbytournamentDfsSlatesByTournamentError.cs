using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2DfsslatesbytournamentDfsSlatesByTournamentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2DfsslatesbytournamentDfsSlatesByTournamentError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2DfsslatesbytournamentDfsSlatesByTournamentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2DfsslatesbytournamentDfsSlatesByTournamentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2DfsslatesbytournamentDfsSlatesByTournamentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2DfsslatesbytournamentDfsSlatesByTournamentErrorResponse : IErrorResponse<GolfV2DfsslatesbytournamentDfsSlatesByTournamentError>
{
    public static GolfV2DfsslatesbytournamentDfsSlatesByTournamentErrorResponse Instance { get; } = new();

    private GolfV2DfsslatesbytournamentDfsSlatesByTournamentErrorResponse()
    {
    }

    public Task<GolfV2DfsslatesbytournamentDfsSlatesByTournamentError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.Create(response, ct);
}
