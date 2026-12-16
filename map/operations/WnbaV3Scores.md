<!-- Generated file — do not edit; regenerated with the SDK. -->

# WnbaV3Scores — operations

Accessor: `client.WnbaV3Scores` · Source: `src/SportsDataIo/Api/WnbaV3Scores.cs` · 40 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### WnbaV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresAreGamesInProgress(WnbaV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Result**: `Task<ApiResult<bool, WnbaV3ScoresAreGamesInProgressError>> WnbaV3ScoresAreGamesInProgressAsResult(WnbaV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `WnbaV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/WnbaV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingEventsByDate(WnbaV3ScoresBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingEventsByDateError>> WnbaV3ScoresBettingEventsByDateAsResult(WnbaV3ScoresBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingEventsByDateRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventWnbaApi` | `src/SportsDataIo/Models/BettingEventWnbaApi.cs` |
| `WnbaV3ScoresBettingEventsByDateError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingEventsBySeason(WnbaV3ScoresBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingEventsBySeasonError>> WnbaV3ScoresBettingEventsBySeasonAsResult(WnbaV3ScoresBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventWnbaApi` | `src/SportsDataIo/Models/BettingEventWnbaApi.cs` |
| `WnbaV3ScoresBettingEventsBySeasonError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingFuturesBySeason(WnbaV3ScoresBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingFuturesBySeasonError>> WnbaV3ScoresBettingFuturesBySeasonAsResult(WnbaV3ScoresBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventWnbaApi` | `src/SportsDataIo/Models/BettingEventWnbaApi.cs` |
| `WnbaV3ScoresBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingFuturesBySeasonSportsbookGroup(WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError>> WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupAsResult(WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventWnbaApi` | `src/SportsDataIo/Models/BettingEventWnbaApi.cs` |
| `WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarket(WnbaV3ScoresBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketWnbaApi`
- **Result**: `Task<ApiResult<BettingMarketWnbaApi, WnbaV3ScoresBettingMarketError>> WnbaV3ScoresBettingMarketAsResult(WnbaV3ScoresBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketSportsbookGroup(WnbaV3ScoresBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketWnbaApi`
- **Result**: `Task<ApiResult<BettingMarketWnbaApi, WnbaV3ScoresBettingMarketSportsbookGroupError>> WnbaV3ScoresBettingMarketSportsbookGroupAsResult(WnbaV3ScoresBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByEvent(WnbaV3ScoresBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByEventError>> WnbaV3ScoresBettingMarketsByEventAsResult(WnbaV3ScoresBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByEventError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByEventSportsbookGroup(WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByEventSportsbookGroupError>> WnbaV3ScoresBettingMarketsByEventSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByGame(WnbaV3ScoresBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByGameError>> WnbaV3ScoresBettingMarketsByGameAsResult(WnbaV3ScoresBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByGameError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByGameSportsbookGroup(WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByGameSportsbookGroupError>> WnbaV3ScoresBettingMarketsByGameSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByMarketType(WnbaV3ScoresBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByMarketTypeError>> WnbaV3ScoresBettingMarketsByMarketTypeAsResult(WnbaV3ScoresBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup(WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError>> WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingMetadata(WnbaV3ScoresBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionWnbaApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionWnbaApi, WnbaV3ScoresBettingMetadataError>> WnbaV3ScoresBettingMetadataAsResult(WnbaV3ScoresBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingMetadataRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionWnbaApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionWnbaApi.cs` |
| `WnbaV3ScoresBettingMetadataError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingPlayerPropsByGame(WnbaV3ScoresBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingPlayerPropsByGameError>> WnbaV3ScoresBettingPlayerPropsByGameAsResult(WnbaV3ScoresBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroup(WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingMarketWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError>> WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupAsResult(WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketWnbaApi` | `src/SportsDataIo/Models/BettingMarketWnbaApi.cs` |
| `WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBoxScoreFinal(WnbaV3ScoresBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScoreWnbaApi`
- **Result**: `Task<ApiResult<BoxScoreWnbaApi, WnbaV3ScoresBoxScoreFinalError>> WnbaV3ScoresBoxScoreFinalAsResult(WnbaV3ScoresBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBoxScoreFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreWnbaApi` | `src/SportsDataIo/Models/BoxScoreWnbaApi.cs` |
| `WnbaV3ScoresBoxScoreFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBoxScoreLiveFinal(WnbaV3ScoresBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `BoxScoreWnbaApi`
- **Result**: `Task<ApiResult<BoxScoreWnbaApi, WnbaV3ScoresBoxScoreLiveFinalError>> WnbaV3ScoresBoxScoreLiveFinalAsResult(WnbaV3ScoresBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreWnbaApi` | `src/SportsDataIo/Models/BoxScoreWnbaApi.cs` |
| `WnbaV3ScoresBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBoxScoresByDateFinal(WnbaV3ScoresBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreWnbaApi>, WnbaV3ScoresBoxScoresByDateFinalError>> WnbaV3ScoresBoxScoresByDateFinalAsResult(WnbaV3ScoresBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreWnbaApi` | `src/SportsDataIo/Models/BoxScoreWnbaApi.cs` |
| `WnbaV3ScoresBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresBoxScoresByDateLiveFinal(WnbaV3ScoresBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BoxScoreWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreWnbaApi>, WnbaV3ScoresBoxScoresByDateLiveFinalError>> WnbaV3ScoresBoxScoresByDateLiveFinalAsResult(WnbaV3ScoresBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreWnbaApi` | `src/SportsDataIo/Models/BoxScoreWnbaApi.cs` |
| `WnbaV3ScoresBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresGamesBasicByDateFinal(WnbaV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicWnbaApi>, WnbaV3ScoresGamesBasicByDateFinalError>> WnbaV3ScoresGamesBasicByDateFinalAsResult(WnbaV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicWnbaApi` | `src/SportsDataIo/Models/ScoreBasicWnbaApi.cs` |
| `WnbaV3ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresGamesBasicByDateLiveFinal(WnbaV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicWnbaApi>, WnbaV3ScoresGamesBasicByDateLiveFinalError>> WnbaV3ScoresGamesBasicByDateLiveFinalAsResult(WnbaV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicWnbaApi` | `src/SportsDataIo/Models/ScoreBasicWnbaApi.cs` |
| `WnbaV3ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresGamesByDateFinal(WnbaV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresGamesByDateFinalError>> WnbaV3ScoresGamesByDateFinalAsResult(WnbaV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameWnbaApi` | `src/SportsDataIo/Models/GameWnbaApi.cs` |
| `WnbaV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresGamesByDateLiveFinal(WnbaV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresGamesByDateLiveFinalError>> WnbaV3ScoresGamesByDateLiveFinalAsResult(WnbaV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameWnbaApi` | `src/SportsDataIo/Models/GameWnbaApi.cs` |
| `WnbaV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPlayerDetailsByActive(WnbaV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerWnbaApi>, WnbaV3ScoresPlayerDetailsByActiveError>> WnbaV3ScoresPlayerDetailsByActiveAsResult(WnbaV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerWnbaApi` | `src/SportsDataIo/Models/PlayerWnbaApi.cs` |
| `WnbaV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/WnbaV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPlayerDetailsByTeam(WnbaV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerWnbaApi>, WnbaV3ScoresPlayerDetailsByTeamError>> WnbaV3ScoresPlayerDetailsByTeamAsResult(WnbaV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerWnbaApi` | `src/SportsDataIo/Models/PlayerWnbaApi.cs` |
| `WnbaV3ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/WnbaV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPlayerSeasonStats(WnbaV3ScoresPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonWnbaApi>, WnbaV3ScoresPlayerSeasonStatsError>> WnbaV3ScoresPlayerSeasonStatsAsResult(WnbaV3ScoresPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonWnbaApi` | `src/SportsDataIo/Models/PlayerSeasonWnbaApi.cs` |
| `WnbaV3ScoresPlayerSeasonStatsError` | `src/SportsDataIo/Errors/WnbaV3ScoresPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerSeasonStatsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPlayerSeasonStatsByTeam(WnbaV3ScoresPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<PlayerSeasonWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonWnbaApi>, WnbaV3ScoresPlayerSeasonStatsByTeamError>> WnbaV3ScoresPlayerSeasonStatsByTeamAsResult(WnbaV3ScoresPlayerSeasonStatsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPlayerSeasonStatsByTeamRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPlayerSeasonStatsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonWnbaApi` | `src/SportsDataIo/Models/PlayerSeasonWnbaApi.cs` |
| `WnbaV3ScoresPlayerSeasonStatsByTeamError` | `src/SportsDataIo/Errors/WnbaV3ScoresPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPreGameOddsByDate(WnbaV3ScoresPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoWnbaApi>, WnbaV3ScoresPreGameOddsByDateError>> WnbaV3ScoresPreGameOddsByDateAsResult(WnbaV3ScoresPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoWnbaApi` | `src/SportsDataIo/Models/GameInfoWnbaApi.cs` |
| `WnbaV3ScoresPreGameOddsByDateError` | `src/SportsDataIo/Errors/WnbaV3ScoresPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresPreGameOddsLineMovement(WnbaV3ScoresPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoWnbaApi>, WnbaV3ScoresPreGameOddsLineMovementError>> WnbaV3ScoresPreGameOddsLineMovementAsResult(WnbaV3ScoresPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoWnbaApi` | `src/SportsDataIo/Models/GameInfoWnbaApi.cs` |
| `WnbaV3ScoresPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/WnbaV3ScoresPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresSchedules(WnbaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<GameWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresSchedulesError>> WnbaV3ScoresSchedulesAsResult(WnbaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameWnbaApi` | `src/SportsDataIo/Models/GameWnbaApi.cs` |
| `WnbaV3ScoresSchedulesError` | `src/SportsDataIo/Errors/WnbaV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresSchedulesBasic(WnbaV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<SchedulesBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<SchedulesBasic>, WnbaV3ScoresSchedulesBasicError>> WnbaV3ScoresSchedulesBasicAsResult(WnbaV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SchedulesBasic` | `src/SportsDataIo/Models/SchedulesBasic.cs` |
| `WnbaV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/WnbaV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresSeasonCurrent(WnbaV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SeasonWnbaApi`
- **Result**: `Task<ApiResult<SeasonWnbaApi, WnbaV3ScoresSeasonCurrentError>> WnbaV3ScoresSeasonCurrentAsResult(WnbaV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeasonWnbaApi` | `src/SportsDataIo/Models/SeasonWnbaApi.cs` |
| `WnbaV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/WnbaV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresSportsbooksByActive(WnbaV3ScoresSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookWnbaApi>, WnbaV3ScoresSportsbooksByActiveError>> WnbaV3ScoresSportsbooksByActiveAsResult(WnbaV3ScoresSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookWnbaApi` | `src/SportsDataIo/Models/SportsbookWnbaApi.cs` |
| `WnbaV3ScoresSportsbooksByActiveError` | `src/SportsDataIo/Errors/WnbaV3ScoresSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresStadiums(WnbaV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<StadiumWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StadiumWnbaApi>, WnbaV3ScoresStadiumsError>> WnbaV3ScoresStadiumsAsResult(WnbaV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StadiumWnbaApi` | `src/SportsDataIo/Models/StadiumWnbaApi.cs` |
| `WnbaV3ScoresStadiumsError` | `src/SportsDataIo/Errors/WnbaV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresStandings(WnbaV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, WnbaV3ScoresStandingsError>> WnbaV3ScoresStandingsAsResult(WnbaV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresStandingsRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `WnbaV3ScoresStandingsError` | `src/SportsDataIo/Errors/WnbaV3ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresTeamGameStatsByDateFinal(WnbaV3ScoresTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameWnbaApi>, WnbaV3ScoresTeamGameStatsByDateFinalError>> WnbaV3ScoresTeamGameStatsByDateFinalAsResult(WnbaV3ScoresTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameWnbaApi` | `src/SportsDataIo/Models/TeamGameWnbaApi.cs` |
| `WnbaV3ScoresTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresTeamGameStatsByDateLiveFinal(WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameWnbaApi>, WnbaV3ScoresTeamGameStatsByDateLiveFinalError>> WnbaV3ScoresTeamGameStatsByDateLiveFinalAsResult(WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameWnbaApi` | `src/SportsDataIo/Models/TeamGameWnbaApi.cs` |
| `WnbaV3ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/WnbaV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresTeamProfilesAll(WnbaV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamWnbaApi>, WnbaV3ScoresTeamProfilesAllError>> WnbaV3ScoresTeamProfilesAllAsResult(WnbaV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamWnbaApi` | `src/SportsDataIo/Models/TeamWnbaApi.cs` |
| `WnbaV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/WnbaV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### WnbaV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `WnbaV3ScoresTeamSeasonStats(WnbaV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonWnbaApi>, WnbaV3ScoresTeamSeasonStatsError>> WnbaV3ScoresTeamSeasonStatsAsResult(WnbaV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<WnbaV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WnbaV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/WnbaV3Scores/WnbaV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonWnbaApi` | `src/SportsDataIo/Models/TeamSeasonWnbaApi.cs` |
| `WnbaV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/WnbaV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

