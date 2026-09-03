using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3OddsSportsbooksByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3OddsSportsbooksByActiveError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3OddsSportsbooksByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3OddsSportsbooksByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3OddsSportsbooksByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3OddsSportsbooksByActiveErrorResponse : IErrorResponse<CbbV3OddsSportsbooksByActiveError>
{
    public static CbbV3OddsSportsbooksByActiveErrorResponse Instance { get; } = new();

    private CbbV3OddsSportsbooksByActiveErrorResponse()
    {
    }

    public Task<CbbV3OddsSportsbooksByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3OddsSportsbooksByActiveError.Create(response, ct);
}
