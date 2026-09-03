<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Stats — operations

Accessor: `client.CbbV3Stats` · Source: `Api/CbbV3Stats.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore4`
- **Error**: `SdkException<CbbV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoreFinalError` | `Errors/CbbV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore4`
- **Error**: `SdkException<CbbV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoreLiveFinalError` | `Errors/CbbV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<CbbV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresByDateFinalError` | `Errors/CbbV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<CbbV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresByDateLiveFinalError` | `Errors/CbbV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsBoxScoresDeltaByDate(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<CbbV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `CbbV3StatsBoxScoresDeltaByDateError` | `Errors/CbbV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<CbbV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameLogsBySeasonError` | `Errors/CbbV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<CbbV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameStatsByDateFinalError` | `Errors/CbbV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<CbbV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `CbbV3StatsPlayerGameStatsByDateLiveFinalError` | `Errors/CbbV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `SdkException<CbbV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason6` | `Models/PlayerSeason6.cs` |
| `CbbV3StatsPlayerSeasonStatsError` | `Errors/CbbV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `SdkException<CbbV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason6` | `Models/PlayerSeason6.cs` |
| `CbbV3StatsPlayerSeasonStatsByTeamError` | `Errors/CbbV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3StatsTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `SdkException<CbbV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame5` | `Models/TeamGame5.cs` |
| `CbbV3StatsTeamGameStatsByDateFinalError` | `Errors/CbbV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

