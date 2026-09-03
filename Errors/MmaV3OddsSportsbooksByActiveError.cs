using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3OddsSportsbooksByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3OddsSportsbooksByActiveError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3OddsSportsbooksByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3OddsSportsbooksByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3OddsSportsbooksByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3OddsSportsbooksByActiveErrorResponse : IErrorResponse<MmaV3OddsSportsbooksByActiveError>
{
    public static MmaV3OddsSportsbooksByActiveErrorResponse Instance { get; } = new();

    private MmaV3OddsSportsbooksByActiveErrorResponse()
    {
    }

    public Task<MmaV3OddsSportsbooksByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3OddsSportsbooksByActiveError.Create(response, ct);
}
