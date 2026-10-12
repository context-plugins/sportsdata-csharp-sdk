<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Headshots — operations

Accessor: `client.MlbV3Headshots` · Source: `src/SportsDataIo/Api/MlbV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3HeadshotsHeadshots(MlbV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Error**: `ApiException<MlbV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/MlbV3Headshots/MlbV3HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Headshot` | `src/SportsDataIo/Models/Headshot.cs` |
| `MlbV3HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/MlbV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

