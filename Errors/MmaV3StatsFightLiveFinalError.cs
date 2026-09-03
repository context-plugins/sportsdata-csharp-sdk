using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3StatsFightLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3StatsFightLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3StatsFightLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3StatsFightLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3StatsFightLiveFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3StatsFightLiveFinalErrorResponse : IErrorResponse<MmaV3StatsFightLiveFinalError>
{
    public static MmaV3StatsFightLiveFinalErrorResponse Instance { get; } = new();

    private MmaV3StatsFightLiveFinalErrorResponse()
    {
    }

    public Task<MmaV3StatsFightLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3StatsFightLiveFinalError.Create(response, ct);
}
