using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingPlayerPropsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingPlayerPropsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingPlayerPropsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingPlayerPropsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingPlayerPropsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingPlayerPropsByGameErrorResponse : IErrorResponse<NhlV3OddsBettingPlayerPropsByGameError>
{
    public static NhlV3OddsBettingPlayerPropsByGameErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingPlayerPropsByGameErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingPlayerPropsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsBettingPlayerPropsByGameError.Create(response, ct);
}
