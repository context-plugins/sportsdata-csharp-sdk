<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Stats — operations

Accessor: `client.MlbV3Stats` · Source: `src/SportsDataIo/Api/MlbV3Stats.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3StatsBatterVsPitcherStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBatterVsPitcherStats(MlbV3StatsBatterVsPitcherStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Hitterid`, `Pitcherid`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsBatterVsPitcherStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBatterVsPitcherStatsRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBatterVsPitcherStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsBatterVsPitcherStatsError` | `src/SportsDataIo/Errors/MlbV3StatsBatterVsPitcherStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoreFinal(MlbV3StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore1`
- **Error**: `ApiException<MlbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore1` | `src/SportsDataIo/Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/MlbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoreLiveFinal(MlbV3StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScore1`
- **Error**: `ApiException<MlbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore1` | `src/SportsDataIo/Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/MlbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresByDateFinal(MlbV3StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `ApiException<MlbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore1` | `src/SportsDataIo/Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/MlbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresByDateLiveFinal(MlbV3StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `ApiException<MlbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore1` | `src/SportsDataIo/Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/MlbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresDeltaByDate(MlbV3StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `ApiException<MlbV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsBoxScoresDeltaByDateRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsBoxScoresDeltaByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScore1` | `src/SportsDataIo/Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresDeltaByDateError` | `src/SportsDataIo/Errors/MlbV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsFantasyPointsByDate(MlbV3StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<FantasyGame2>`
- **Error**: `ApiException<MlbV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsFantasyPointsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsFantasyPointsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyGame2` | `src/SportsDataIo/Models/FantasyGame2.cs` |
| `MlbV3StatsFantasyPointsByDateError` | `src/SportsDataIo/Errors/MlbV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameLogsBySeason(MlbV3StatsPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Playerid`, `Numberofgames`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `ApiException<MlbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame2` | `src/SportsDataIo/Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameStatsByDateFinal(MlbV3StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `ApiException<MlbV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame2` | `src/SportsDataIo/Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameStatsByDateFinalError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameStatsByDateLiveFinal(MlbV3StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `ApiException<MlbV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGame2` | `src/SportsDataIo/Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonSplitStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonSplitStats(MlbV3StatsPlayerSeasonSplitStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonSplitStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonSplitStatsRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonSplitStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Split` | `src/SportsDataIo/Models/Enums/Split.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonSplitStatsError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonSplitStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStats(MlbV3StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByAway

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByAway(MlbV3StatsPlayerSeasonStatsByAwayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonStatsByAwayError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonStatsByAwayRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonStatsByAwayRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByAwayError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonStatsByAwayError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByHome

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByHome(MlbV3StatsPlayerSeasonStatsByHomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonStatsByHomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonStatsByHomeRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonStatsByHomeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByHomeError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonStatsByHomeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByTeam(MlbV3StatsPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsSplitByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsSplitByTeam(MlbV3StatsPlayerSeasonStatsSplitByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsPlayerSeasonStatsSplitByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsPlayerSeasonStatsSplitByTeamRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsPlayerSeasonStatsSplitByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsSplitByTeamError` | `src/SportsDataIo/Errors/MlbV3StatsPlayerSeasonStatsSplitByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3StatsTeamHittingVsStartingPitcher

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsTeamHittingVsStartingPitcher(MlbV3StatsTeamHittingVsStartingPitcherRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `ApiException<MlbV3StatsTeamHittingVsStartingPitcherError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3StatsTeamHittingVsStartingPitcherRequest` | `src/SportsDataIo/Requests/MlbV3Stats/MlbV3StatsTeamHittingVsStartingPitcherRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeason3` | `src/SportsDataIo/Models/PlayerSeason3.cs` |
| `MlbV3StatsTeamHittingVsStartingPitcherError` | `src/SportsDataIo/Errors/MlbV3StatsTeamHittingVsStartingPitcherError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

