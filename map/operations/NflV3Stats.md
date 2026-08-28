<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Stats — operations

Accessor: `client.NflV3Stats` · Source: `Api/NflV3Stats.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3StatsBoxScoreByTeamFinal

- **Signature**: `NflV3StatsBoxScoreByTeamFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScoreV3`
- **Error**: `SdkException<NflV3StatsBoxScoreByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreByTeamFinalError` | `Errors/NflV3StatsBoxScoreByTeamFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoreByTeamLiveFinal

- **Signature**: `NflV3StatsBoxScoreByTeamLiveFinal(Format format, string season, string week, string hometeam, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScoreV3`
- **Error**: `SdkException<NflV3StatsBoxScoreByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreByTeamLiveFinalError` | `Errors/NflV3StatsBoxScoreByTeamLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoreFinal

- **Signature**: `NflV3StatsBoxScoreFinal(Format format, string scoreid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScoreV3`
- **Error**: `SdkException<NflV3StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreFinalError` | `Errors/NflV3StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoreLiveFinal

- **Signature**: `NflV3StatsBoxScoreLiveFinal(Format format, string scoreid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScoreV3`
- **Error**: `SdkException<NflV3StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoreLiveFinalError` | `Errors/NflV3StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoresByWeekFinal

- **Signature**: `NflV3StatsBoxScoresByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Error**: `SdkException<NflV3StatsBoxScoresByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresByWeekFinalError` | `Errors/NflV3StatsBoxScoresByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoresDeltaByWeek

- **Signature**: `NflV3StatsBoxScoresDeltaByWeek(Format format, string season, string week, Playerstoinclude playerstoinclude, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Error**: `SdkException<NflV3StatsBoxScoresDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Playerstoinclude` | `Models/Enums/Playerstoinclude.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresDeltaByWeekError` | `Errors/NflV3StatsBoxScoresDeltaByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsBoxScoresSimulation

- **Signature**: `NflV3StatsBoxScoresSimulation(Format format, string numberofplays, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScoreV3>`
- **Error**: `SdkException<NflV3StatsBoxScoresSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScoreV3` | `Models/BoxScoreV3.cs` |
| `NflV3StatsBoxScoresSimulationError` | `Errors/NflV3StatsBoxScoresSimulationError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseGameStatsAll

- **Signature**: `NflV3StatsFantasyDefenseGameStatsAll(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyDefenseGame>`
- **Error**: `SdkException<NflV3StatsFantasyDefenseGameStatsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseGame` | `Models/FantasyDefenseGame.cs` |
| `NflV3StatsFantasyDefenseGameStatsAllError` | `Errors/NflV3StatsFantasyDefenseGameStatsAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseGameStatsByTeam

- **Signature**: `NflV3StatsFantasyDefenseGameStatsByTeam(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FantasyDefenseGame`
- **Error**: `SdkException<NflV3StatsFantasyDefenseGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseGame` | `Models/FantasyDefenseGame.cs` |
| `NflV3StatsFantasyDefenseGameStatsByTeamError` | `Errors/NflV3StatsFantasyDefenseGameStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseSeasonStatsAll

- **Signature**: `NflV3StatsFantasyDefenseSeasonStatsAll(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyDefenseSeason>`
- **Error**: `SdkException<NflV3StatsFantasyDefenseSeasonStatsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseSeason` | `Models/FantasyDefenseSeason.cs` |
| `NflV3StatsFantasyDefenseSeasonStatsAllError` | `Errors/NflV3StatsFantasyDefenseSeasonStatsAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyDefenseSeasonStatsByTeam

- **Signature**: `NflV3StatsFantasyDefenseSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FantasyDefenseSeason`
- **Error**: `SdkException<NflV3StatsFantasyDefenseSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseSeason` | `Models/FantasyDefenseSeason.cs` |
| `NflV3StatsFantasyDefenseSeasonStatsByTeamError` | `Errors/NflV3StatsFantasyDefenseSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeek

- **Signature**: `NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerOwnership>`
- **Error**: `SdkException<NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerOwnership` | `Models/PlayerOwnership.cs` |
| `NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError` | `Errors/NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsFantasyPointsByWeek

- **Signature**: `NflV3StatsFantasyPointsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyGame2>`
- **Error**: `SdkException<NflV3StatsFantasyPointsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyGame2` | `Models/FantasyGame2.cs` |
| `NflV3StatsFantasyPointsByWeekError` | `Errors/NflV3StatsFantasyPointsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsGamesBySeasonFinal

- **Signature**: `NflV3StatsGamesBySeasonFinal(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3StatsGamesBySeasonFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3StatsGamesBySeasonFinalError` | `Errors/NflV3StatsGamesBySeasonFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsInjuriesAll

- **Signature**: `NflV3StatsInjuriesAll(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Injury>`
- **Error**: `SdkException<NflV3StatsInjuriesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Injury` | `Models/Injury.cs` |
| `NflV3StatsInjuriesAllError` | `Errors/NflV3StatsInjuriesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsInjuriesByTeam

- **Signature**: `NflV3StatsInjuriesByTeam(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Injury>`
- **Error**: `SdkException<NflV3StatsInjuriesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Injury` | `Models/Injury.cs` |
| `NflV3StatsInjuriesByTeamError` | `Errors/NflV3StatsInjuriesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameLogsBySeason

- **Signature**: `NflV3StatsPlayerGameLogsBySeason(Format format, string season, string playerid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameLogsBySeasonError` | `Errors/NflV3StatsPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStats

- **Signature**: `NflV3StatsPlayerGameRedZoneStats(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerGameRedZoneStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsError` | `Errors/NflV3StatsPlayerGameRedZoneStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStatsInsideFive

- **Signature**: `NflV3StatsPlayerGameRedZoneStatsInsideFive(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerGameRedZoneStatsInsideFiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsInsideFiveError` | `Errors/NflV3StatsPlayerGameRedZoneStatsInsideFiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameRedZoneStatsInsideTen

- **Signature**: `NflV3StatsPlayerGameRedZoneStatsInsideTen(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerGameRedZoneStatsInsideTenError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameRedZone` | `Models/PlayerGameRedZone.cs` |
| `NflV3StatsPlayerGameRedZoneStatsInsideTenError` | `Errors/NflV3StatsPlayerGameRedZoneStatsInsideTenError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByTeamFinal

- **Signature**: `NflV3StatsPlayerGameStatsByTeamFinal(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsByTeamFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsByTeamFinalError` | `Errors/NflV3StatsPlayerGameStatsByTeamFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByTeamLiveFinal

- **Signature**: `NflV3StatsPlayerGameStatsByTeamLiveFinal(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsByTeamLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsByTeamLiveFinalError` | `Errors/NflV3StatsPlayerGameStatsByTeamLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByWeekFinal

- **Signature**: `NflV3StatsPlayerGameStatsByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsByWeekFinalError` | `Errors/NflV3StatsPlayerGameStatsByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsByWeekLiveFinal

- **Signature**: `NflV3StatsPlayerGameStatsByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsByWeekLiveFinalError` | `Errors/NflV3StatsPlayerGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsDelta

- **Signature**: `NflV3StatsPlayerGameStatsDelta(Format format, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsDeltaError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsDeltaError` | `Errors/NflV3StatsPlayerGameStatsDeltaError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerGameStatsDeltaByWeek

- **Signature**: `NflV3StatsPlayerGameStatsDeltaByWeek(Format format, string season, string week, string minutes, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGame4>`
- **Error**: `SdkException<NflV3StatsPlayerGameStatsDeltaByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGame4` | `Models/PlayerGame4.cs` |
| `NflV3StatsPlayerGameStatsDeltaByWeekError` | `Errors/NflV3StatsPlayerGameStatsDeltaByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStats

- **Signature**: `NflV3StatsPlayerSeasonRedZoneStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonRedZoneStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsError` | `Errors/NflV3StatsPlayerSeasonRedZoneStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStatsInsideFive

- **Signature**: `NflV3StatsPlayerSeasonRedZoneStatsInsideFive(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError` | `Errors/NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonRedZoneStatsInsideTen

- **Signature**: `NflV3StatsPlayerSeasonRedZoneStatsInsideTen(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonRedZone>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonRedZoneStatsInsideTenError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonRedZone` | `Models/PlayerSeasonRedZone.cs` |
| `NflV3StatsPlayerSeasonRedZoneStatsInsideTenError` | `Errors/NflV3StatsPlayerSeasonRedZoneStatsInsideTenError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonStats

- **Signature**: `NflV3StatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason5>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason5` | `Models/PlayerSeason5.cs` |
| `NflV3StatsPlayerSeasonStatsError` | `Errors/NflV3StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonStatsByTeam

- **Signature**: `NflV3StatsPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason5>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason5` | `Models/PlayerSeason5.cs` |
| `NflV3StatsPlayerSeasonStatsByTeamError` | `Errors/NflV3StatsPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsPlayerSeasonThirdDownStats

- **Signature**: `NflV3StatsPlayerSeasonThirdDownStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonThirdDown>`
- **Error**: `SdkException<NflV3StatsPlayerSeasonThirdDownStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonThirdDown` | `Models/PlayerSeasonThirdDown.cs` |
| `NflV3StatsPlayerSeasonThirdDownStatsError` | `Errors/NflV3StatsPlayerSeasonThirdDownStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsProBowlers

- **Signature**: `NflV3StatsProBowlers(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerInfo>`
- **Error**: `SdkException<NflV3StatsProBowlersError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerInfo` | `Models/PlayerInfo.cs` |
| `NflV3StatsProBowlersError` | `Errors/NflV3StatsProBowlersError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3StatsTeamGameStatsByGameFinal

- **Signature**: `NflV3StatsTeamGameStatsByGameFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame4>`
- **Error**: `SdkException<NflV3StatsTeamGameStatsByGameFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame4` | `Models/TeamGame4.cs` |
| `NflV3StatsTeamGameStatsByGameFinalError` | `Errors/NflV3StatsTeamGameStatsByGameFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

