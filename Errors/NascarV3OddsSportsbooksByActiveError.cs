using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsSportsbooksByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsSportsbooksByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsSportsbooksByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsSportsbooksByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsSportsbooksByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsSportsbooksByActiveErrorResponse : IErrorResponse<NascarV3OddsSportsbooksByActiveError>
{
    public static NascarV3OddsSportsbooksByActiveErrorResponse Instance { get; } = new();

    private NascarV3OddsSportsbooksByActiveErrorResponse()
    {
    }

    public Task<NascarV3OddsSportsbooksByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsSportsbooksByActiveError.Create(response, ct);
}
