using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3StatsFightFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3StatsFightFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3StatsFightFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3StatsFightFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3StatsFightFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3StatsFightFinalErrorResponse : IErrorResponse<MmaV3StatsFightFinalError>
{
    public static MmaV3StatsFightFinalErrorResponse Instance { get; } = new();

    private MmaV3StatsFightFinalErrorResponse()
    {
    }

    public Task<MmaV3StatsFightFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3StatsFightFinalError.Create(response, ct);
}
