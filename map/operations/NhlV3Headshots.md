<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Headshots — operations

Accessor: `client.NhlV3Headshots` · Source: `Api/NhlV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3HeadshotsHeadshots(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Error**: `SdkException<NhlV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Headshot` | `Models/Headshot.cs` |
| `NhlV3HeadshotsHeadshotsError` | `Errors/NhlV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

