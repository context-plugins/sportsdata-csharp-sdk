<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Stats — operations

Accessor: `client.CfbV3Stats` · Source: `src/SportsDataIo/Api/CfbV3Stats.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoreFinal(CfbV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoreFinalError>> CfbV3StatsBoxScoreFinalAsResult(CfbV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoreLiveFinal(CfbV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoreLiveFinalError>> CfbV3StatsBoxScoreLiveFinalAsResult(CfbV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoresByDateFinal(CfbV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoresByDateFinalError>> CfbV3StatsBoxScoresByDateFinalAsResult(CfbV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoresByDateLiveFinal(CfbV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoresByDateLiveFinalError>> CfbV3StatsBoxScoresByDateLiveFinalAsResult(CfbV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoresByWeekFinal(CfbV3StatsBoxScoresByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoresByWeekFinalError>> CfbV3StatsBoxScoresByWeekFinalAsResult(CfbV3StatsBoxScoresByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoresByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoresByWeekFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoresByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoresByWeekFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoresByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoresByWeekLiveFinal(CfbV3StatsBoxScoresByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoresByWeekLiveFinalError>> CfbV3StatsBoxScoresByWeekLiveFinalAsResult(CfbV3StatsBoxScoresByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoresByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoresByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoresByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoresByWeekLiveFinalError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoresByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresDeltaByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsBoxScoresDeltaByWeek(CfbV3StatsBoxScoresDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScoreCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreCfbApi>, CfbV3StatsBoxScoresDeltaByWeekError>> CfbV3StatsBoxScoresDeltaByWeekAsResult(CfbV3StatsBoxScoresDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsBoxScoresDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsBoxScoresDeltaByWeekRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsBoxScoresDeltaByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreCfbApi` | `src/SportsDataIo/Models/BoxScoreCfbApi.cs` |
| `CfbV3StatsBoxScoresDeltaByWeekError` | `src/SportsDataIo/Errors/CfbV3StatsBoxScoresDeltaByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsPlayerGameLogsBySeason(CfbV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameCfbApi>, CfbV3StatsPlayerGameLogsBySeasonError>> CfbV3StatsPlayerGameLogsBySeasonAsResult(CfbV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameCfbApi` | `src/SportsDataIo/Models/PlayerGameCfbApi.cs` |
| `CfbV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/CfbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameStatsByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsPlayerGameStatsByWeekFinal(CfbV3StatsPlayerGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameCfbApi>, CfbV3StatsPlayerGameStatsByWeekFinalError>> CfbV3StatsPlayerGameStatsByWeekFinalAsResult(CfbV3StatsPlayerGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsPlayerGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsPlayerGameStatsByWeekFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsPlayerGameStatsByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameCfbApi` | `src/SportsDataIo/Models/PlayerGameCfbApi.cs` |
| `CfbV3StatsPlayerGameStatsByWeekFinalError` | `src/SportsDataIo/Errors/CfbV3StatsPlayerGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameStatsByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsPlayerGameStatsByWeekLiveFinal(CfbV3StatsPlayerGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameCfbApi>, CfbV3StatsPlayerGameStatsByWeekLiveFinalError>> CfbV3StatsPlayerGameStatsByWeekLiveFinalAsResult(CfbV3StatsPlayerGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsPlayerGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsPlayerGameStatsByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsPlayerGameStatsByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameCfbApi` | `src/SportsDataIo/Models/PlayerGameCfbApi.cs` |
| `CfbV3StatsPlayerGameStatsByWeekLiveFinalError` | `src/SportsDataIo/Errors/CfbV3StatsPlayerGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsPlayerSeasonStats(CfbV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonCfbApi>, CfbV3StatsPlayerSeasonStatsError>> CfbV3StatsPlayerSeasonStatsAsResult(CfbV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonCfbApi` | `src/SportsDataIo/Models/PlayerSeasonCfbApi.cs` |
| `CfbV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/CfbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsPlayerSeasonStatsByTeam(CfbV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonCfbApi>, CfbV3StatsPlayerSeasonStatsByTeamError>> CfbV3StatsPlayerSeasonStatsByTeamAsResult(CfbV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonCfbApi` | `src/SportsDataIo/Models/PlayerSeasonCfbApi.cs` |
| `CfbV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/CfbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3StatsTeamGameStatsByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3StatsTeamGameStatsByWeekFinal(CfbV3StatsTeamGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<TeamGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameCfbApi>, CfbV3StatsTeamGameStatsByWeekFinalError>> CfbV3StatsTeamGameStatsByWeekFinalAsResult(CfbV3StatsTeamGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3StatsTeamGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3StatsTeamGameStatsByWeekFinalRequest` | `src/SportsDataIo/Requests/CfbV3Stats/CfbV3StatsTeamGameStatsByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameCfbApi` | `src/SportsDataIo/Models/TeamGameCfbApi.cs` |
| `CfbV3StatsTeamGameStatsByWeekFinalError` | `src/SportsDataIo/Errors/CfbV3StatsTeamGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

