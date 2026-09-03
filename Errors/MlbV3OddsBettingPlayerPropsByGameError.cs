using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingPlayerPropsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingPlayerPropsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingPlayerPropsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingPlayerPropsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingPlayerPropsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingPlayerPropsByGameErrorResponse : IErrorResponse<MlbV3OddsBettingPlayerPropsByGameError>
{
    public static MlbV3OddsBettingPlayerPropsByGameErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingPlayerPropsByGameErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingPlayerPropsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingPlayerPropsByGameError.Create(response, ct);
}
