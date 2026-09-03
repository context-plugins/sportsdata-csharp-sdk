using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3StatsFightBasicFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3StatsFightBasicFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3StatsFightBasicFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3StatsFightBasicFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3StatsFightBasicFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3StatsFightBasicFinalErrorResponse : IErrorResponse<MmaV3StatsFightBasicFinalError>
{
    public static MmaV3StatsFightBasicFinalErrorResponse Instance { get; } = new();

    private MmaV3StatsFightBasicFinalErrorResponse()
    {
    }

    public Task<MmaV3StatsFightBasicFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3StatsFightBasicFinalError.Create(response, ct);
}
