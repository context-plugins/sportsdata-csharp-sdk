<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3PlayByPlay — operations

Accessor: `client.NhlV3PlayByPlay` · Source: `src/SportsDataIo/Api/NhlV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayDelta(NhlV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<PlayByPlay3>`
- **Error**: `ApiException<NhlV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3PbpPlayByPlayDeltaRequest` | `src/SportsDataIo/Requests/NhlV3PlayByPlay/NhlV3PbpPlayByPlayDeltaRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay3` | `src/SportsDataIo/Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayDeltaError` | `src/SportsDataIo/Errors/NhlV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayFinal(NhlV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay3`
- **Error**: `ApiException<NhlV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3PbpPlayByPlayFinalRequest` | `src/SportsDataIo/Requests/NhlV3PlayByPlay/NhlV3PbpPlayByPlayFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay3` | `src/SportsDataIo/Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayFinalError` | `src/SportsDataIo/Errors/NhlV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3PbpPlayByPlayLiveFinal(NhlV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay3`
- **Error**: `ApiException<NhlV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3PbpPlayByPlayLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3PlayByPlay/NhlV3PbpPlayByPlayLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay3` | `src/SportsDataIo/Models/PlayByPlay3.cs` |
| `NhlV3PbpPlayByPlayLiveFinalError` | `src/SportsDataIo/Errors/NhlV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

