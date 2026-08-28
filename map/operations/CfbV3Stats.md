<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Stats — operations

Accessor: `client.CfbV3Stats` · Source: `Api/CfbV3Stats.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3StatsBoxScoreFinal

- **Signature**: `CfbV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoreFinalError` | `Errors/CfbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoreLiveFinal

- **Signature**: `CfbV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoreLiveFinalError` | `Errors/CfbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByDateFinal

- **Signature**: `CfbV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoresByDateFinalError` | `Errors/CfbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByDateLiveFinal

- **Signature**: `CfbV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoresByDateLiveFinalError` | `Errors/CfbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByWeekFinal

- **Signature**: `CfbV3StatsBoxScoresByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoresByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoresByWeekFinalError` | `Errors/CfbV3StatsBoxScoresByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresByWeekLiveFinal

- **Signature**: `CfbV3StatsBoxScoresByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoresByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoresByWeekLiveFinalError` | `Errors/CfbV3StatsBoxScoresByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsBoxScoresDeltaByWeek

- **Signature**: `CfbV3StatsBoxScoresDeltaByWeek(Format format, string season, string week, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore1>`
- **Error**: `SdkException<CfbV3StatsBoxScoresDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore1` | `Models/BoxScore1.cs` |
| `CfbV3StatsBoxScoresDeltaByWeekError` | `Errors/CfbV3StatsBoxScoresDeltaByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameLogsBySeason

- **Signature**: `CfbV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<CfbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `CfbV3StatsPlayerGameLogsBySeasonError` | `Errors/CfbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameStatsByWeekFinal

- **Signature**: `CfbV3StatsPlayerGameStatsByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<CfbV3StatsPlayerGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `CfbV3StatsPlayerGameStatsByWeekFinalError` | `Errors/CfbV3StatsPlayerGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsPlayerGameStatsByWeekLiveFinal

- **Signature**: `CfbV3StatsPlayerGameStatsByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame1>`
- **Error**: `SdkException<CfbV3StatsPlayerGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame1` | `Models/PlayerGame1.cs` |
| `CfbV3StatsPlayerGameStatsByWeekLiveFinalError` | `Errors/CfbV3StatsPlayerGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsPlayerSeasonStats

- **Signature**: `CfbV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason1>`
- **Error**: `SdkException<CfbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason1` | `Models/PlayerSeason1.cs` |
| `CfbV3StatsPlayerSeasonStatsError` | `Errors/CfbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsPlayerSeasonStatsByTeam

- **Signature**: `CfbV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason1>`
- **Error**: `SdkException<CfbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason1` | `Models/PlayerSeason1.cs` |
| `CfbV3StatsPlayerSeasonStatsByTeamError` | `Errors/CfbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3StatsTeamGameStatsByWeekFinal

- **Signature**: `CfbV3StatsTeamGameStatsByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame1>`
- **Error**: `SdkException<CfbV3StatsTeamGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame1` | `Models/TeamGame1.cs` |
| `CfbV3StatsTeamGameStatsByWeekFinalError` | `Errors/CfbV3StatsTeamGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

