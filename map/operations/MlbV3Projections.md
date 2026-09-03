<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Projections — operations

Accessor: `client.MlbV3Projections` · Source: `Api/MlbV3Projections.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3ProjectionsDepthCharts

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDepthCharts(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart1>`
- **Error**: `SdkException<MlbV3ProjectionsDepthChartsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamDepthChart1` | `Models/TeamDepthChart1.cs` |
| `MlbV3ProjectionsDepthChartsError` | `Errors/MlbV3ProjectionsDepthChartsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate(Format format, int slateId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `DfsSlateWithOwnershipProjection`
- **Error**: `SdkException<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError` | `Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjection>`
- **Error**: `SdkException<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError` | `Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlatesByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Error**: `SdkException<MlbV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate` | `Models/DfsSlate.cs` |
| `MlbV3ProjectionsDfsSlatesByDateError` | `Errors/MlbV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsPlayerDetailsByInjured(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player2>`
- **Error**: `SdkException<MlbV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player2` | `Models/Player2.cs` |
| `MlbV3ProjectionsPlayerDetailsByInjuredError` | `Errors/MlbV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerGameStatsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection2>`
- **Error**: `SdkException<MlbV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection2` | `Models/PlayerGameProjection2.cs` |
| `MlbV3ProjectionsProjectedPlayerGameStatsByDateError` | `Errors/MlbV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection2>`
- **Error**: `SdkException<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeasonProjection2` | `Models/PlayerSeasonProjection2.cs` |
| `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError` | `Errors/MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ProjectionsStartingLineupsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsStartingLineupsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<StartingLineups1>`
- **Error**: `SdkException<MlbV3ProjectionsStartingLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `StartingLineups1` | `Models/StartingLineups1.cs` |
| `MlbV3ProjectionsStartingLineupsByDateError` | `Errors/MlbV3ProjectionsStartingLineupsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

