<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Projections — operations

Accessor: `client.SoccerV4Projections` · Source: `src/SportsDataIo/Api/SoccerV4Projections.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsDfsSlatesByDate(SoccerV4ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<DfsSlateSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateSoccerApi>, SoccerV4ProjectionsDfsSlatesByDateError>> SoccerV4ProjectionsDfsSlatesByDateAsResult(SoccerV4ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateSoccerApi` | `src/SportsDataIo/Models/DfsSlateSoccerApi.cs` |
| `SoccerV4ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsPlayerDetailsByInjured(SoccerV4ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<PlayerSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSoccerApi>, SoccerV4ProjectionsPlayerDetailsByInjuredError>> SoccerV4ProjectionsPlayerDetailsByInjuredAsResult(SoccerV4ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSoccerApi` | `src/SportsDataIo/Models/PlayerSoccerApi.cs` |
| `SoccerV4ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsProjectedPlayerGameStatsByDate(SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjectionSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjectionSoccerApi>, SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>> SoccerV4ProjectionsProjectedPlayerGameStatsByDateAsResult(SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjectionSoccerApi` | `src/SportsDataIo/Models/PlayerGameProjectionSoccerApi.cs` |
| `SoccerV4ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsUpcomingDfsSlatesByCompetition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsUpcomingDfsSlatesByCompetition(SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<DfsSlateSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateSoccerApi>, SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>> SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionAsResult(SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateSoccerApi` | `src/SportsDataIo/Models/DfsSlateSoccerApi.cs` |
| `SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

