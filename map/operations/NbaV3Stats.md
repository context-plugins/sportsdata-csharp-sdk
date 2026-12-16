<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Stats — operations

Accessor: `client.NbaV3Stats` · Source: `src/SportsDataIo/Api/NbaV3Stats.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3StatsAllStars

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsAllStars(NbaV3StatsAllStarsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerInfoNbaApi>, NbaV3StatsAllStarsError>> NbaV3StatsAllStarsAsResult(NbaV3StatsAllStarsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsAllStarsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsAllStarsRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsAllStarsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerInfoNbaApi` | `src/SportsDataIo/Models/PlayerInfoNbaApi.cs` |
| `NbaV3StatsAllStarsError` | `src/SportsDataIo/Errors/NbaV3StatsAllStarsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoreFinal(NbaV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore`
- **Result**: `Task<ApiResult<BoxScore, NbaV3StatsBoxScoreFinalError>> NbaV3StatsBoxScoreFinalAsResult(NbaV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore` | `src/SportsDataIo/Models/BoxScore.cs` |
| `NbaV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/NbaV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoreLiveFinal(NbaV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore`
- **Result**: `Task<ApiResult<BoxScore, NbaV3StatsBoxScoreLiveFinalError>> NbaV3StatsBoxScoreLiveFinalAsResult(NbaV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore` | `src/SportsDataIo/Models/BoxScore.cs` |
| `NbaV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/NbaV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresByDateFinal(NbaV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresByDateFinalError>> NbaV3StatsBoxScoresByDateFinalAsResult(NbaV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore` | `src/SportsDataIo/Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/NbaV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresByDateLiveFinal(NbaV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresByDateLiveFinalError>> NbaV3StatsBoxScoresByDateLiveFinalAsResult(NbaV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore` | `src/SportsDataIo/Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/NbaV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresDeltaByDate(NbaV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresDeltaByDateError>> NbaV3StatsBoxScoresDeltaByDateAsResult(NbaV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsBoxScoresDeltaByDateRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsBoxScoresDeltaByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore` | `src/SportsDataIo/Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresDeltaByDateError` | `src/SportsDataIo/Errors/NbaV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsFantasyPointsByDate(NbaV3StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<FantasyGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyGameNbaApi>, NbaV3StatsFantasyPointsByDateError>> NbaV3StatsFantasyPointsByDateAsResult(NbaV3StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsFantasyPointsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsFantasyPointsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyGameNbaApi` | `src/SportsDataIo/Models/FantasyGameNbaApi.cs` |
| `NbaV3StatsFantasyPointsByDateError` | `src/SportsDataIo/Errors/NbaV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameLogsBySeason(NbaV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameLogsBySeasonError>> NbaV3StatsPlayerGameLogsBySeasonAsResult(NbaV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNbaApi` | `src/SportsDataIo/Models/PlayerGameNbaApi.cs` |
| `NbaV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/NbaV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameStatsByDateFinal(NbaV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameStatsByDateFinalError>> NbaV3StatsPlayerGameStatsByDateFinalAsResult(NbaV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsPlayerGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsPlayerGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNbaApi` | `src/SportsDataIo/Models/PlayerGameNbaApi.cs` |
| `NbaV3StatsPlayerGameStatsByDateFinalError` | `src/SportsDataIo/Errors/NbaV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameStatsByDateLiveFinal(NbaV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameStatsByDateLiveFinalError>> NbaV3StatsPlayerGameStatsByDateLiveFinalAsResult(NbaV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsPlayerGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsPlayerGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameNbaApi` | `src/SportsDataIo/Models/PlayerGameNbaApi.cs` |
| `NbaV3StatsPlayerGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/NbaV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerSeasonStats(NbaV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonNbaApi>, NbaV3StatsPlayerSeasonStatsError>> NbaV3StatsPlayerSeasonStatsAsResult(NbaV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonNbaApi` | `src/SportsDataIo/Models/PlayerSeasonNbaApi.cs` |
| `NbaV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/NbaV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerSeasonStatsByTeam(NbaV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonNbaApi>, NbaV3StatsPlayerSeasonStatsByTeamError>> NbaV3StatsPlayerSeasonStatsByTeamAsResult(NbaV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonNbaApi` | `src/SportsDataIo/Models/PlayerSeasonNbaApi.cs` |
| `NbaV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/NbaV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsTeamGameStatsByDateFinal(NbaV3StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNbaApi>, NbaV3StatsTeamGameStatsByDateFinalError>> NbaV3StatsTeamGameStatsByDateFinalAsResult(NbaV3StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNbaApi` | `src/SportsDataIo/Models/TeamGameNbaApi.cs` |
| `NbaV3StatsTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/NbaV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3StatsTeamStatsAllowedByPosition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsTeamStatsAllowedByPosition(NbaV3StatsTeamStatsAllowedByPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonNbaApi>, NbaV3StatsTeamStatsAllowedByPositionError>> NbaV3StatsTeamStatsAllowedByPositionAsResult(NbaV3StatsTeamStatsAllowedByPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3StatsTeamStatsAllowedByPositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3StatsTeamStatsAllowedByPositionRequest` | `src/SportsDataIo/Requests/NbaV3Stats/NbaV3StatsTeamStatsAllowedByPositionRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonNbaApi` | `src/SportsDataIo/Models/TeamSeasonNbaApi.cs` |
| `NbaV3StatsTeamStatsAllowedByPositionError` | `src/SportsDataIo/Errors/NbaV3StatsTeamStatsAllowedByPositionError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

