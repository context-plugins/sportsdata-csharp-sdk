<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Projections — operations

Accessor: `client.NflV3Projections` · Source: `Api/NflV3Projections.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3ProjectionsDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlateOwnershipProjectionsBySlate(Format format, string slateId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `DfsSlateWithOwnershipProjection`
- **Error**: `SdkException<NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError` | `Errors/NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjection>`
- **Error**: `SdkException<NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError` | `Errors/NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlatesByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Error**: `SdkException<NflV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate` | `Models/DfsSlate.cs` |
| `NflV3ProjectionsDfsSlatesByDateError` | `Errors/NflV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlatesByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlatesByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Error**: `SdkException<NflV3ProjectionsDfsSlatesByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate` | `Models/DfsSlate.cs` |
| `NflV3ProjectionsDfsSlatesByWeekError` | `Errors/NflV3ProjectionsDfsSlatesByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsIdpProjectedPlayerGameStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsIdpProjectedPlayerGameStatsByTeam(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Error**: `SdkException<NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection` | `Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError` | `Errors/NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsIdpProjectedPlayerGameStatsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsIdpProjectedPlayerGameStatsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Error**: `SdkException<NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection` | `Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError` | `Errors/NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsPlayerDetailsByInjured(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<NflV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `NflV3ProjectionsPlayerDetailsByInjuredError` | `Errors/NflV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalaries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalaries(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyDefenseGameProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseGameProjection` | `Models/FantasyDefenseGameProjection.cs` |
| `NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError` | `Errors/NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdp(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FantasyDefenseSeasonProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyDefenseSeasonProjection` | `Models/FantasyDefenseSeasonProjection.cs` |
| `NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError` | `Errors/NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerGameStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerGameStatsByTeam(Format format, string season, string week, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedPlayerGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection` | `Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsProjectedPlayerGameStatsByTeamError` | `Errors/NflV3ProjectionsProjectedPlayerGameStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerGameStatsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerGameStatsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedPlayerGameStatsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection` | `Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsProjectedPlayerGameStatsByWeekError` | `Errors/NflV3ProjectionsProjectedPlayerGameStatsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdp(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonProjection` | `Models/PlayerSeasonProjection.cs` |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError` | `Errors/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection>`
- **Error**: `SdkException<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonProjection` | `Models/PlayerSeasonProjection.cs` |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError` | `Errors/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

