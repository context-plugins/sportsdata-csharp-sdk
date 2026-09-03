<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Projections — operations

Accessor: `client.SoccerV4Projections` · Source: `Api/SoccerV4Projections.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsDfsSlatesByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate1>`
- **Error**: `SdkException<SoccerV4ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate1` | `Models/DfsSlate1.cs` |
| `SoccerV4ProjectionsDfsSlatesByDateError` | `Errors/SoccerV4ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsPlayerDetailsByInjured(Format format, string competition, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player7>`
- **Error**: `SdkException<SoccerV4ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player7` | `Models/Player7.cs` |
| `SoccerV4ProjectionsPlayerDetailsByInjuredError` | `Errors/SoccerV4ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsProjectedPlayerGameStatsByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerGameProjection4>`
- **Error**: `SdkException<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerGameProjection4` | `Models/PlayerGameProjection4.cs` |
| `SoccerV4ProjectionsProjectedPlayerGameStatsByDateError` | `Errors/SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ProjectionsUpcomingDfsSlatesByCompetition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ProjectionsUpcomingDfsSlatesByCompetition(Format format, string competition, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate1>`
- **Error**: `SdkException<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate1` | `Models/DfsSlate1.cs` |
| `SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError` | `Errors/SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

