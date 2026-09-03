<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3PlayByPlay — operations

Accessor: `client.NflV3PlayByPlay` · Source: `Api/NflV3PlayByPlay.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3PbpPlayByPlayByTeamFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayByTeamFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay`
- **Error**: `SdkException<NflV3PbpPlayByPlayByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayByTeamFinalError` | `Errors/NflV3PbpPlayByPlayByTeamFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayByTeamLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayByTeamLiveFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay`
- **Error**: `SdkException<NflV3PbpPlayByPlayByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayByTeamLiveFinalError` | `Errors/NflV3PbpPlayByPlayByTeamLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayDelta(Format format, string season, string week, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay>`
- **Error**: `SdkException<NflV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayDeltaError` | `Errors/NflV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay`
- **Error**: `SdkException<NflV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayFinalError` | `Errors/NflV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlayLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay`
- **Error**: `SdkException<NflV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlayLiveFinalError` | `Errors/NflV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlaySimulation

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3PbpPlayByPlaySimulation(Format format, string numberofplays, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay>`
- **Error**: `SdkException<NflV3PbpPlayByPlaySimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay` | `Models/PlayByPlay.cs` |
| `NflV3PbpPlayByPlaySimulationError` | `Errors/NflV3PbpPlayByPlaySimulationError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

