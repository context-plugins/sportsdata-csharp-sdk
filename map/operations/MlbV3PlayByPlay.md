<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3PlayByPlay — operations

Accessor: `client.MlbV3PlayByPlay` · Source: `Api/MlbV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayDelta(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay2>`
- **Error**: `SdkException<MlbV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `MlbV3PbpPlayByPlayDeltaError` | `Errors/MlbV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<MlbV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `MlbV3PbpPlayByPlayFinalError` | `Errors/MlbV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<MlbV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `MlbV3PbpPlayByPlayLiveFinalError` | `Errors/MlbV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

