using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3OddsBettingFighterPropsByEventError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3OddsBettingFighterPropsByEventError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3OddsBettingFighterPropsByEventError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3OddsBettingFighterPropsByEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3OddsBettingFighterPropsByEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3OddsBettingFighterPropsByEventErrorResponse : IErrorResponse<MmaV3OddsBettingFighterPropsByEventError>
{
    public static MmaV3OddsBettingFighterPropsByEventErrorResponse Instance { get; } = new();

    private MmaV3OddsBettingFighterPropsByEventErrorResponse()
    {
    }

    public Task<MmaV3OddsBettingFighterPropsByEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3OddsBettingFighterPropsByEventError.Create(response, ct);
}
