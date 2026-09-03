<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3PlayByPlay — operations

Accessor: `client.NbaV3PlayByPlay` · Source: `Api/NbaV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayDelta(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay1>`
- **Error**: `SdkException<NbaV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay1` | `Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayDeltaError` | `Errors/NbaV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay1`
- **Error**: `SdkException<NbaV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay1` | `Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayFinalError` | `Errors/NbaV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay1`
- **Error**: `SdkException<NbaV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay1` | `Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayLiveFinalError` | `Errors/NbaV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

