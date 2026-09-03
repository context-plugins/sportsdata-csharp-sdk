<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Stats — operations

Accessor: `client.NbaV3Stats` · Source: `Api/NbaV3Stats.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3StatsAllStars

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsAllStars(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerInfo>`
- **Error**: `SdkException<NbaV3StatsAllStarsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerInfo` | `Models/PlayerInfo.cs` |
| `NbaV3StatsAllStarsError` | `Errors/NbaV3StatsAllStarsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore`
- **Error**: `SdkException<NbaV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `NbaV3StatsBoxScoreFinalError` | `Errors/NbaV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore`
- **Error**: `SdkException<NbaV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `NbaV3StatsBoxScoreLiveFinalError` | `Errors/NbaV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<NbaV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresByDateFinalError` | `Errors/NbaV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<NbaV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresByDateLiveFinalError` | `Errors/NbaV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsBoxScoresDeltaByDate(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<NbaV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `NbaV3StatsBoxScoresDeltaByDateError` | `Errors/NbaV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsFantasyPointsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyGame1>`
- **Error**: `SdkException<NbaV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyGame1` | `Models/FantasyGame1.cs` |
| `NbaV3StatsFantasyPointsByDateError` | `Errors/NbaV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<NbaV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `NbaV3StatsPlayerGameLogsBySeasonError` | `Errors/NbaV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<NbaV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `NbaV3StatsPlayerGameStatsByDateFinalError` | `Errors/NbaV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<NbaV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `NbaV3StatsPlayerGameStatsByDateLiveFinalError` | `Errors/NbaV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason1>`
- **Error**: `SdkException<NbaV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason1` | `Models/PlayerSeason1.cs` |
| `NbaV3StatsPlayerSeasonStatsError` | `Errors/NbaV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason1>`
- **Error**: `SdkException<NbaV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason1` | `Models/PlayerSeason1.cs` |
| `NbaV3StatsPlayerSeasonStatsByTeamError` | `Errors/NbaV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame1>`
- **Error**: `SdkException<NbaV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame1` | `Models/TeamGame1.cs` |
| `NbaV3StatsTeamGameStatsByDateFinalError` | `Errors/NbaV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3StatsTeamStatsAllowedByPosition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3StatsTeamStatsAllowedByPosition(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason1>`
- **Error**: `SdkException<NbaV3StatsTeamStatsAllowedByPositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason1` | `Models/TeamSeason1.cs` |
| `NbaV3StatsTeamStatsAllowedByPositionError` | `Errors/NbaV3StatsTeamStatsAllowedByPositionError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

