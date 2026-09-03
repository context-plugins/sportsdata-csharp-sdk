using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresWeekCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresWeekCurrentError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresWeekCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresWeekCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresWeekCurrentError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresWeekCurrentErrorResponse : IErrorResponse<CfbV3ScoresWeekCurrentError>
{
    public static CfbV3ScoresWeekCurrentErrorResponse Instance { get; } = new();

    private CfbV3ScoresWeekCurrentErrorResponse()
    {
    }

    public Task<CfbV3ScoresWeekCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresWeekCurrentError.Create(response, ct);
}
