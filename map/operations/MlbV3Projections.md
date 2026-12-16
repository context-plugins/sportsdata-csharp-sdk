<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Projections — operations

Accessor: `client.MlbV3Projections` · Source: `src/SportsDataIo/Api/MlbV3Projections.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3ProjectionsDepthCharts

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDepthCharts(MlbV3ProjectionsDepthChartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamDepthChartMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamDepthChartMlbApi>, MlbV3ProjectionsDepthChartsError>> MlbV3ProjectionsDepthChartsAsResult(MlbV3ProjectionsDepthChartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsDepthChartsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDepthChartsRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDepthChartsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChartMlbApi` | `src/SportsDataIo/Models/TeamDepthChartMlbApi.cs` |
| `MlbV3ProjectionsDepthChartsError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDepthChartsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SlateId`
- **Returns**: `DfsSlateWithOwnershipProjectionMlbApi`
- **Result**: `Task<ApiResult<DfsSlateWithOwnershipProjectionMlbApi, MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>> MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateAsResult(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjectionMlbApi` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjectionMlbApi.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>, MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>> MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingAsResult(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjectionMlbApi` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjectionMlbApi.cs` |
| `MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsDfsSlatesByDate(MlbV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<DfsSlateMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateMlbApi>, MlbV3ProjectionsDfsSlatesByDateError>> MlbV3ProjectionsDfsSlatesByDateAsResult(MlbV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateMlbApi` | `src/SportsDataIo/Models/DfsSlateMlbApi.cs` |
| `MlbV3ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsPlayerDetailsByInjured(MlbV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerMlbApi>, MlbV3ProjectionsPlayerDetailsByInjuredError>> MlbV3ProjectionsPlayerDetailsByInjuredAsResult(MlbV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerMlbApi` | `src/SportsDataIo/Models/PlayerMlbApi.cs` |
| `MlbV3ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/MlbV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerGameStatsByDate(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjectionMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjectionMlbApi>, MlbV3ProjectionsProjectedPlayerGameStatsByDateError>> MlbV3ProjectionsProjectedPlayerGameStatsByDateAsResult(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjectionMlbApi` | `src/SportsDataIo/Models/PlayerGameProjectionMlbApi.cs` |
| `MlbV3ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonProjectionMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionMlbApi>, MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>> MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpAsResult(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjectionMlbApi` | `src/SportsDataIo/Models/PlayerSeasonProjectionMlbApi.cs` |
| `MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError` | `src/SportsDataIo/Errors/MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ProjectionsStartingLineupsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ProjectionsStartingLineupsByDate(MlbV3ProjectionsStartingLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<StartingLineupsMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StartingLineupsMlbApi>, MlbV3ProjectionsStartingLineupsByDateError>> MlbV3ProjectionsStartingLineupsByDateAsResult(MlbV3ProjectionsStartingLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3ProjectionsStartingLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ProjectionsStartingLineupsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Projections/MlbV3ProjectionsStartingLineupsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StartingLineupsMlbApi` | `src/SportsDataIo/Models/StartingLineupsMlbApi.cs` |
| `MlbV3ProjectionsStartingLineupsByDateError` | `src/SportsDataIo/Errors/MlbV3ProjectionsStartingLineupsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

