<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3PlayByPlay — operations

Accessor: `client.NflV3PlayByPlay` · Source: `Api/NflV3PlayByPlay.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3PbpPlayByPlayByTeamFinal

- **Signature**: `NflV3PbpPlayByPlayByTeamFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<NflV3PbpPlayByPlayByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlayByTeamFinalError` | `Errors/NflV3PbpPlayByPlayByTeamFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayByTeamLiveFinal

- **Signature**: `NflV3PbpPlayByPlayByTeamLiveFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<NflV3PbpPlayByPlayByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlayByTeamLiveFinalError` | `Errors/NflV3PbpPlayByPlayByTeamLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayDelta

- **Signature**: `NflV3PbpPlayByPlayDelta(Format format, string season, string week, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay2>`
- **Error**: `SdkException<NflV3PbpPlayByPlayDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlayDeltaError` | `Errors/NflV3PbpPlayByPlayDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayFinal

- **Signature**: `NflV3PbpPlayByPlayFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<NflV3PbpPlayByPlayFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlayFinalError` | `Errors/NflV3PbpPlayByPlayFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlayLiveFinal

- **Signature**: `NflV3PbpPlayByPlayLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `PlayByPlay2`
- **Error**: `SdkException<NflV3PbpPlayByPlayLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlayLiveFinalError` | `Errors/NflV3PbpPlayByPlayLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3PbpPlayByPlaySimulation

- **Signature**: `NflV3PbpPlayByPlaySimulation(Format format, string numberofplays, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayByPlay2>`
- **Error**: `SdkException<NflV3PbpPlayByPlaySimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayByPlay2` | `Models/PlayByPlay2.cs` |
| `NflV3PbpPlayByPlaySimulationError` | `Errors/NflV3PbpPlayByPlaySimulationError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

