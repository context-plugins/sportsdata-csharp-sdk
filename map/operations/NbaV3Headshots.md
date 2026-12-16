<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Headshots — operations

Accessor: `client.NbaV3Headshots` · Source: `src/SportsDataIo/Api/NbaV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3HeadshotsHeadshots(NbaV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<HeadshotNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<HeadshotNbaApi>, NbaV3HeadshotsHeadshotsError>> NbaV3HeadshotsHeadshotsAsResult(NbaV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/NbaV3Headshots/NbaV3HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `HeadshotNbaApi` | `src/SportsDataIo/Models/HeadshotNbaApi.cs` |
| `NbaV3HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/NbaV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

