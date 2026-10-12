<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3Headshots — operations

Accessor: `client.GolfV3Headshots` · Source: `src/SportsDataIo/Api/GolfV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3HeadshotsHeadshots(GolfV3HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Headshot1>`
- **Error**: `ApiException<GolfV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/GolfV3Headshots/GolfV3HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Headshot1` | `src/SportsDataIo/Models/Headshot1.cs` |
| `GolfV3HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/GolfV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

