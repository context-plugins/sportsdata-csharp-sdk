<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Headshots — operations

Accessor: `client.NflV3Headshots` · Source: `src/SportsDataIo/Api/NflV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3HeadshotsHeadshots(NflV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Result**: `Task<ApiResult<IReadOnlyList<Headshot>, NflV3HeadshotsHeadshotsError>> NflV3HeadshotsHeadshotsAsResult(NflV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/NflV3Headshots/NflV3HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Headshot` | `src/SportsDataIo/Models/Headshot.cs` |
| `NflV3HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/NflV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

