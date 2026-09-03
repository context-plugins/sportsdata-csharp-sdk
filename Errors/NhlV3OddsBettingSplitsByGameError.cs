using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingSplitsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingSplitsByGameError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingSplitsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingSplitsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingSplitsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingSplitsByGameErrorResponse : IErrorResponse<NhlV3OddsBettingSplitsByGameError>
{
    public static NhlV3OddsBettingSplitsByGameErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingSplitsByGameErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingSplitsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsBettingSplitsByGameError.Create(response, ct);
}
