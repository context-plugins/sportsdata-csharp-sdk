<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Odds — operations

Accessor: `client.SoccerV4Odds` · Source: `src/SportsDataIo/Api/SoccerV4Odds.cs` · 28 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingEventsByDate(SoccerV4OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<BettingEventSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventSoccerApi>, SoccerV4OddsBettingEventsByDateError>> SoccerV4OddsBettingEventsByDateAsResult(SoccerV4OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventSoccerApi` | `src/SportsDataIo/Models/BettingEventSoccerApi.cs` |
| `SoccerV4OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingEventsBySeason(SoccerV4OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<BettingEventSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventSoccerApi>, SoccerV4OddsBettingEventsBySeasonError>> SoccerV4OddsBettingEventsBySeasonAsResult(SoccerV4OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventSoccerApi` | `src/SportsDataIo/Models/BettingEventSoccerApi.cs` |
| `SoccerV4OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingFuturesBySeason(SoccerV4OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<BettingEventSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventSoccerApi>, SoccerV4OddsBettingFuturesBySeasonError>> SoccerV4OddsBettingFuturesBySeasonAsResult(SoccerV4OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventSoccerApi` | `src/SportsDataIo/Models/BettingEventSoccerApi.cs` |
| `SoccerV4OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingFuturesBySeasonSportsbookGroup(SoccerV4OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventSoccerApi>, SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError>> SoccerV4OddsBettingFuturesBySeasonSportsbookGroupAsResult(SoccerV4OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventSoccerApi` | `src/SportsDataIo/Models/BettingEventSoccerApi.cs` |
| `SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarket(SoccerV4OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `MarketId`
- **Returns**: `BettingMarketSoccerApi`
- **Result**: `Task<ApiResult<BettingMarketSoccerApi, SoccerV4OddsBettingMarketError>> SoccerV4OddsBettingMarketAsResult(SoccerV4OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketSportsbookGroup(SoccerV4OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketSoccerApi`
- **Result**: `Task<ApiResult<BettingMarketSoccerApi, SoccerV4OddsBettingMarketSportsbookGroupError>> SoccerV4OddsBettingMarketSportsbookGroupAsResult(SoccerV4OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByEvent(SoccerV4OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `EventId`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByEventError>> SoccerV4OddsBettingMarketsByEventAsResult(SoccerV4OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByEventSportsbookGroup(SoccerV4OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `EventId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByEventSportsbookGroupError>> SoccerV4OddsBettingMarketsByEventSportsbookGroupAsResult(SoccerV4OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByGame(SoccerV4OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByGameError>> SoccerV4OddsBettingMarketsByGameAsResult(SoccerV4OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByGameSportsbookGroup(SoccerV4OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByGameSportsbookGroupError>> SoccerV4OddsBettingMarketsByGameSportsbookGroupAsResult(SoccerV4OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByMarketType(SoccerV4OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `EventId`, `MarketTypeId`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByMarketTypeError>> SoccerV4OddsBettingMarketsByMarketTypeAsResult(SoccerV4OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroup(SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError>> SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMetadata(SoccerV4OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionSoccerApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionSoccerApi, SoccerV4OddsBettingMetadataError>> SoccerV4OddsBettingMetadataAsResult(SoccerV4OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionSoccerApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionSoccerApi.cs` |
| `SoccerV4OddsBettingMetadataError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingPlayerPropsByGame(SoccerV4OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `GameId`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingPlayerPropsByGameError>> SoccerV4OddsBettingPlayerPropsByGameAsResult(SoccerV4OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingPlayerPropsByGameSportsbookGroup(SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `GameId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketSoccerApi>, SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError>> SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupAsResult(SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSoccerApi` | `src/SportsDataIo/Models/BettingMarketSoccerApi.cs` |
| `SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsByDate(SoccerV4OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsInGameOddsByDateError>> SoccerV4OddsInGameOddsByDateAsResult(SoccerV4OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsInGameOddsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsInGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsInGameOddsByDateError` | `src/SportsDataIo/Errors/SoccerV4OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsByDateSportsbookGroup(SoccerV4OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsInGameOddsByDateSportsbookGroupError>> SoccerV4OddsInGameOddsByDateSportsbookGroupAsResult(SoccerV4OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsInGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsInGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsInGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovement(SoccerV4OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsInGameOddsLineMovementError>> SoccerV4OddsInGameOddsLineMovementAsResult(SoccerV4OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/SoccerV4OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovementSportsbookGroup(SoccerV4OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsInGameOddsLineMovementSportsbookGroupError>> SoccerV4OddsInGameOddsLineMovementSportsbookGroupAsResult(SoccerV4OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroup(SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultSoccerApi>, SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultSoccerApi` | `src/SportsDataIo/Models/GameInfoResultSoccerApi.cs` |
| `SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPeriodGameOddsByDate(SoccerV4OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPeriodGameOddsByDateError>> SoccerV4OddsPeriodGameOddsByDateAsResult(SoccerV4OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPeriodGameOddsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPeriodGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPeriodGameOddsByDateError` | `src/SportsDataIo/Errors/SoccerV4OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPeriodGameOddsLineMovement(SoccerV4OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPeriodGameOddsLineMovementError>> SoccerV4OddsPeriodGameOddsLineMovementAsResult(SoccerV4OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/SoccerV4OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultSoccerApi>, SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultSoccerApi` | `src/SportsDataIo/Models/GameInfoResultSoccerApi.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameOddsByDate(SoccerV4OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPreGameOddsByDateError>> SoccerV4OddsPreGameOddsByDateAsResult(SoccerV4OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPreGameOddsByDateError` | `src/SportsDataIo/Errors/SoccerV4OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameOddsLineMovement(SoccerV4OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<GameInfoSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoSoccerApi>, SoccerV4OddsPreGameOddsLineMovementError>> SoccerV4OddsPreGameOddsLineMovementAsResult(SoccerV4OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoSoccerApi` | `src/SportsDataIo/Models/GameInfoSoccerApi.cs` |
| `SoccerV4OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/SoccerV4OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsSportsbooksByActive(SoccerV4OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookWnbaApi>, SoccerV4OddsSportsbooksByActiveError>> SoccerV4OddsSportsbooksByActiveAsResult(SoccerV4OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/SoccerV4Odds/SoccerV4OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookWnbaApi` | `src/SportsDataIo/Models/SportsbookWnbaApi.cs` |
| `SoccerV4OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/SoccerV4OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

