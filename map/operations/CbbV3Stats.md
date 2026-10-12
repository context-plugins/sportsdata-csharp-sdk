<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Stats — operations

Accessor: `client.CbbV3Stats` · Source: `src/SportsDataIo/Api/CbbV3Stats.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoreFinal(CbbV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore4`
- **Error**: `ApiException<CbbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore4` | `src/SportsDataIo/Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/CbbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoreLiveFinal(CbbV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore4`
- **Error**: `ApiException<CbbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore4` | `src/SportsDataIo/Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/CbbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresByDateFinal(CbbV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `ApiException<CbbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore4` | `src/SportsDataIo/Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/CbbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresByDateLiveFinal(CbbV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `ApiException<CbbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore4` | `src/SportsDataIo/Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/CbbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresDeltaByDate(CbbV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `ApiException<CbbV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsBoxScoresDeltaByDateRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsBoxScoresDeltaByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore4` | `src/SportsDataIo/Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresDeltaByDateError` | `src/SportsDataIo/Errors/CbbV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameLogsBySeason(CbbV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `ApiException<CbbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame5` | `src/SportsDataIo/Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/CbbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameStatsByDateFinal(CbbV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `ApiException<CbbV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsPlayerGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsPlayerGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame5` | `src/SportsDataIo/Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameStatsByDateFinalError` | `src/SportsDataIo/Errors/CbbV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameStatsByDateLiveFinal(CbbV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `ApiException<CbbV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsPlayerGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsPlayerGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame5` | `src/SportsDataIo/Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/CbbV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerSeasonStats(CbbV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `ApiException<CbbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason6` | `src/SportsDataIo/Models/PlayerSeason6.cs` |
| `CbbV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/CbbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerSeasonStatsByTeam(CbbV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `ApiException<CbbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason6` | `src/SportsDataIo/Models/PlayerSeason6.cs` |
| `CbbV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/CbbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsTeamGameStatsByDateFinal(CbbV3StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `ApiException<CbbV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3StatsTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/CbbV3Stats/CbbV3StatsTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame5` | `src/SportsDataIo/Models/TeamGame5.cs` |
| `CbbV3StatsTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/CbbV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

