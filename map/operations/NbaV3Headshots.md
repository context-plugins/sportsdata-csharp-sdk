<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Headshots — operations

Accessor: `client.NbaV3Headshots` · Source: `Api/NbaV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3HeadshotsHeadshots(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Error**: `SdkException<NbaV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Headshot` | `Models/Headshot.cs` |
| `NbaV3HeadshotsHeadshotsError` | `Errors/NbaV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

