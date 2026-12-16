<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Projections — operations

Accessor: `client.NbaV3Projections` · Source: `src/SportsDataIo/Api/NbaV3Projections.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsDfsSlatesByDate(NbaV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<DfsSlateNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateNbaApi>, NbaV3ProjectionsDfsSlatesByDateError>> NbaV3ProjectionsDfsSlatesByDateAsResult(NbaV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateNbaApi` | `src/SportsDataIo/Models/DfsSlateNbaApi.cs` |
| `NbaV3ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/NbaV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsPlayerDetailsByInjured(NbaV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNbaApi>, NbaV3ProjectionsPlayerDetailsByInjuredError>> NbaV3ProjectionsPlayerDetailsByInjuredAsResult(NbaV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNbaApi` | `src/SportsDataIo/Models/PlayerNbaApi.cs` |
| `NbaV3ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/NbaV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsProjectedPlayerGameStatsByDate(NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjectionNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerGameStatsByDateError>> NbaV3ProjectionsProjectedPlayerGameStatsByDateAsResult(NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjectionNbaApi` | `src/SportsDataIo/Models/PlayerGameProjectionNbaApi.cs` |
| `NbaV3ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/NbaV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsProjectedPlayerSeasonStats(NbaV3ProjectionsProjectedPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonProjectionNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerSeasonStatsError>> NbaV3ProjectionsProjectedPlayerSeasonStatsAsResult(NbaV3ProjectionsProjectedPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsProjectedPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsProjectedPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjectionNbaApi` | `src/SportsDataIo/Models/PlayerSeasonProjectionNbaApi.cs` |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsError` | `src/SportsDataIo/Errors/NbaV3ProjectionsProjectedPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam(NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonProjectionNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError>> NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamAsResult(NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjectionNbaApi` | `src/SportsDataIo/Models/PlayerSeasonProjectionNbaApi.cs` |
| `NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ProjectionsStartingLineupsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ProjectionsStartingLineupsByDate(NbaV3ProjectionsStartingLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<StartingLineups>`
- **Result**: `Task<ApiResult<IReadOnlyList<StartingLineups>, NbaV3ProjectionsStartingLineupsByDateError>> NbaV3ProjectionsStartingLineupsByDateAsResult(NbaV3ProjectionsStartingLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ProjectionsStartingLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ProjectionsStartingLineupsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Projections/NbaV3ProjectionsStartingLineupsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StartingLineups` | `src/SportsDataIo/Models/StartingLineups.cs` |
| `NbaV3ProjectionsStartingLineupsByDateError` | `src/SportsDataIo/Errors/NbaV3ProjectionsStartingLineupsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

