using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3ScoresSchedulesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3ScoresSchedulesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3ScoresSchedulesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3ScoresSchedulesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3ScoresSchedulesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3ScoresSchedulesErrorResponse : IErrorResponse<MmaV3ScoresSchedulesError>
{
    public static MmaV3ScoresSchedulesErrorResponse Instance { get; } = new();

    private MmaV3ScoresSchedulesErrorResponse()
    {
    }

    public Task<MmaV3ScoresSchedulesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3ScoresSchedulesError.Create(response, ct);
}
