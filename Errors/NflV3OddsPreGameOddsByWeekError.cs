using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsPreGameOddsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsPreGameOddsByWeekError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsPreGameOddsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsPreGameOddsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsPreGameOddsByWeekError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsPreGameOddsByWeekErrorResponse : IErrorResponse<NflV3OddsPreGameOddsByWeekError>
{
    public static NflV3OddsPreGameOddsByWeekErrorResponse Instance { get; } = new();

    private NflV3OddsPreGameOddsByWeekErrorResponse()
    {
    }

    public Task<NflV3OddsPreGameOddsByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsPreGameOddsByWeekError.Create(response, ct);
}
