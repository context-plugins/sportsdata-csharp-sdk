using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingPlayerPropsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingPlayerPropsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingPlayerPropsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingPlayerPropsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingPlayerPropsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingPlayerPropsByGameErrorResponse : IErrorResponse<CfbV3OddsBettingPlayerPropsByGameError>
{
    public static CfbV3OddsBettingPlayerPropsByGameErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingPlayerPropsByGameErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingPlayerPropsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3OddsBettingPlayerPropsByGameError.Create(response, ct);
}
