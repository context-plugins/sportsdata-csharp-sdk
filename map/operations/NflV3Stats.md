<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Stats — operations

Accessor: `client.NflV3Stats` · Source: `src/SportsDataIo/Api/NflV3Stats.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3StatsBoxScoreByTeamFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoreByTeamFinal(NflV3StatsBoxScoreByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Hometeam`
- **Returns**: `BoxScoreV3`
- **Result**: `Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreByTeamFinalError>> NflV3StatsBoxScoreByTeamFinalAsResult(NflV3StatsBoxScoreByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoreByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoreByTeamFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoreByTeamFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreByTeamFinalError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoreByTeamFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoreByTeamLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoreByTeamLiveFinal(NflV3StatsBoxScoreByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Hometeam`
- **Returns**: `BoxScoreV3`
- **Result**: `Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreByTeamLiveFinalError>> NflV3StatsBoxScoreByTeamLiveFinalAsResult(NflV3StatsBoxScoreByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoreByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoreByTeamLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoreByTeamLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreByTeamLiveFinalError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoreByTeamLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoreFinal(NflV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Returns**: `BoxScoreV3`
- **Result**: `Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreFinalError>> NflV3StatsBoxScoreFinalAsResult(NflV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoreLiveFinal(NflV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Returns**: `BoxScoreV3`
- **Result**: `Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreLiveFinalError>> NflV3StatsBoxScoreLiveFinalAsResult(NflV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoresByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoresByWeekFinal(NflV3StatsBoxScoresByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresByWeekFinalError>> NflV3StatsBoxScoresByWeekFinalAsResult(NflV3StatsBoxScoresByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoresByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoresByWeekFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoresByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresByWeekFinalError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoresByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoresDeltaByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoresDeltaByWeek(NflV3StatsBoxScoresDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresDeltaByWeekError>> NflV3StatsBoxScoresDeltaByWeekAsResult(NflV3StatsBoxScoresDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoresDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoresDeltaByWeekRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoresDeltaByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Playerstoinclude` | `src/SportsDataIo/Models/Enums/Playerstoinclude.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresDeltaByWeekError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoresDeltaByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsBoxScoresSimulation

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsBoxScoresSimulation(NflV3StatsBoxScoresSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Numberofplays`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresSimulationError>> NflV3StatsBoxScoresSimulationAsResult(NflV3StatsBoxScoresSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsBoxScoresSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsBoxScoresSimulationRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsBoxScoresSimulationRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreV3` | `src/SportsDataIo/Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresSimulationError` | `src/SportsDataIo/Errors/NflV3StatsBoxScoresSimulationError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseGameStatsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyDefenseGameStatsAll(NflV3StatsFantasyDefenseGameStatsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<FantasyDefenseGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyDefenseGame>, NflV3StatsFantasyDefenseGameStatsAllError>> NflV3StatsFantasyDefenseGameStatsAllAsResult(NflV3StatsFantasyDefenseGameStatsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyDefenseGameStatsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyDefenseGameStatsAllRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyDefenseGameStatsAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseGame` | `src/SportsDataIo/Models/FantasyDefenseGame.cs` |
| `NflV3StatsFantasyDefenseGameStatsAllError` | `src/SportsDataIo/Errors/NflV3StatsFantasyDefenseGameStatsAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseGameStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyDefenseGameStatsByTeam(NflV3StatsFantasyDefenseGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `FantasyDefenseGame`
- **Result**: `Task<ApiResult<FantasyDefenseGame, NflV3StatsFantasyDefenseGameStatsByTeamError>> NflV3StatsFantasyDefenseGameStatsByTeamAsResult(NflV3StatsFantasyDefenseGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyDefenseGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyDefenseGameStatsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyDefenseGameStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseGame` | `src/SportsDataIo/Models/FantasyDefenseGame.cs` |
| `NflV3StatsFantasyDefenseGameStatsByTeamError` | `src/SportsDataIo/Errors/NflV3StatsFantasyDefenseGameStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseSeasonStatsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyDefenseSeasonStatsAll(NflV3StatsFantasyDefenseSeasonStatsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<FantasyDefenseSeason>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyDefenseSeason>, NflV3StatsFantasyDefenseSeasonStatsAllError>> NflV3StatsFantasyDefenseSeasonStatsAllAsResult(NflV3StatsFantasyDefenseSeasonStatsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyDefenseSeasonStatsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyDefenseSeasonStatsAllRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyDefenseSeasonStatsAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseSeason` | `src/SportsDataIo/Models/FantasyDefenseSeason.cs` |
| `NflV3StatsFantasyDefenseSeasonStatsAllError` | `src/SportsDataIo/Errors/NflV3StatsFantasyDefenseSeasonStatsAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyDefenseSeasonStatsByTeam(NflV3StatsFantasyDefenseSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `FantasyDefenseSeason`
- **Result**: `Task<ApiResult<FantasyDefenseSeason, NflV3StatsFantasyDefenseSeasonStatsByTeamError>> NflV3StatsFantasyDefenseSeasonStatsByTeamAsResult(NflV3StatsFantasyDefenseSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyDefenseSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyDefenseSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyDefenseSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseSeason` | `src/SportsDataIo/Models/FantasyDefenseSeason.cs` |
| `NflV3StatsFantasyDefenseSeasonStatsByTeamError` | `src/SportsDataIo/Errors/NflV3StatsFantasyDefenseSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeek(NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerOwnership>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerOwnership>, NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError>> NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekAsResult(NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerOwnership` | `src/SportsDataIo/Models/PlayerOwnership.cs` |
| `NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError` | `src/SportsDataIo/Errors/NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsFantasyPointsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsFantasyPointsByWeek(NflV3StatsFantasyPointsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<FantasyGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyGame>, NflV3StatsFantasyPointsByWeekError>> NflV3StatsFantasyPointsByWeekAsResult(NflV3StatsFantasyPointsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsFantasyPointsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsFantasyPointsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsFantasyPointsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyGame` | `src/SportsDataIo/Models/FantasyGame.cs` |
| `NflV3StatsFantasyPointsByWeekError` | `src/SportsDataIo/Errors/NflV3StatsFantasyPointsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsGamesBySeasonFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsGamesBySeasonFinal(NflV3StatsGamesBySeasonFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3StatsGamesBySeasonFinalError>> NflV3StatsGamesBySeasonFinalAsResult(NflV3StatsGamesBySeasonFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsGamesBySeasonFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsGamesBySeasonFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsGamesBySeasonFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3StatsGamesBySeasonFinalError` | `src/SportsDataIo/Errors/NflV3StatsGamesBySeasonFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsInjuriesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsInjuriesAll(NflV3StatsInjuriesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<Injury>`
- **Result**: `Task<ApiResult<IReadOnlyList<Injury>, NflV3StatsInjuriesAllError>> NflV3StatsInjuriesAllAsResult(NflV3StatsInjuriesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsInjuriesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsInjuriesAllRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsInjuriesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Injury` | `src/SportsDataIo/Models/Injury.cs` |
| `NflV3StatsInjuriesAllError` | `src/SportsDataIo/Errors/NflV3StatsInjuriesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsInjuriesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsInjuriesByTeam(NflV3StatsInjuriesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `IReadOnlyList<Injury>`
- **Result**: `Task<ApiResult<IReadOnlyList<Injury>, NflV3StatsInjuriesByTeamError>> NflV3StatsInjuriesByTeamAsResult(NflV3StatsInjuriesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsInjuriesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsInjuriesByTeamRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsInjuriesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Injury` | `src/SportsDataIo/Models/Injury.cs` |
| `NflV3StatsInjuriesByTeamError` | `src/SportsDataIo/Errors/NflV3StatsInjuriesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameLogsBySeason(NflV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameLogsBySeasonError>> NflV3StatsPlayerGameLogsBySeasonAsResult(NflV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameRedZoneStats(NflV3StatsPlayerGameRedZoneStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsError>> NflV3StatsPlayerGameRedZoneStatsAsResult(NflV3StatsPlayerGameRedZoneStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameRedZoneStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameRedZoneStatsRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameRedZoneStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `src/SportsDataIo/Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameRedZoneStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStatsInsideFive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameRedZoneStatsInsideFive(NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsInsideFiveError>> NflV3StatsPlayerGameRedZoneStatsInsideFiveAsResult(NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameRedZoneStatsInsideFiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `src/SportsDataIo/Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsInsideFiveError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameRedZoneStatsInsideFiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStatsInsideTen

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameRedZoneStatsInsideTen(NflV3StatsPlayerGameRedZoneStatsInsideTenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsInsideTenError>> NflV3StatsPlayerGameRedZoneStatsInsideTenAsResult(NflV3StatsPlayerGameRedZoneStatsInsideTenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameRedZoneStatsInsideTenError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameRedZoneStatsInsideTenRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameRedZoneStatsInsideTenRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `src/SportsDataIo/Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsInsideTenError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameRedZoneStatsInsideTenError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByTeamFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsByTeamFinal(NflV3StatsPlayerGameStatsByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByTeamFinalError>> NflV3StatsPlayerGameStatsByTeamFinalAsResult(NflV3StatsPlayerGameStatsByTeamFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsByTeamFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsByTeamFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsByTeamFinalError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsByTeamFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByTeamLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsByTeamLiveFinal(NflV3StatsPlayerGameStatsByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByTeamLiveFinalError>> NflV3StatsPlayerGameStatsByTeamLiveFinalAsResult(NflV3StatsPlayerGameStatsByTeamLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsByTeamLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsByTeamLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsByTeamLiveFinalError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsByTeamLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsByWeekFinal(NflV3StatsPlayerGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByWeekFinalError>> NflV3StatsPlayerGameStatsByWeekFinalAsResult(NflV3StatsPlayerGameStatsByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsByWeekFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsByWeekFinalError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsByWeekLiveFinal(NflV3StatsPlayerGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByWeekLiveFinalError>> NflV3StatsPlayerGameStatsByWeekLiveFinalAsResult(NflV3StatsPlayerGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsByWeekLiveFinalError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsDelta

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsDelta(NflV3StatsPlayerGameStatsDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Minutes`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsDeltaError>> NflV3StatsPlayerGameStatsDeltaAsResult(NflV3StatsPlayerGameStatsDeltaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsDeltaRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsDeltaRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsDeltaError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsDeltaError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsDeltaByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerGameStatsDeltaByWeek(NflV3StatsPlayerGameStatsDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Minutes`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsDeltaByWeekError>> NflV3StatsPlayerGameStatsDeltaByWeekAsResult(NflV3StatsPlayerGameStatsDeltaByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerGameStatsDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerGameStatsDeltaByWeekRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerGameStatsDeltaByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame` | `src/SportsDataIo/Models/PlayerGame.cs` |
| `NflV3StatsPlayerGameStatsDeltaByWeekError` | `src/SportsDataIo/Errors/NflV3StatsPlayerGameStatsDeltaByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonRedZoneStats(NflV3StatsPlayerSeasonRedZoneStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsError>> NflV3StatsPlayerSeasonRedZoneStatsAsResult(NflV3StatsPlayerSeasonRedZoneStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonRedZoneStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonRedZoneStatsRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonRedZoneStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `src/SportsDataIo/Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonRedZoneStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStatsInsideFive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonRedZoneStatsInsideFive(NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError>> NflV3StatsPlayerSeasonRedZoneStatsInsideFiveAsResult(NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `src/SportsDataIo/Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStatsInsideTen

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonRedZoneStatsInsideTen(NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsInsideTenError>> NflV3StatsPlayerSeasonRedZoneStatsInsideTenAsResult(NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonRedZoneStatsInsideTenError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `src/SportsDataIo/Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideTenError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonRedZoneStatsInsideTenError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonStats(NflV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeason>, NflV3StatsPlayerSeasonStatsError>> NflV3StatsPlayerSeasonStatsAsResult(NflV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason` | `src/SportsDataIo/Models/PlayerSeason.cs` |
| `NflV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonStatsByTeam(NflV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeason>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeason>, NflV3StatsPlayerSeasonStatsByTeamError>> NflV3StatsPlayerSeasonStatsByTeamAsResult(NflV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason` | `src/SportsDataIo/Models/PlayerSeason.cs` |
| `NflV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonThirdDownStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsPlayerSeasonThirdDownStats(NflV3StatsPlayerSeasonThirdDownStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonThirdDown>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonThirdDown>, NflV3StatsPlayerSeasonThirdDownStatsError>> NflV3StatsPlayerSeasonThirdDownStatsAsResult(NflV3StatsPlayerSeasonThirdDownStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsPlayerSeasonThirdDownStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsPlayerSeasonThirdDownStatsRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsPlayerSeasonThirdDownStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonThirdDown` | `src/SportsDataIo/Models/PlayerSeasonThirdDown.cs` |
| `NflV3StatsPlayerSeasonThirdDownStatsError` | `src/SportsDataIo/Errors/NflV3StatsPlayerSeasonThirdDownStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsProBowlers

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsProBowlers(NflV3StatsProBowlersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerInfo>, NflV3StatsProBowlersError>> NflV3StatsProBowlersAsResult(NflV3StatsProBowlersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsProBowlersError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsProBowlersRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsProBowlersRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerInfo` | `src/SportsDataIo/Models/PlayerInfo.cs` |
| `NflV3StatsProBowlersError` | `src/SportsDataIo/Errors/NflV3StatsProBowlersError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3StatsTeamGameStatsByGameFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3StatsTeamGameStatsByGameFinal(NflV3StatsTeamGameStatsByGameFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGame>, NflV3StatsTeamGameStatsByGameFinalError>> NflV3StatsTeamGameStatsByGameFinalAsResult(NflV3StatsTeamGameStatsByGameFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3StatsTeamGameStatsByGameFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3StatsTeamGameStatsByGameFinalRequest` | `src/SportsDataIo/Requests/NflV3Stats/NflV3StatsTeamGameStatsByGameFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame` | `src/SportsDataIo/Models/TeamGame.cs` |
| `NflV3StatsTeamGameStatsByGameFinalError` | `src/SportsDataIo/Errors/NflV3StatsTeamGameStatsByGameFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

