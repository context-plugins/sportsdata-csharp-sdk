<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3PlayByPlay — operations

Accessor: `client.NhlV3PlayByPlay` · Source: `Api/NhlV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayDelta(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay3>`
- **Error**: `SdkException<NhlV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay3` | `Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayDeltaError` | `Errors/NhlV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay3`
- **Error**: `SdkException<NhlV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay3` | `Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayFinalError` | `Errors/NhlV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay3`
- **Error**: `SdkException<NhlV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay3` | `Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayLiveFinalError` | `Errors/NhlV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

