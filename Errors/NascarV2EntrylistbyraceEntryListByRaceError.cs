using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2EntrylistbyraceEntryListByRaceError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2EntrylistbyraceEntryListByRaceError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2EntrylistbyraceEntryListByRaceError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2EntrylistbyraceEntryListByRaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2EntrylistbyraceEntryListByRaceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2EntrylistbyraceEntryListByRaceErrorResponse : IErrorResponse<NascarV2EntrylistbyraceEntryListByRaceError>
{
    public static NascarV2EntrylistbyraceEntryListByRaceErrorResponse Instance { get; } = new();

    private NascarV2EntrylistbyraceEntryListByRaceErrorResponse()
    {
    }

    public Task<NascarV2EntrylistbyraceEntryListByRaceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2EntrylistbyraceEntryListByRaceError.Create(response, ct);
}
