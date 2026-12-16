<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Stats — operations

Accessor: `client.NhlV3Stats` · Source: `src/SportsDataIo/Api/NhlV3Stats.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsBoxScoreFinal(NhlV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScoreNhlApi`
- **Result**: `Task<ApiResult<BoxScoreNhlApi, NhlV3StatsBoxScoreFinalError>> NhlV3StatsBoxScoreFinalAsResult(NhlV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreNhlApi` | `src/SportsDataIo/Models/BoxScoreNhlApi.cs` |
| `NhlV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/NhlV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsBoxScoreLiveFinal(NhlV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScoreNhlApi`
- **Result**: `Task<ApiResult<BoxScoreNhlApi, NhlV3StatsBoxScoreLiveFinalError>> NhlV3StatsBoxScoreLiveFinalAsResult(NhlV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreNhlApi` | `src/SportsDataIo/Models/BoxScoreNhlApi.cs` |
| `NhlV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/NhlV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsBoxScoresByDateFinal(NhlV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresByDateFinalError>> NhlV3StatsBoxScoresByDateFinalAsResult(NhlV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreNhlApi` | `src/SportsDataIo/Models/BoxScoreNhlApi.cs` |
| `NhlV3StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/NhlV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsBoxScoresByDateLiveFinal(NhlV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresByDateLiveFinalError>> NhlV3StatsBoxScoresByDateLiveFinalAsResult(NhlV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreNhlApi` | `src/SportsDataIo/Models/BoxScoreNhlApi.cs` |
| `NhlV3StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/NhlV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsBoxScoresDeltaByDate(NhlV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScoreNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresDeltaByDateError>> NhlV3StatsBoxScoresDeltaByDateAsResult(NhlV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsBoxScoresDeltaByDateRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsBoxScoresDeltaByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreNhlApi` | `src/SportsDataIo/Models/BoxScoreNhlApi.cs` |
| `NhlV3StatsBoxScoresDeltaByDateError` | `src/SportsDataIo/Errors/NhlV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsFantasyPointsByDate(NhlV3StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<FantasyGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyGameNhlApi>, NhlV3StatsFantasyPointsByDateError>> NhlV3StatsFantasyPointsByDateAsResult(NhlV3StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsFantasyPointsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsFantasyPointsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyGameNhlApi` | `src/SportsDataIo/Models/FantasyGameNhlApi.cs` |
| `NhlV3StatsFantasyPointsByDateError` | `src/SportsDataIo/Errors/NhlV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsLineCombinationsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsLineCombinationsBySeason(NhlV3StatsLineCombinationsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamLine>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamLine>, NhlV3StatsLineCombinationsBySeasonError>> NhlV3StatsLineCombinationsBySeasonAsResult(NhlV3StatsLineCombinationsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsLineCombinationsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsLineCombinationsBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsLineCombinationsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamLine` | `src/SportsDataIo/Models/TeamLine.cs` |
| `NhlV3StatsLineCombinationsBySeasonError` | `src/SportsDataIo/Errors/NhlV3StatsLineCombinationsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsPlayerGameLogsBySeason(NhlV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameLogsBySeasonError>> NhlV3StatsPlayerGameLogsBySeasonAsResult(NhlV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNhlApi` | `src/SportsDataIo/Models/PlayerGameNhlApi.cs` |
| `NhlV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/NhlV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsPlayerGameStatsByDateFinal(NhlV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameStatsByDateFinalError>> NhlV3StatsPlayerGameStatsByDateFinalAsResult(NhlV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsPlayerGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsPlayerGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNhlApi` | `src/SportsDataIo/Models/PlayerGameNhlApi.cs` |
| `NhlV3StatsPlayerGameStatsByDateFinalError` | `src/SportsDataIo/Errors/NhlV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsPlayerGameStatsByDateLiveFinal(NhlV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameStatsByDateLiveFinalError>> NhlV3StatsPlayerGameStatsByDateLiveFinalAsResult(NhlV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsPlayerGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsPlayerGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNhlApi` | `src/SportsDataIo/Models/PlayerGameNhlApi.cs` |
| `NhlV3StatsPlayerGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/NhlV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsPlayerSeasonStats(NhlV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonNhlApi>, NhlV3StatsPlayerSeasonStatsError>> NhlV3StatsPlayerSeasonStatsAsResult(NhlV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonNhlApi` | `src/SportsDataIo/Models/PlayerSeasonNhlApi.cs` |
| `NhlV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/NhlV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsPlayerSeasonStatsByTeam(NhlV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonNhlApi>, NhlV3StatsPlayerSeasonStatsByTeamError>> NhlV3StatsPlayerSeasonStatsByTeamAsResult(NhlV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonNhlApi` | `src/SportsDataIo/Models/PlayerSeasonNhlApi.cs` |
| `NhlV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/NhlV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsTeamGameStatsByDateFinal(NhlV3StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3StatsTeamGameStatsByDateFinalError>> NhlV3StatsTeamGameStatsByDateFinalAsResult(NhlV3StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNhlApi` | `src/SportsDataIo/Models/TeamGameNhlApi.cs` |
| `NhlV3StatsTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/NhlV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3StatsTeamStatsAllowedByPosition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3StatsTeamStatsAllowedByPosition(NhlV3StatsTeamStatsAllowedByPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonNhlApi>, NhlV3StatsTeamStatsAllowedByPositionError>> NhlV3StatsTeamStatsAllowedByPositionAsResult(NhlV3StatsTeamStatsAllowedByPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3StatsTeamStatsAllowedByPositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3StatsTeamStatsAllowedByPositionRequest` | `src/SportsDataIo/Requests/NhlV3Stats/NhlV3StatsTeamStatsAllowedByPositionRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonNhlApi` | `src/SportsDataIo/Models/TeamSeasonNhlApi.cs` |
| `NhlV3StatsTeamStatsAllowedByPositionError` | `src/SportsDataIo/Errors/NhlV3StatsTeamStatsAllowedByPositionError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

