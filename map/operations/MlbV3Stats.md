<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Stats — operations

Accessor: `client.MlbV3Stats` · Source: `Api/MlbV3Stats.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3StatsBatterVsPitcherStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBatterVsPitcherStats(Format format, string hitterid, string pitcherid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsBatterVsPitcherStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsBatterVsPitcherStatsError` | `Errors/MlbV3StatsBatterVsPitcherStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore1`
- **Error**: `SdkException<MlbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoreFinalError` | `Errors/MlbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore1`
- **Error**: `SdkException<MlbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoreLiveFinalError` | `Errors/MlbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<MlbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresByDateFinalError` | `Errors/MlbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<MlbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresByDateLiveFinalError` | `Errors/MlbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsBoxScoresDeltaByDate(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<MlbV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `MlbV3StatsBoxScoresDeltaByDateError` | `Errors/MlbV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsFantasyPointsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyGame2>`
- **Error**: `SdkException<MlbV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyGame2` | `Models/FantasyGame2.cs` |
| `MlbV3StatsFantasyPointsByDateError` | `Errors/MlbV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `SdkException<MlbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame2` | `Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameLogsBySeasonError` | `Errors/MlbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `SdkException<MlbV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame2` | `Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameStatsByDateFinalError` | `Errors/MlbV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame2>`
- **Error**: `SdkException<MlbV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame2` | `Models/PlayerGame2.cs` |
| `MlbV3StatsPlayerGameStatsByDateLiveFinalError` | `Errors/MlbV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonSplitStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonSplitStats(Format format, string season, Split split, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonSplitStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Split` | `Models/Enums/Split.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonSplitStatsError` | `Errors/MlbV3StatsPlayerSeasonSplitStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsError` | `Errors/MlbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByAway

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByAway(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonStatsByAwayError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByAwayError` | `Errors/MlbV3StatsPlayerSeasonStatsByAwayError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByHome

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByHome(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonStatsByHomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByHomeError` | `Errors/MlbV3StatsPlayerSeasonStatsByHomeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsByTeamError` | `Errors/MlbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsPlayerSeasonStatsSplitByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsPlayerSeasonStatsSplitByTeam(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsPlayerSeasonStatsSplitByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsPlayerSeasonStatsSplitByTeamError` | `Errors/MlbV3StatsPlayerSeasonStatsSplitByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3StatsTeamHittingVsStartingPitcher

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3StatsTeamHittingVsStartingPitcher(Format format, string gameid, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason3>`
- **Error**: `SdkException<MlbV3StatsTeamHittingVsStartingPitcherError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason3` | `Models/PlayerSeason3.cs` |
| `MlbV3StatsTeamHittingVsStartingPitcherError` | `Errors/MlbV3StatsTeamHittingVsStartingPitcherError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

