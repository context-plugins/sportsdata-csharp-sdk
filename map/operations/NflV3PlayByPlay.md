<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3PlayByPlay — operations

Accessor: `client.NflV3PlayByPlay` · Source: `src/SportsDataIo/Api/NflV3PlayByPlay.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3PbpPlayByPlayByTeamFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayByTeamFinal(NflV3PbpPlayByPlayByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Hometeam`
- **Returns**: `PlayByPlay`
- **Result**: `Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayByTeamFinalError>> NflV3PbpPlayByPlayByTeamFinalAsResult(NflV3PbpPlayByPlayByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlayByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlayByTeamFinalRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlayByTeamFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayByTeamFinalError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlayByTeamFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayByTeamLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayByTeamLiveFinal(NflV3PbpPlayByPlayByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Hometeam`
- **Returns**: `PlayByPlay`
- **Result**: `Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayByTeamLiveFinalError>> NflV3PbpPlayByPlayByTeamLiveFinalAsResult(NflV3PbpPlayByPlayByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlayByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlayByTeamLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlayByTeamLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayByTeamLiveFinalError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlayByTeamLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayDelta(NflV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Minutes`
- **Returns**: `IReadOnlyList<PlayByPlay>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayByPlay>, NflV3PbpPlayByPlayDeltaError>> NflV3PbpPlayByPlayDeltaAsResult(NflV3PbpPlayByPlayDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlayDeltaRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlayDeltaRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayDeltaError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayFinal(NflV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay`
- **Result**: `Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayFinalError>> NflV3PbpPlayByPlayFinalAsResult(NflV3PbpPlayByPlayFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlayFinalRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlayFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayFinalError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayLiveFinal(NflV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `PlayByPlay`
- **Result**: `Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayLiveFinalError>> NflV3PbpPlayByPlayLiveFinalAsResult(NflV3PbpPlayByPlayLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlayLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlayLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayLiveFinalError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3PbpPlayByPlaySimulation

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlaySimulation(NflV3PbpPlayByPlaySimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Numberofplays`
- **Returns**: `IReadOnlyList<PlayByPlay>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayByPlay>, NflV3PbpPlayByPlaySimulationError>> NflV3PbpPlayByPlaySimulationAsResult(NflV3PbpPlayByPlaySimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3PbpPlayByPlaySimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3PbpPlayByPlaySimulationRequest` | `src/SportsDataIo/Requests/NflV3PlayByPlay/NflV3PbpPlayByPlaySimulationRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayByPlay` | `src/SportsDataIo/Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlaySimulationError` | `src/SportsDataIo/Errors/NflV3PbpPlayByPlaySimulationError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

