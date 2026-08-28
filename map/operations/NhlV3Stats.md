<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Stats — operations

Accessor: `client.NhlV3Stats` · Source: `Api/NhlV3Stats.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3StatsBoxScoreFinal

- **Signature**: `NhlV3StatsBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore4`
- **Error**: `SdkException<NhlV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `NhlV3StatsBoxScoreFinalError` | `Errors/NhlV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsBoxScoreLiveFinal

- **Signature**: `NhlV3StatsBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore4`
- **Error**: `SdkException<NhlV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `NhlV3StatsBoxScoreLiveFinalError` | `Errors/NhlV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresByDateFinal

- **Signature**: `NhlV3StatsBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<NhlV3StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `NhlV3StatsBoxScoresByDateFinalError` | `Errors/NhlV3StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresByDateLiveFinal

- **Signature**: `NhlV3StatsBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<NhlV3StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `NhlV3StatsBoxScoresByDateLiveFinalError` | `Errors/NhlV3StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsBoxScoresDeltaByDate

- **Signature**: `NhlV3StatsBoxScoresDeltaByDate(Format format, string date, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore4>`
- **Error**: `SdkException<NhlV3StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore4` | `Models/BoxScore4.cs` |
| `NhlV3StatsBoxScoresDeltaByDateError` | `Errors/NhlV3StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsFantasyPointsByDate

- **Signature**: `NhlV3StatsFantasyPointsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyGame3>`
- **Error**: `SdkException<NhlV3StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyGame3` | `Models/FantasyGame3.cs` |
| `NhlV3StatsFantasyPointsByDateError` | `Errors/NhlV3StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsLineCombinationsBySeason

- **Signature**: `NhlV3StatsLineCombinationsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamLine>`
- **Error**: `SdkException<NhlV3StatsLineCombinationsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamLine` | `Models/TeamLine.cs` |
| `NhlV3StatsLineCombinationsBySeasonError` | `Errors/NhlV3StatsLineCombinationsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameLogsBySeason

- **Signature**: `NhlV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<NhlV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `NhlV3StatsPlayerGameLogsBySeasonError` | `Errors/NhlV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameStatsByDateFinal

- **Signature**: `NhlV3StatsPlayerGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<NhlV3StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `NhlV3StatsPlayerGameStatsByDateFinalError` | `Errors/NhlV3StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsPlayerGameStatsByDateLiveFinal

- **Signature**: `NhlV3StatsPlayerGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame5>`
- **Error**: `SdkException<NhlV3StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame5` | `Models/PlayerGame5.cs` |
| `NhlV3StatsPlayerGameStatsByDateLiveFinalError` | `Errors/NhlV3StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsPlayerSeasonStats

- **Signature**: `NhlV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `SdkException<NhlV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason6` | `Models/PlayerSeason6.cs` |
| `NhlV3StatsPlayerSeasonStatsError` | `Errors/NhlV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsPlayerSeasonStatsByTeam

- **Signature**: `NhlV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason6>`
- **Error**: `SdkException<NhlV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason6` | `Models/PlayerSeason6.cs` |
| `NhlV3StatsPlayerSeasonStatsByTeamError` | `Errors/NhlV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsTeamGameStatsByDateFinal

- **Signature**: `NhlV3StatsTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `SdkException<NhlV3StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame5` | `Models/TeamGame5.cs` |
| `NhlV3StatsTeamGameStatsByDateFinalError` | `Errors/NhlV3StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3StatsTeamStatsAllowedByPosition

- **Signature**: `NhlV3StatsTeamStatsAllowedByPosition(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason5>`
- **Error**: `SdkException<NhlV3StatsTeamStatsAllowedByPositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason5` | `Models/TeamSeason5.cs` |
| `NhlV3StatsTeamStatsAllowedByPositionError` | `Errors/NhlV3StatsTeamStatsAllowedByPositionError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

