<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Odds — operations

Accessor: `client.NflV3Odds` · Source: `src/SportsDataIo/Api/NflV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingEventsByDate(NflV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingEventsByDateError>> NflV3OddsBettingEventsByDateAsResult(NflV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent` | `src/SportsDataIo/Models/BettingEvent.cs` |
| `NflV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/NflV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingEventsBySeason(NflV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingEventsBySeasonError>> NflV3OddsBettingEventsBySeasonAsResult(NflV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent` | `src/SportsDataIo/Models/BettingEvent.cs` |
| `NflV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/NflV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingFuturesBySeason(NflV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingFuturesBySeasonError>> NflV3OddsBettingFuturesBySeasonAsResult(NflV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent` | `src/SportsDataIo/Models/BettingEvent.cs` |
| `NflV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/NflV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingFuturesBySeasonSportsbookGroup(NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingFuturesBySeasonSportsbookGroupError>> NflV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent` | `src/SportsDataIo/Models/BettingEvent.cs` |
| `NflV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarket(NflV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarket`
- **Result**: `Task<ApiResult<BettingMarket, NflV3OddsBettingMarketError>> NflV3OddsBettingMarketAsResult(NflV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketSportsbookGroup(NflV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarket`
- **Result**: `Task<ApiResult<BettingMarket, NflV3OddsBettingMarketSportsbookGroupError>> NflV3OddsBettingMarketSportsbookGroupAsResult(NflV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByEvent(NflV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByEventError>> NflV3OddsBettingMarketsByEventAsResult(NflV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByEventSportsbookGroup(NflV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByEventSportsbookGroupError>> NflV3OddsBettingMarketsByEventSportsbookGroupAsResult(NflV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByGame(NflV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByGameError>> NflV3OddsBettingMarketsByGameAsResult(NflV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByGameSportsbookGroup(NflV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByGameSportsbookGroupError>> NflV3OddsBettingMarketsByGameSportsbookGroupAsResult(NflV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByMarketType(NflV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByMarketTypeError>> NflV3OddsBettingMarketsByMarketTypeAsResult(NflV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByMarketTypeSportsbookGroup(NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> NflV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMetadata(NflV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollection, NflV3OddsBettingMetadataError>> NflV3OddsBettingMetadataAsResult(NflV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `src/SportsDataIo/Models/BettingEntityMetadataCollection.cs` |
| `NflV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/NflV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingPlayerPropsByGame(NflV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingPlayerPropsByGameError>> NflV3OddsBettingPlayerPropsByGameAsResult(NflV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/NflV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingPlayerPropsByGameSportsbookGroup(NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingPlayerPropsByGameSportsbookGroupError>> NflV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket` | `src/SportsDataIo/Models/BettingMarket.cs` |
| `NflV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingResultsByMarket(NflV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResult`
- **Result**: `Task<ApiResult<BettingMarketResult, NflV3OddsBettingResultsByMarketError>> NflV3OddsBettingResultsByMarketAsResult(NflV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResult` | `src/SportsDataIo/Models/BettingMarketResult.cs` |
| `NflV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/NflV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingResultsByMarketSportsbookGroup(NflV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketResult`
- **Result**: `Task<ApiResult<BettingMarketResult, NflV3OddsBettingResultsByMarketSportsbookGroupError>> NflV3OddsBettingResultsByMarketSportsbookGroupAsResult(NflV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResult` | `src/SportsDataIo/Models/BettingMarketResult.cs` |
| `NflV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingSplitsByBettingMarket(NflV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplit`
- **Result**: `Task<ApiResult<BettingMarketSplit, NflV3OddsBettingSplitsByBettingMarketError>> NflV3OddsBettingSplitsByBettingMarketAsResult(NflV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplit` | `src/SportsDataIo/Models/BettingMarketSplit.cs` |
| `NflV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/NflV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingSplitsByGame(NflV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScoreId`
- **Returns**: `GameBettingSplit`
- **Result**: `Task<ApiResult<GameBettingSplit, NflV3OddsBettingSplitsByGameError>> NflV3OddsBettingSplitsByGameAsResult(NflV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplit` | `src/SportsDataIo/Models/GameBettingSplit.cs` |
| `NflV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/NflV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingTrendsByMatchup(NflV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrends`
- **Result**: `Task<ApiResult<MatchupTrends, NflV3OddsBettingTrendsByMatchupError>> NflV3OddsBettingTrendsByMatchupAsResult(NflV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrends` | `src/SportsDataIo/Models/MatchupTrends.cs` |
| `NflV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/NflV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingTrendsByTeam(NflV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrends`
- **Result**: `Task<ApiResult<TeamTrends, NflV3OddsBettingTrendsByTeamError>> NflV3OddsBettingTrendsByTeamAsResult(NflV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrends` | `src/SportsDataIo/Models/TeamTrends.cs` |
| `NflV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/NflV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsInGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsByWeek(NflV3OddsInGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsByWeekError>> NflV3OddsInGameOddsByWeekAsResult(NflV3OddsInGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsInGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsInGameOddsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsInGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsInGameOddsByWeekError` | `src/SportsDataIo/Errors/NflV3OddsInGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsInGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsByWeekSportsbookGroup(NflV3OddsInGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsByWeekSportsbookGroupError>> NflV3OddsInGameOddsByWeekSportsbookGroupAsResult(NflV3OddsInGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsInGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsInGameOddsByWeekSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsInGameOddsByWeekSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsInGameOddsByWeekSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsInGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovement(NflV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsLineMovementError>> NflV3OddsInGameOddsLineMovementAsResult(NflV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/NflV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovementSportsbookGroup(NflV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsLineMovementSportsbookGroupError>> NflV3OddsInGameOddsLineMovementSportsbookGroupAsResult(NflV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResult>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResult>, NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResult` | `src/SportsDataIo/Models/GameInfoResult.cs` |
| `NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPeriodGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPeriodGameOddsByWeek(NflV3OddsPeriodGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPeriodGameOddsByWeekError>> NflV3OddsPeriodGameOddsByWeekAsResult(NflV3OddsPeriodGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPeriodGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPeriodGameOddsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPeriodGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPeriodGameOddsByWeekError` | `src/SportsDataIo/Errors/NflV3OddsPeriodGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPeriodGameOddsLineMovement(NflV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPeriodGameOddsLineMovementError>> NflV3OddsPeriodGameOddsLineMovementAsResult(NflV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/NflV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResult>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResult>, NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResult` | `src/SportsDataIo/Models/GameInfoResult.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPreGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameOddsByWeek(NflV3OddsPreGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameOddsByWeekError>> NflV3OddsPreGameOddsByWeekAsResult(NflV3OddsPreGameOddsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPreGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPreGameOddsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPreGameOddsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPreGameOddsByWeekError` | `src/SportsDataIo/Errors/NflV3OddsPreGameOddsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameOddsLineMovement(NflV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Scoreid`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameOddsLineMovementError>> NflV3OddsPreGameOddsLineMovementAsResult(NflV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfo` | `src/SportsDataIo/Models/GameInfo.cs` |
| `NflV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/NflV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3OddsSportsbooksActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsSportsbooksActive(NflV3OddsSportsbooksActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Result**: `Task<ApiResult<IReadOnlyList<Sportsbook>, NflV3OddsSportsbooksActiveError>> NflV3OddsSportsbooksActiveAsResult(NflV3OddsSportsbooksActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3OddsSportsbooksActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3OddsSportsbooksActiveRequest` | `src/SportsDataIo/Requests/NflV3Odds/NflV3OddsSportsbooksActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Sportsbook` | `src/SportsDataIo/Models/Sportsbook.cs` |
| `NflV3OddsSportsbooksActiveError` | `src/SportsDataIo/Errors/NflV3OddsSportsbooksActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

