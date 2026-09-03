using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingPlayerPropsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingPlayerPropsByGameError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingPlayerPropsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingPlayerPropsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingPlayerPropsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingPlayerPropsByGameErrorResponse : IErrorResponse<NflV3OddsBettingPlayerPropsByGameError>
{
    public static NflV3OddsBettingPlayerPropsByGameErrorResponse Instance { get; } = new();

    private NflV3OddsBettingPlayerPropsByGameErrorResponse()
    {
    }

    public Task<NflV3OddsBettingPlayerPropsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsBettingPlayerPropsByGameError.Create(response, ct);
}
