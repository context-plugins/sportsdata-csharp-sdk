<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Projections — operations

Accessor: `client.NbaV3Projections` · Source: `Api/NbaV3Projections.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3ProjectionsDfsSlatesByDate

- **Signature**: `NbaV3ProjectionsDfsSlatesByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate2>`
- **Error**: `SdkException<NbaV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate2` | `Models/DfsSlate2.cs` |
| `NbaV3ProjectionsDfsSlatesByDateError` | `Errors/NbaV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3ProjectionsPlayerDetailsByInjured

- **Signature**: `NbaV3ProjectionsPlayerDetailsByInjured(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player4>`
- **Error**: `SdkException<NbaV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player4` | `Models/Player4.cs` |
| `NbaV3ProjectionsPlayerDetailsByInjuredError` | `Errors/NbaV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerGameStatsByDate

- **Signature**: `NbaV3ProjectionsProjectedPlayerGameStatsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection1>`
- **Error**: `SdkException<NbaV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection1` | `Models/PlayerGameProjection1.cs` |
| `NbaV3ProjectionsProjectedPlayerGameStatsByDateError` | `Errors/NbaV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerSeasonStats

- **Signature**: `NbaV3ProjectionsProjectedPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection1>`
- **Error**: `SdkException<NbaV3ProjectionsProjectedPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonProjection1` | `Models/PlayerSeasonProjection1.cs` |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsError` | `Errors/NbaV3ProjectionsProjectedPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam

- **Signature**: `NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection1>`
- **Error**: `SdkException<NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonProjection1` | `Models/PlayerSeasonProjection1.cs` |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError` | `Errors/NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3ProjectionsStartingLineupsByDate

- **Signature**: `NbaV3ProjectionsStartingLineupsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<StartingLineups1>`
- **Error**: `SdkException<NbaV3ProjectionsStartingLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `StartingLineups1` | `Models/StartingLineups1.cs` |
| `NbaV3ProjectionsStartingLineupsByDateError` | `Errors/NbaV3ProjectionsStartingLineupsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

