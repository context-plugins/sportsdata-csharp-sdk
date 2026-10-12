<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3PlayByPlay — operations

Accessor: `client.NbaV3PlayByPlay` · Source: `src/SportsDataIo/Api/NbaV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayDelta(NbaV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<PlayByPlay1>`
- **Error**: `ApiException<NbaV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3PbpPlayByPlayDeltaRequest` | `src/SportsDataIo/Requests/NbaV3PlayByPlay/NbaV3PbpPlayByPlayDeltaRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay1` | `src/SportsDataIo/Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayDeltaError` | `src/SportsDataIo/Errors/NbaV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayFinal(NbaV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay1`
- **Error**: `ApiException<NbaV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3PbpPlayByPlayFinalRequest` | `src/SportsDataIo/Requests/NbaV3PlayByPlay/NbaV3PbpPlayByPlayFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay1` | `src/SportsDataIo/Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayFinalError` | `src/SportsDataIo/Errors/NbaV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3PbpPlayByPlayLiveFinal(NbaV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay1`
- **Error**: `ApiException<NbaV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3PbpPlayByPlayLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3PlayByPlay/NbaV3PbpPlayByPlayLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay1` | `src/SportsDataIo/Models/PlayByPlay1.cs` |
| `NbaV3PbpPlayByPlayLiveFinalError` | `src/SportsDataIo/Errors/NbaV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

