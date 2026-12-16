<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Projections — operations

Accessor: `client.NflV3Projections` · Source: `src/SportsDataIo/Api/NflV3Projections.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3ProjectionsDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlateOwnershipProjectionsBySlate(NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SlateId`
- **Returns**: `DfsSlateWithOwnershipProjection`
- **Result**: `Task<ApiResult<DfsSlateWithOwnershipProjection, NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>> NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateAsResult(NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjection.cs` |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError` | `src/SportsDataIo/Errors/NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjection>, NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>> NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingAsResult(NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjection.cs` |
| `NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError` | `src/SportsDataIo/Errors/NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlatesByDate(NflV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlate>, NflV3ProjectionsDfsSlatesByDateError>> NflV3ProjectionsDfsSlatesByDateAsResult(NflV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlate` | `src/SportsDataIo/Models/DfsSlate.cs` |
| `NflV3ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/NflV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsDfsSlatesByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsDfsSlatesByWeek(NflV3ProjectionsDfsSlatesByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<DfsSlate>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlate>, NflV3ProjectionsDfsSlatesByWeekError>> NflV3ProjectionsDfsSlatesByWeekAsResult(NflV3ProjectionsDfsSlatesByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsDfsSlatesByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsDfsSlatesByWeekRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsDfsSlatesByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlate` | `src/SportsDataIo/Models/DfsSlate.cs` |
| `NflV3ProjectionsDfsSlatesByWeekError` | `src/SportsDataIo/Errors/NflV3ProjectionsDfsSlatesByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsIdpProjectedPlayerGameStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsIdpProjectedPlayerGameStatsByTeam(NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError>> NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamAsResult(NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection` | `src/SportsDataIo/Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError` | `src/SportsDataIo/Errors/NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsIdpProjectedPlayerGameStatsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsIdpProjectedPlayerGameStatsByWeek(NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError>> NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekAsResult(NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection` | `src/SportsDataIo/Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError` | `src/SportsDataIo/Errors/NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsPlayerDetailsByInjured(NflV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Result**: `Task<ApiResult<IReadOnlyList<Player>, NflV3ProjectionsPlayerDetailsByInjuredError>> NflV3ProjectionsPlayerDetailsByInjuredAsResult(NflV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player` | `src/SportsDataIo/Models/Player.cs` |
| `NflV3ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/NflV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalaries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalaries(NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<FantasyDefenseGameProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyDefenseGameProjection>, NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError>> NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesAsResult(NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseGameProjection` | `src/SportsDataIo/Models/FantasyDefenseGameProjection.cs` |
| `NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdp(NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<FantasyDefenseSeasonProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyDefenseSeasonProjection>, NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError>> NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpAsResult(NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyDefenseSeasonProjection` | `src/SportsDataIo/Models/FantasyDefenseSeasonProjection.cs` |
| `NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerGameStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerGameStatsByTeam(NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Team`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsProjectedPlayerGameStatsByTeamError>> NflV3ProjectionsProjectedPlayerGameStatsByTeamAsResult(NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedPlayerGameStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection` | `src/SportsDataIo/Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsProjectedPlayerGameStatsByTeamError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedPlayerGameStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerGameStatsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerGameStatsByWeek(NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<PlayerGameProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsProjectedPlayerGameStatsByWeekError>> NflV3ProjectionsProjectedPlayerGameStatsByWeekAsResult(NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedPlayerGameStatsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection` | `src/SportsDataIo/Models/PlayerGameProjection.cs` |
| `NflV3ProjectionsProjectedPlayerGameStatsByWeekError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedPlayerGameStatsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerSeasonStatsWithAdp

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdp(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonProjection>, NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpAsResult(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjection` | `src/SportsDataIo/Models/PlayerSeasonProjection.cs` |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonProjection>, NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamAsResult(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest` | `src/SportsDataIo/Requests/NflV3Projections/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonProjection` | `src/SportsDataIo/Models/PlayerSeasonProjection.cs` |
| `NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError` | `src/SportsDataIo/Errors/NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

