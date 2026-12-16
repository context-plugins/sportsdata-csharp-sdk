<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3Odds — operations

Accessor: `client.GolfV3Odds` · Source: `src/SportsDataIo/Api/GolfV3Odds.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingEventsByDate(GolfV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventGolfApi>, GolfV3OddsBettingEventsByDateError>> GolfV3OddsBettingEventsByDateAsResult(GolfV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventGolfApi` | `src/SportsDataIo/Models/BettingEventGolfApi.cs` |
| `GolfV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/GolfV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingEventsBySeason(GolfV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventGolfApi>, GolfV3OddsBettingEventsBySeasonError>> GolfV3OddsBettingEventsBySeasonAsResult(GolfV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventGolfApi` | `src/SportsDataIo/Models/BettingEventGolfApi.cs` |
| `GolfV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/GolfV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarket(GolfV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketGolfApi`
- **Result**: `Task<ApiResult<BettingMarketGolfApi, GolfV3OddsBettingMarketError>> GolfV3OddsBettingMarketAsResult(GolfV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketSportsbookGroup(GolfV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketGolfApi`
- **Result**: `Task<ApiResult<BettingMarketGolfApi, GolfV3OddsBettingMarketSportsbookGroupError>> GolfV3OddsBettingMarketSportsbookGroupAsResult(GolfV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByEvent(GolfV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByEventError>> GolfV3OddsBettingMarketsByEventAsResult(GolfV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByEventSportsbookGroup(GolfV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByEventSportsbookGroupError>> GolfV3OddsBettingMarketsByEventSportsbookGroupAsResult(GolfV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByMarketType(GolfV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByMarketTypeError>> GolfV3OddsBettingMarketsByMarketTypeAsResult(GolfV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByMarketTypeSportsbookGroup(GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByTournament(GolfV3OddsBettingMarketsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByTournamentError>> GolfV3OddsBettingMarketsByTournamentAsResult(GolfV3OddsBettingMarketsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByTournamentRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByTournamentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByTournamentError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByTournamentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByTournamentSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMarketsByTournamentSportsbookGroup(GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByTournamentSportsbookGroupError>> GolfV3OddsBettingMarketsByTournamentSportsbookGroupAsResult(GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMarketsByTournamentSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingMarketsByTournamentSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMarketsByTournamentSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingMetadata(GolfV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionGolfApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionGolfApi, GolfV3OddsBettingMetadataError>> GolfV3OddsBettingMetadataAsResult(GolfV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionGolfApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionGolfApi.cs` |
| `GolfV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/GolfV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup(GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError>> GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupAsResult(GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketGolfApi` | `src/SportsDataIo/Models/BettingMarketGolfApi.cs` |
| `GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsInPlayTournamentOdds(GolfV3OddsInPlayTournamentOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsError>> GolfV3OddsInPlayTournamentOddsAsResult(GolfV3OddsInPlayTournamentOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsInPlayTournamentOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsInPlayTournamentOddsRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsInPlayTournamentOddsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsError` | `src/SportsDataIo/Errors/GolfV3OddsInPlayTournamentOddsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsInPlayTournamentOddsLineMovement(GolfV3OddsInPlayTournamentOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsLineMovementError>> GolfV3OddsInPlayTournamentOddsLineMovementAsResult(GolfV3OddsInPlayTournamentOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsInPlayTournamentOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsInPlayTournamentOddsLineMovementRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsInPlayTournamentOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsLineMovementError` | `src/SportsDataIo/Errors/GolfV3OddsInPlayTournamentOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup(GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError>> GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupAsResult(GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsInPlayTournamentOddsSportsbookGroup(GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsSportsbookGroupError>> GolfV3OddsInPlayTournamentOddsSportsbookGroupAsResult(GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsInPlayTournamentOddsSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsInPlayTournamentOddsSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsSportsbooksByActive(GolfV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookGolfApi>, GolfV3OddsSportsbooksByActiveError>> GolfV3OddsSportsbooksByActiveAsResult(GolfV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookGolfApi` | `src/SportsDataIo/Models/SportsbookGolfApi.cs` |
| `GolfV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/GolfV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsTournamentOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsTournamentOdds(GolfV3OddsTournamentOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsError>> GolfV3OddsTournamentOddsAsResult(GolfV3OddsTournamentOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsTournamentOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsTournamentOddsRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsTournamentOddsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsError` | `src/SportsDataIo/Errors/GolfV3OddsTournamentOddsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsTournamentOddsLineMovement(GolfV3OddsTournamentOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsLineMovementError>> GolfV3OddsTournamentOddsLineMovementAsResult(GolfV3OddsTournamentOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsTournamentOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsTournamentOddsLineMovementRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsTournamentOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsLineMovementError` | `src/SportsDataIo/Errors/GolfV3OddsTournamentOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsTournamentOddsLineMovementSportsbookGroup(GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsLineMovementSportsbookGroupError>> GolfV3OddsTournamentOddsLineMovementSportsbookGroupAsResult(GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsTournamentOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsTournamentOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3OddsTournamentOddsSportsbookGroup(GolfV3OddsTournamentOddsSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`, `Sportsbookgroup`
- **Returns**: `TournamentOdds`
- **Result**: `Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsSportsbookGroupError>> GolfV3OddsTournamentOddsSportsbookGroupAsResult(GolfV3OddsTournamentOddsSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3OddsTournamentOddsSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3OddsTournamentOddsSportsbookGroupRequest` | `src/SportsDataIo/Requests/GolfV3Odds/GolfV3OddsTournamentOddsSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentOdds` | `src/SportsDataIo/Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsSportsbookGroupError` | `src/SportsDataIo/Errors/GolfV3OddsTournamentOddsSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

