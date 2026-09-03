<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Headshots — operations

Accessor: `client.NflV3Headshots` · Source: `Api/NflV3Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3HeadshotsHeadshots(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Error**: `SdkException<NflV3HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Headshot` | `Models/Headshot.cs` |
| `NflV3HeadshotsHeadshotsError` | `Errors/NflV3HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

