using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsBettingSplitsByGameError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsBettingSplitsByGameError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsBettingSplitsByGameError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsBettingSplitsByGameError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsBettingSplitsByGameError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsBettingSplitsByGameErrorResponse : IErrorResponse<MlbV3OddsBettingSplitsByGameError>
{
    public static MlbV3OddsBettingSplitsByGameErrorResponse Instance { get; } = new();

    private MlbV3OddsBettingSplitsByGameErrorResponse()
    {
    }

    public Task<MlbV3OddsBettingSplitsByGameError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsBettingSplitsByGameError.Create(response, ct);
}
