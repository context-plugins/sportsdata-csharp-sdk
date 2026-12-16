<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Odds — operations

Accessor: `client.CbbV3Odds` · Source: `src/SportsDataIo/Api/CbbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3OddsAlternateMarketPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsAlternateMarketPreGameOddsByDate(CbbV3OddsAlternateMarketPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsAlternateMarketPreGameOddsByDateError>> CbbV3OddsAlternateMarketPreGameOddsByDateAsResult(CbbV3OddsAlternateMarketPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsAlternateMarketPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsAlternateMarketPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsAlternateMarketPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsAlternateMarketPreGameOddsByDateError` | `src/SportsDataIo/Errors/CbbV3OddsAlternateMarketPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsAlternateMarketPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsAlternateMarketPreGameOddsLineMovement(CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsAlternateMarketPreGameOddsLineMovementError>> CbbV3OddsAlternateMarketPreGameOddsLineMovementAsResult(CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsAlternateMarketPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsAlternateMarketPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/CbbV3OddsAlternateMarketPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingEventsByDate(CbbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingEventsByDateError>> CbbV3OddsBettingEventsByDateAsResult(CbbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCbbApi` | `src/SportsDataIo/Models/BettingEventCbbApi.cs` |
| `CbbV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/CbbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingEventsBySeason(CbbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingEventsBySeasonError>> CbbV3OddsBettingEventsBySeasonAsResult(CbbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCbbApi` | `src/SportsDataIo/Models/BettingEventCbbApi.cs` |
| `CbbV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/CbbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingFuturesBySeason(CbbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingFuturesBySeasonError>> CbbV3OddsBettingFuturesBySeasonAsResult(CbbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCbbApi` | `src/SportsDataIo/Models/BettingEventCbbApi.cs` |
| `CbbV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/CbbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingFuturesBySeasonSportsbookGroup(CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingFuturesBySeasonSportsbookGroupError>> CbbV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCbbApi` | `src/SportsDataIo/Models/BettingEventCbbApi.cs` |
| `CbbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarket(CbbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketCbbApi`
- **Result**: `Task<ApiResult<BettingMarketCbbApi, CbbV3OddsBettingMarketError>> CbbV3OddsBettingMarketAsResult(CbbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketSportsbookGroup(CbbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketCbbApi`
- **Result**: `Task<ApiResult<BettingMarketCbbApi, CbbV3OddsBettingMarketSportsbookGroupError>> CbbV3OddsBettingMarketSportsbookGroupAsResult(CbbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByEvent(CbbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByEventError>> CbbV3OddsBettingMarketsByEventAsResult(CbbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByEventSportsbookGroup(CbbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByEventSportsbookGroupError>> CbbV3OddsBettingMarketsByEventSportsbookGroupAsResult(CbbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByGame(CbbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByGameError>> CbbV3OddsBettingMarketsByGameAsResult(CbbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByGameSportsbookGroup(CbbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByGameSportsbookGroupError>> CbbV3OddsBettingMarketsByGameSportsbookGroupAsResult(CbbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByMarketType(CbbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByMarketTypeError>> CbbV3OddsBettingMarketsByMarketTypeAsResult(CbbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByMarketTypeSportsbookGroup(CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMetadata(CbbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionCbbApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionCbbApi, CbbV3OddsBettingMetadataError>> CbbV3OddsBettingMetadataAsResult(CbbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionCbbApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionCbbApi.cs` |
| `CbbV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/CbbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingPlayerPropsByGame(CbbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingPlayerPropsByGameError>> CbbV3OddsBettingPlayerPropsByGameAsResult(CbbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/CbbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingPlayerPropsByGameSportsbookGroup(CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError>> CbbV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCbbApi` | `src/SportsDataIo/Models/BettingMarketCbbApi.cs` |
| `CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingResultsByMarket(CbbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResultCbbApi`
- **Result**: `Task<ApiResult<BettingMarketResultCbbApi, CbbV3OddsBettingResultsByMarketError>> CbbV3OddsBettingResultsByMarketAsResult(CbbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultCbbApi` | `src/SportsDataIo/Models/BettingMarketResultCbbApi.cs` |
| `CbbV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/CbbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingResultsByMarketSportsbookGroup(CbbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketResultCbbApi`
- **Result**: `Task<ApiResult<BettingMarketResultCbbApi, CbbV3OddsBettingResultsByMarketSportsbookGroupError>> CbbV3OddsBettingResultsByMarketSportsbookGroupAsResult(CbbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultCbbApi` | `src/SportsDataIo/Models/BettingMarketResultCbbApi.cs` |
| `CbbV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingSplitsByBettingMarket(CbbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplitCbbApi`
- **Result**: `Task<ApiResult<BettingMarketSplitCbbApi, CbbV3OddsBettingSplitsByBettingMarketError>> CbbV3OddsBettingSplitsByBettingMarketAsResult(CbbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplitCbbApi` | `src/SportsDataIo/Models/BettingMarketSplitCbbApi.cs` |
| `CbbV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/CbbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingSplitsByGame(CbbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `GameBettingSplitCbbApi`
- **Result**: `Task<ApiResult<GameBettingSplitCbbApi, CbbV3OddsBettingSplitsByGameError>> CbbV3OddsBettingSplitsByGameAsResult(CbbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplitCbbApi` | `src/SportsDataIo/Models/GameBettingSplitCbbApi.cs` |
| `CbbV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/CbbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingTrendsByMatchup(CbbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrendsCbbApi`
- **Result**: `Task<ApiResult<MatchupTrendsCbbApi, CbbV3OddsBettingTrendsByMatchupError>> CbbV3OddsBettingTrendsByMatchupAsResult(CbbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrendsCbbApi` | `src/SportsDataIo/Models/MatchupTrendsCbbApi.cs` |
| `CbbV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/CbbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingTrendsByTeam(CbbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrendsCbbApi`
- **Result**: `Task<ApiResult<TeamTrendsCbbApi, CbbV3OddsBettingTrendsByTeamError>> CbbV3OddsBettingTrendsByTeamAsResult(CbbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrendsCbbApi` | `src/SportsDataIo/Models/TeamTrendsCbbApi.cs` |
| `CbbV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/CbbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsByDate(CbbV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsByDateError>> CbbV3OddsInGameOddsByDateAsResult(CbbV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsInGameOddsByDateRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsInGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsInGameOddsByDateError` | `src/SportsDataIo/Errors/CbbV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsByDateSportsbookGroup(CbbV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsByDateSportsbookGroupError>> CbbV3OddsInGameOddsByDateSportsbookGroupAsResult(CbbV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsInGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsInGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsInGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovement(CbbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsLineMovementError>> CbbV3OddsInGameOddsLineMovementAsResult(CbbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/CbbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovementSportsbookGroup(CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsLineMovementSportsbookGroupError>> CbbV3OddsInGameOddsLineMovementSportsbookGroupAsResult(CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultCbbApi>, CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultCbbApi` | `src/SportsDataIo/Models/GameInfoResultCbbApi.cs` |
| `CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultCbbApi` | `src/SportsDataIo/Models/GameInfoResultCbbApi.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameOddsByDate(CbbV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameOddsByDateError>> CbbV3OddsPreGameOddsByDateAsResult(CbbV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsPreGameOddsByDateError` | `src/SportsDataIo/Errors/CbbV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameOddsLineMovement(CbbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameOddsLineMovementError>> CbbV3OddsPreGameOddsLineMovementAsResult(CbbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCbbApi` | `src/SportsDataIo/Models/GameInfoCbbApi.cs` |
| `CbbV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/CbbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsSportsbooksByActive(CbbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookCbbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookCbbApi>, CbbV3OddsSportsbooksByActiveError>> CbbV3OddsSportsbooksByActiveAsResult(CbbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CbbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/CbbV3Odds/CbbV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookCbbApi` | `src/SportsDataIo/Models/SportsbookCbbApi.cs` |
| `CbbV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/CbbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

