<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3PlayByPlay — operations

Accessor: `client.MlbV3PlayByPlay` · Source: `src/SportsDataIo/Api/MlbV3PlayByPlay.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayDelta(MlbV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<PlayByPlayMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayByPlayMlbApi>, MlbV3PbpPlayByPlayDeltaError>> MlbV3PbpPlayByPlayDeltaAsResult(MlbV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3PbpPlayByPlayDeltaRequest` | `src/SportsDataIo/Requests/MlbV3PlayByPlay/MlbV3PbpPlayByPlayDeltaRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlayMlbApi` | `src/SportsDataIo/Models/PlayByPlayMlbApi.cs` |
| `MlbV3PbpPlayByPlayDeltaError` | `src/SportsDataIo/Errors/MlbV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayFinal(MlbV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlayMlbApi`
- **Result**: `Task<ApiResult<PlayByPlayMlbApi, MlbV3PbpPlayByPlayFinalError>> MlbV3PbpPlayByPlayFinalAsResult(MlbV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3PbpPlayByPlayFinalRequest` | `src/SportsDataIo/Requests/MlbV3PlayByPlay/MlbV3PbpPlayByPlayFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlayMlbApi` | `src/SportsDataIo/Models/PlayByPlayMlbApi.cs` |
| `MlbV3PbpPlayByPlayFinalError` | `src/SportsDataIo/Errors/MlbV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3PbpPlayByPlayLiveFinal(MlbV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlayMlbApi`
- **Result**: `Task<ApiResult<PlayByPlayMlbApi, MlbV3PbpPlayByPlayLiveFinalError>> MlbV3PbpPlayByPlayLiveFinalAsResult(MlbV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3PbpPlayByPlayLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3PlayByPlay/MlbV3PbpPlayByPlayLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlayMlbApi` | `src/SportsDataIo/Models/PlayByPlayMlbApi.cs` |
| `MlbV3PbpPlayByPlayLiveFinalError` | `src/SportsDataIo/Errors/MlbV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

