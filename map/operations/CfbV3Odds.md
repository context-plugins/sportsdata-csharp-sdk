<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Odds — operations

Accessor: `client.CfbV3Odds` · Source: `src/SportsDataIo/Api/CfbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingEventsByDate(CfbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCfbApi>, CfbV3OddsBettingEventsByDateError>> CfbV3OddsBettingEventsByDateAsResult(CfbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCfbApi` | `src/SportsDataIo/Models/BettingEventCfbApi.cs` |
| `CfbV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/CfbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingEventsBySeason(CfbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCfbApi>, CfbV3OddsBettingEventsBySeasonError>> CfbV3OddsBettingEventsBySeasonAsResult(CfbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCfbApi` | `src/SportsDataIo/Models/BettingEventCfbApi.cs` |
| `CfbV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/CfbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingFuturesBySeason(CfbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCfbApi>, CfbV3OddsBettingFuturesBySeasonError>> CfbV3OddsBettingFuturesBySeasonAsResult(CfbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCfbApi` | `src/SportsDataIo/Models/BettingEventCfbApi.cs` |
| `CfbV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/CfbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingFuturesBySeasonSportsbookGroup(CfbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventCfbApi>, CfbV3OddsBettingFuturesBySeasonSportsbookGroupError>> CfbV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(CfbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventCfbApi` | `src/SportsDataIo/Models/BettingEventCfbApi.cs` |
| `CfbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarket(CfbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketCfbApi`
- **Result**: `Task<ApiResult<BettingMarketCfbApi, CfbV3OddsBettingMarketError>> CfbV3OddsBettingMarketAsResult(CfbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketSportsbookGroup(CfbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketCfbApi`
- **Result**: `Task<ApiResult<BettingMarketCfbApi, CfbV3OddsBettingMarketSportsbookGroupError>> CfbV3OddsBettingMarketSportsbookGroupAsResult(CfbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByEvent(CfbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByEventError>> CfbV3OddsBettingMarketsByEventAsResult(CfbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByEventSportsbookGroup(CfbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByEventSportsbookGroupError>> CfbV3OddsBettingMarketsByEventSportsbookGroupAsResult(CfbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByGame(CfbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByGameError>> CfbV3OddsBettingMarketsByGameAsResult(CfbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByGameSportsbookGroup(CfbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByGameSportsbookGroupError>> CfbV3OddsBettingMarketsByGameSportsbookGroupAsResult(CfbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByMarketType(CfbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByMarketTypeError>> CfbV3OddsBettingMarketsByMarketTypeAsResult(CfbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMarketsByMarketTypeSportsbookGroup(CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingMetadata(CfbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionCfbApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionCfbApi, CfbV3OddsBettingMetadataError>> CfbV3OddsBettingMetadataAsResult(CfbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionCfbApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionCfbApi.cs` |
| `CfbV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/CfbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingPlayerPropsByGame(CfbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingPlayerPropsByGameError>> CfbV3OddsBettingPlayerPropsByGameAsResult(CfbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/CfbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingPlayerPropsByGameSportsbookGroup(CfbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketCfbApi>, CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError>> CfbV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(CfbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketCfbApi` | `src/SportsDataIo/Models/BettingMarketCfbApi.cs` |
| `CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingResultsByMarket(CfbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResultCfbApi`
- **Result**: `Task<ApiResult<BettingMarketResultCfbApi, CfbV3OddsBettingResultsByMarketError>> CfbV3OddsBettingResultsByMarketAsResult(CfbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultCfbApi` | `src/SportsDataIo/Models/BettingMarketResultCfbApi.cs` |
| `CfbV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/CfbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingResultsByMarketSportsbookGroup(CfbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketResultCfbApi`
- **Result**: `Task<ApiResult<BettingMarketResultCfbApi, CfbV3OddsBettingResultsByMarketSportsbookGroupError>> CfbV3OddsBettingResultsByMarketSportsbookGroupAsResult(CfbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultCfbApi` | `src/SportsDataIo/Models/BettingMarketResultCfbApi.cs` |
| `CfbV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingSplitsByBettingMarket(CfbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplitCfbApi`
- **Result**: `Task<ApiResult<BettingMarketSplitCfbApi, CfbV3OddsBettingSplitsByBettingMarketError>> CfbV3OddsBettingSplitsByBettingMarketAsResult(CfbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplitCfbApi` | `src/SportsDataIo/Models/BettingMarketSplitCfbApi.cs` |
| `CfbV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/CfbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingSplitsByGame(CfbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `GameBettingSplitCfbApi`
- **Result**: `Task<ApiResult<GameBettingSplitCfbApi, CfbV3OddsBettingSplitsByGameError>> CfbV3OddsBettingSplitsByGameAsResult(CfbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplitCfbApi` | `src/SportsDataIo/Models/GameBettingSplitCfbApi.cs` |
| `CfbV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/CfbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingTrendsByMatchup(CfbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrendsCfbApi`
- **Result**: `Task<ApiResult<MatchupTrendsCfbApi, CfbV3OddsBettingTrendsByMatchupError>> CfbV3OddsBettingTrendsByMatchupAsResult(CfbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrendsCfbApi` | `src/SportsDataIo/Models/MatchupTrendsCfbApi.cs` |
| `CfbV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/CfbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsBettingTrendsByTeam(CfbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrendsCfbApi`
- **Result**: `Task<ApiResult<TeamTrendsCfbApi, CfbV3OddsBettingTrendsByTeamError>> CfbV3OddsBettingTrendsByTeamAsResult(CfbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrendsCfbApi` | `src/SportsDataIo/Models/TeamTrendsCfbApi.cs` |
| `CfbV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/CfbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsInGameOddsByWeek(CfbV3OddsInGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsInGameOddsByWeekError>> CfbV3OddsInGameOddsByWeekAsResult(CfbV3OddsInGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsInGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsInGameOddsByWeekRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsInGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsInGameOddsByWeekError` | `src/SportsDataIo/Errors/CfbV3OddsInGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsInGameOddsByWeekSportsbookGroup(CfbV3OddsInGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsInGameOddsByWeekSportsbookGroupError>> CfbV3OddsInGameOddsByWeekSportsbookGroupAsResult(CfbV3OddsInGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsInGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsInGameOddsByWeekSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsInGameOddsByWeekSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsInGameOddsByWeekSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsInGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsInGameOddsLineMovement(CfbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsInGameOddsLineMovementError>> CfbV3OddsInGameOddsLineMovementAsResult(CfbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/CfbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsInGameOddsLineMovementSportsbookGroup(CfbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsInGameOddsLineMovementSportsbookGroupError>> CfbV3OddsInGameOddsLineMovementSportsbookGroupAsResult(CfbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultCfbApi>, CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultCfbApi` | `src/SportsDataIo/Models/GameInfoResultCfbApi.cs` |
| `CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPeriodGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPeriodGameOddsByWeek(CfbV3OddsPeriodGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPeriodGameOddsByWeekError>> CfbV3OddsPeriodGameOddsByWeekAsResult(CfbV3OddsPeriodGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPeriodGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPeriodGameOddsByWeekRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPeriodGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPeriodGameOddsByWeekError` | `src/SportsDataIo/Errors/CfbV3OddsPeriodGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPeriodGameOddsLineMovement(CfbV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPeriodGameOddsLineMovementError>> CfbV3OddsPeriodGameOddsLineMovementAsResult(CfbV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/CfbV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>> CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupAsResult(CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultCfbApi>, CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultCfbApi` | `src/SportsDataIo/Models/GameInfoResultCfbApi.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPreGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPreGameOddsByWeek(CfbV3OddsPreGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPreGameOddsByWeekError>> CfbV3OddsPreGameOddsByWeekAsResult(CfbV3OddsPreGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPreGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPreGameOddsByWeekRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPreGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPreGameOddsByWeekError` | `src/SportsDataIo/Errors/CfbV3OddsPreGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsPreGameOddsLineMovement(CfbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoCfbApi>, CfbV3OddsPreGameOddsLineMovementError>> CfbV3OddsPreGameOddsLineMovementAsResult(CfbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoCfbApi` | `src/SportsDataIo/Models/GameInfoCfbApi.cs` |
| `CfbV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/CfbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3OddsSportsbooksByActive(CfbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookCfbApi>, CfbV3OddsSportsbooksByActiveError>> CfbV3OddsSportsbooksByActiveAsResult(CfbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/CfbV3Odds/CfbV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookCfbApi` | `src/SportsDataIo/Models/SportsbookCfbApi.cs` |
| `CfbV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/CfbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

