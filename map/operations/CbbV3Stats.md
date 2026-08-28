<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Stats — operations

Accessor: `client.CbbV3Stats` · Source: `Api/CbbV3Stats.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3StatsBoxScoreFinal

- **Signature**: `CbbV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore`
- **Error**: `SdkException<CbbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `CbbV3StatsBoxScoreFinalError` | `Errors/CbbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoreLiveFinal

- **Signature**: `CbbV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore`
- **Error**: `SdkException<CbbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `CbbV3StatsBoxScoreLiveFinalError` | `Errors/CbbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateFinal

- **Signature**: `CbbV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<CbbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `CbbV3StatsBoxScoresByDateFinalError` | `Errors/CbbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateLiveFinal

- **Signature**: `CbbV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<CbbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `CbbV3StatsBoxScoresByDateLiveFinalError` | `Errors/CbbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresDeltaByDate

- **Signature**: `CbbV3StatsBoxScoresDeltaByDate(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore>`
- **Error**: `SdkException<CbbV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore` | `Models/BoxScore.cs` |
| `CbbV3StatsBoxScoresDeltaByDateError` | `Errors/CbbV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameLogsBySeason

- **Signature**: `CbbV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Error**: `SdkException<CbbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame` | `Models/PlayerGame.cs` |
| `CbbV3StatsPlayerGameLogsBySeasonError` | `Errors/CbbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateFinal

- **Signature**: `CbbV3StatsPlayerGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Error**: `SdkException<CbbV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame` | `Models/PlayerGame.cs` |
| `CbbV3StatsPlayerGameStatsByDateFinalError` | `Errors/CbbV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateLiveFinal

- **Signature**: `CbbV3StatsPlayerGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame>`
- **Error**: `SdkException<CbbV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame` | `Models/PlayerGame.cs` |
| `CbbV3StatsPlayerGameStatsByDateLiveFinalError` | `Errors/CbbV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStats

- **Signature**: `CbbV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason>`
- **Error**: `SdkException<CbbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason` | `Models/PlayerSeason.cs` |
| `CbbV3StatsPlayerSeasonStatsError` | `Errors/CbbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStatsByTeam

- **Signature**: `CbbV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason>`
- **Error**: `SdkException<CbbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason` | `Models/PlayerSeason.cs` |
| `CbbV3StatsPlayerSeasonStatsByTeamError` | `Errors/CbbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsTeamGameStatsByDateFinal

- **Signature**: `CbbV3StatsTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Error**: `SdkException<CbbV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame` | `Models/TeamGame.cs` |
| `CbbV3StatsTeamGameStatsByDateFinalError` | `Errors/CbbV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

