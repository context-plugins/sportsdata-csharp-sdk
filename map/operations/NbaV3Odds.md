<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Odds — operations

Accessor: `client.NbaV3Odds` · Source: `src/SportsDataIo/Api/NbaV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingEventsByDate(NbaV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNbaApi>, NbaV3OddsBettingEventsByDateError>> NbaV3OddsBettingEventsByDateAsResult(NbaV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNbaApi` | `src/SportsDataIo/Models/BettingEventNbaApi.cs` |
| `NbaV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/NbaV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingEventsBySeason(NbaV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNbaApi>, NbaV3OddsBettingEventsBySeasonError>> NbaV3OddsBettingEventsBySeasonAsResult(NbaV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNbaApi` | `src/SportsDataIo/Models/BettingEventNbaApi.cs` |
| `NbaV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/NbaV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingFuturesBySeason(NbaV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNbaApi>, NbaV3OddsBettingFuturesBySeasonError>> NbaV3OddsBettingFuturesBySeasonAsResult(NbaV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNbaApi` | `src/SportsDataIo/Models/BettingEventNbaApi.cs` |
| `NbaV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/NbaV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingFuturesBySeasonSportsbookGroup(NbaV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNbaApi>, NbaV3OddsBettingFuturesBySeasonSportsbookGroupError>> NbaV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(NbaV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNbaApi` | `src/SportsDataIo/Models/BettingEventNbaApi.cs` |
| `NbaV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarket(NbaV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketNbaApi`
- **Result**: `Task<ApiResult<BettingMarketNbaApi, NbaV3OddsBettingMarketError>> NbaV3OddsBettingMarketAsResult(NbaV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketSportsbookGroup(NbaV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketNbaApi`
- **Result**: `Task<ApiResult<BettingMarketNbaApi, NbaV3OddsBettingMarketSportsbookGroupError>> NbaV3OddsBettingMarketSportsbookGroupAsResult(NbaV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByEvent(NbaV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByEventError>> NbaV3OddsBettingMarketsByEventAsResult(NbaV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByEventSportsbookGroup(NbaV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByEventSportsbookGroupError>> NbaV3OddsBettingMarketsByEventSportsbookGroupAsResult(NbaV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByGame(NbaV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByGameError>> NbaV3OddsBettingMarketsByGameAsResult(NbaV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByGameSportsbookGroup(NbaV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByGameSportsbookGroupError>> NbaV3OddsBettingMarketsByGameSportsbookGroupAsResult(NbaV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByMarketType(NbaV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByMarketTypeError>> NbaV3OddsBettingMarketsByMarketTypeAsResult(NbaV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMarketsByMarketTypeSportsbookGroup(NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingMetadata(NbaV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionNbaApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionNbaApi, NbaV3OddsBettingMetadataError>> NbaV3OddsBettingMetadataAsResult(NbaV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionNbaApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionNbaApi.cs` |
| `NbaV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/NbaV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingPlayerPropsByGame(NbaV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingPlayerPropsByGameError>> NbaV3OddsBettingPlayerPropsByGameAsResult(NbaV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/NbaV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingPlayerPropsByGameSportsbookGroup(NbaV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNbaApi>, NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError>> NbaV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(NbaV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNbaApi` | `src/SportsDataIo/Models/BettingMarketNbaApi.cs` |
| `NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingResultsByMarket(NbaV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResultNbaApi`
- **Result**: `Task<ApiResult<BettingMarketResultNbaApi, NbaV3OddsBettingResultsByMarketError>> NbaV3OddsBettingResultsByMarketAsResult(NbaV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultNbaApi` | `src/SportsDataIo/Models/BettingMarketResultNbaApi.cs` |
| `NbaV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/NbaV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingResultsByMarketSportsbookGroup(NbaV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketResultNbaApi`
- **Result**: `Task<ApiResult<BettingMarketResultNbaApi, NbaV3OddsBettingResultsByMarketSportsbookGroupError>> NbaV3OddsBettingResultsByMarketSportsbookGroupAsResult(NbaV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultNbaApi` | `src/SportsDataIo/Models/BettingMarketResultNbaApi.cs` |
| `NbaV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingSplitsByBettingMarket(NbaV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplitNbaApi`
- **Result**: `Task<ApiResult<BettingMarketSplitNbaApi, NbaV3OddsBettingSplitsByBettingMarketError>> NbaV3OddsBettingSplitsByBettingMarketAsResult(NbaV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplitNbaApi` | `src/SportsDataIo/Models/BettingMarketSplitNbaApi.cs` |
| `NbaV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/NbaV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingSplitsByGame(NbaV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `GameBettingSplitNbaApi`
- **Result**: `Task<ApiResult<GameBettingSplitNbaApi, NbaV3OddsBettingSplitsByGameError>> NbaV3OddsBettingSplitsByGameAsResult(NbaV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplitNbaApi` | `src/SportsDataIo/Models/GameBettingSplitNbaApi.cs` |
| `NbaV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/NbaV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingTrendsByMatchup(NbaV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrendsNbaApi`
- **Result**: `Task<ApiResult<MatchupTrendsNbaApi, NbaV3OddsBettingTrendsByMatchupError>> NbaV3OddsBettingTrendsByMatchupAsResult(NbaV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrendsNbaApi` | `src/SportsDataIo/Models/MatchupTrendsNbaApi.cs` |
| `NbaV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/NbaV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsBettingTrendsByTeam(NbaV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrendsNbaApi`
- **Result**: `Task<ApiResult<TeamTrendsNbaApi, NbaV3OddsBettingTrendsByTeamError>> NbaV3OddsBettingTrendsByTeamAsResult(NbaV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrendsNbaApi` | `src/SportsDataIo/Models/TeamTrendsNbaApi.cs` |
| `NbaV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/NbaV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsInGameOddsByDate(NbaV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsInGameOddsByDateError>> NbaV3OddsInGameOddsByDateAsResult(NbaV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsInGameOddsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsInGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsInGameOddsByDateError` | `src/SportsDataIo/Errors/NbaV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsInGameOddsByDateSportsbookGroup(NbaV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsInGameOddsByDateSportsbookGroupError>> NbaV3OddsInGameOddsByDateSportsbookGroupAsResult(NbaV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsInGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsInGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsInGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsInGameOddsLineMovement(NbaV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsInGameOddsLineMovementError>> NbaV3OddsInGameOddsLineMovementAsResult(NbaV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/NbaV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsInGameOddsLineMovementSportsbookGroup(NbaV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsInGameOddsLineMovementSportsbookGroupError>> NbaV3OddsInGameOddsLineMovementSportsbookGroupAsResult(NbaV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultNbaApi>, NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultNbaApi` | `src/SportsDataIo/Models/GameInfoResultNbaApi.cs` |
| `NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPeriodGameOddsByDate(NbaV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPeriodGameOddsByDateError>> NbaV3OddsPeriodGameOddsByDateAsResult(NbaV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPeriodGameOddsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPeriodGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPeriodGameOddsByDateError` | `src/SportsDataIo/Errors/NbaV3OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPeriodGameOddsLineMovement(NbaV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPeriodGameOddsLineMovementError>> NbaV3OddsPeriodGameOddsLineMovementAsResult(NbaV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/NbaV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultNbaApi>, NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultNbaApi` | `src/SportsDataIo/Models/GameInfoResultNbaApi.cs` |
| `NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NbaV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPreGameOddsByDate(NbaV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPreGameOddsByDateError>> NbaV3OddsPreGameOddsByDateAsResult(NbaV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPreGameOddsByDateError` | `src/SportsDataIo/Errors/NbaV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsPreGameOddsLineMovement(NbaV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNbaApi>, NbaV3OddsPreGameOddsLineMovementError>> NbaV3OddsPreGameOddsLineMovementAsResult(NbaV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNbaApi` | `src/SportsDataIo/Models/GameInfoNbaApi.cs` |
| `NbaV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/NbaV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3OddsSportsbooksByActive(NbaV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookNbaApi>, NbaV3OddsSportsbooksByActiveError>> NbaV3OddsSportsbooksByActiveAsResult(NbaV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/NbaV3Odds/NbaV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookNbaApi` | `src/SportsDataIo/Models/SportsbookNbaApi.cs` |
| `NbaV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/NbaV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

