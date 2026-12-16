<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Headshots — operations

Accessor: `client.NhlV3Headshots` · Source: `src/SportsDataIo/Api/NhlV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3HeadshotsHeadshots(NhlV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<HeadshotNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<HeadshotNhlApi>, NhlV3HeadshotsHeadshotsError>> NhlV3HeadshotsHeadshotsAsResult(NhlV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/NhlV3Headshots/NhlV3HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `HeadshotNhlApi` | `src/SportsDataIo/Models/HeadshotNhlApi.cs` |
| `NhlV3HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/NhlV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

