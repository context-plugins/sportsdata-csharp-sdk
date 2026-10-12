<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Projections — operations

Accessor: `client.MlbV3Projections` · Source: `src/SportsDataIo/Api/MlbV3Projections.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3ProjectionsDepthCharts

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDepthCharts(MlbV3ProjectionsDepthChartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart1>`
- **Error**: `ApiException<MlbV3ProjectionsDepthChartsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDepthChartsRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDepthChartsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChart1` | `src/SportsDataIo/Models/TeamDepthChart1.cs` |
| `MlbV3ProjectionsDepthChartsError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDepthChartsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SlateId`
- **Returns**: `DfsSlateWithOwnershipProjection`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjection.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjection>`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjection.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlatesByDate(MlbV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlate` | `src/SportsDataIo/Models/DfsSlate.cs` |
| `MlbV3ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsPlayerDetailsByInjured(MlbV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player2>`
- **Error**: `ApiException<MlbV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player2` | `src/SportsDataIo/Models/Player2.cs` |
| `MlbV3ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/MlbV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerGameStatsByDate(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjection2>`
- **Error**: `ApiException<MlbV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection2` | `src/SportsDataIo/Models/PlayerGameProjection2.cs` |
| `MlbV3ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection2>`
- **Error**: `ApiException<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjection2` | `src/SportsDataIo/Models/PlayerSeasonProjection2.cs` |
| `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError` | `src/SportsDataIo/Errors/MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsStartingLineupsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsStartingLineupsByDate(MlbV3ProjectionsStartingLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<StartingLineups1>`
- **Error**: `ApiException<MlbV3ProjectionsStartingLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsStartingLineupsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsStartingLineupsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StartingLineups1` | `src/SportsDataIo/Models/StartingLineups1.cs` |
| `MlbV3ProjectionsStartingLineupsByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsStartingLineupsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

