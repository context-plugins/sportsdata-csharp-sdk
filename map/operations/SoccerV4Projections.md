<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Projections — operations

Accessor: `client.SoccerV4Projections` · Source: `src/SportsDataIo/Api/SoccerV4Projections.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsDfsSlatesByDate(SoccerV4ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<DfsSlate1>`
- **Error**: `ApiException<SoccerV4ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlate1` | `src/SportsDataIo/Models/DfsSlate1.cs` |
| `SoccerV4ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsPlayerDetailsByInjured(SoccerV4ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<Player7>`
- **Error**: `ApiException<SoccerV4ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player7` | `src/SportsDataIo/Models/Player7.cs` |
| `SoccerV4ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsProjectedPlayerGameStatsByDate(SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjection4>`
- **Error**: `ApiException<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjection4` | `src/SportsDataIo/Models/PlayerGameProjection4.cs` |
| `SoccerV4ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ProjectionsUpcomingDfsSlatesByCompetition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsUpcomingDfsSlatesByCompetition(SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<DfsSlate1>`
- **Error**: `ApiException<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest` | `src/SportsDataIo/Requests/SoccerV4Projections/SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlate1` | `src/SportsDataIo/Models/DfsSlate1.cs` |
| `SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError` | `src/SportsDataIo/Errors/SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

