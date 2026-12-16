<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Odds — operations

Accessor: `client.NhlV3Odds` · Source: `src/SportsDataIo/Api/NhlV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingEventsByDate(NhlV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNhlApi>, NhlV3OddsBettingEventsByDateError>> NhlV3OddsBettingEventsByDateAsResult(NhlV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNhlApi` | `src/SportsDataIo/Models/BettingEventNhlApi.cs` |
| `NhlV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/NhlV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingEventsBySeason(NhlV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNhlApi>, NhlV3OddsBettingEventsBySeasonError>> NhlV3OddsBettingEventsBySeasonAsResult(NhlV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNhlApi` | `src/SportsDataIo/Models/BettingEventNhlApi.cs` |
| `NhlV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/NhlV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingFuturesBySeason(NhlV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNhlApi>, NhlV3OddsBettingFuturesBySeasonError>> NhlV3OddsBettingFuturesBySeasonAsResult(NhlV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNhlApi` | `src/SportsDataIo/Models/BettingEventNhlApi.cs` |
| `NhlV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/NhlV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingFuturesBySeasonSportsbookGroup(NhlV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<BettingEventNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNhlApi>, NhlV3OddsBettingFuturesBySeasonSportsbookGroupError>> NhlV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(NhlV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNhlApi` | `src/SportsDataIo/Models/BettingEventNhlApi.cs` |
| `NhlV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarket(NhlV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketNhlApi`
- **Result**: `Task<ApiResult<BettingMarketNhlApi, NhlV3OddsBettingMarketError>> NhlV3OddsBettingMarketAsResult(NhlV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketSportsbookGroup(NhlV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketNhlApi`
- **Result**: `Task<ApiResult<BettingMarketNhlApi, NhlV3OddsBettingMarketSportsbookGroupError>> NhlV3OddsBettingMarketSportsbookGroupAsResult(NhlV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByEvent(NhlV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByEventError>> NhlV3OddsBettingMarketsByEventAsResult(NhlV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByEventSportsbookGroup(NhlV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByEventSportsbookGroupError>> NhlV3OddsBettingMarketsByEventSportsbookGroupAsResult(NhlV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByGame(NhlV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByGameError>> NhlV3OddsBettingMarketsByGameAsResult(NhlV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByGameSportsbookGroup(NhlV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByGameSportsbookGroupError>> NhlV3OddsBettingMarketsByGameSportsbookGroupAsResult(NhlV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByMarketType(NhlV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByMarketTypeError>> NhlV3OddsBettingMarketsByMarketTypeAsResult(NhlV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMarketsByMarketTypeSportsbookGroup(NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingMetadata(NhlV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionNhlApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionNhlApi, NhlV3OddsBettingMetadataError>> NhlV3OddsBettingMetadataAsResult(NhlV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionNhlApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionNhlApi.cs` |
| `NhlV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/NhlV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingPlayerPropsByGame(NhlV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingPlayerPropsByGameError>> NhlV3OddsBettingPlayerPropsByGameAsResult(NhlV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/NhlV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingPlayerPropsByGameSportsbookGroup(NhlV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `Sportsbookgroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNhlApi>, NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError>> NhlV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(NhlV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNhlApi` | `src/SportsDataIo/Models/BettingMarketNhlApi.cs` |
| `NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingResultsByMarket(NhlV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResultNhlApi`
- **Result**: `Task<ApiResult<BettingMarketResultNhlApi, NhlV3OddsBettingResultsByMarketError>> NhlV3OddsBettingResultsByMarketAsResult(NhlV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultNhlApi` | `src/SportsDataIo/Models/BettingMarketResultNhlApi.cs` |
| `NhlV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/NhlV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingResultsByMarketSportsbookGroup(NhlV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `Sportsbookgroup`
- **Returns**: `BettingMarketResultNhlApi`
- **Result**: `Task<ApiResult<BettingMarketResultNhlApi, NhlV3OddsBettingResultsByMarketSportsbookGroupError>> NhlV3OddsBettingResultsByMarketSportsbookGroupAsResult(NhlV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultNhlApi` | `src/SportsDataIo/Models/BettingMarketResultNhlApi.cs` |
| `NhlV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingSplitsByBettingMarket(NhlV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplitNhlApi`
- **Result**: `Task<ApiResult<BettingMarketSplitNhlApi, NhlV3OddsBettingSplitsByBettingMarketError>> NhlV3OddsBettingSplitsByBettingMarketAsResult(NhlV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplitNhlApi` | `src/SportsDataIo/Models/BettingMarketSplitNhlApi.cs` |
| `NhlV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/NhlV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingSplitsByGame(NhlV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `GameBettingSplitNhlApi`
- **Result**: `Task<ApiResult<GameBettingSplitNhlApi, NhlV3OddsBettingSplitsByGameError>> NhlV3OddsBettingSplitsByGameAsResult(NhlV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplitNhlApi` | `src/SportsDataIo/Models/GameBettingSplitNhlApi.cs` |
| `NhlV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/NhlV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingTrendsByMatchup(NhlV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrendsNhlApi`
- **Result**: `Task<ApiResult<MatchupTrendsNhlApi, NhlV3OddsBettingTrendsByMatchupError>> NhlV3OddsBettingTrendsByMatchupAsResult(NhlV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrendsNhlApi` | `src/SportsDataIo/Models/MatchupTrendsNhlApi.cs` |
| `NhlV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/NhlV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsBettingTrendsByTeam(NhlV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrendsNhlApi`
- **Result**: `Task<ApiResult<TeamTrendsNhlApi, NhlV3OddsBettingTrendsByTeamError>> NhlV3OddsBettingTrendsByTeamAsResult(NhlV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrendsNhlApi` | `src/SportsDataIo/Models/TeamTrendsNhlApi.cs` |
| `NhlV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/NhlV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsInGameOddsByDate(NhlV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsInGameOddsByDateError>> NhlV3OddsInGameOddsByDateAsResult(NhlV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsInGameOddsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsInGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsInGameOddsByDateError` | `src/SportsDataIo/Errors/NhlV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsInGameOddsByDateSportsbookGroup(NhlV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsInGameOddsByDateSportsbookGroupError>> NhlV3OddsInGameOddsByDateSportsbookGroupAsResult(NhlV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsInGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsInGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsInGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsInGameOddsLineMovement(NhlV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsInGameOddsLineMovementError>> NhlV3OddsInGameOddsLineMovementAsResult(NhlV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/NhlV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsInGameOddsLineMovementSportsbookGroup(NhlV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsInGameOddsLineMovementSportsbookGroupError>> NhlV3OddsInGameOddsLineMovementSportsbookGroupAsResult(NhlV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultNhlApi>, NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultNhlApi` | `src/SportsDataIo/Models/GameInfoResultNhlApi.cs` |
| `NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPeriodGameOddsByDate(NhlV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPeriodGameOddsByDateError>> NhlV3OddsPeriodGameOddsByDateAsResult(NhlV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPeriodGameOddsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPeriodGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPeriodGameOddsByDateError` | `src/SportsDataIo/Errors/NhlV3OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPeriodGameOddsLineMovement(NhlV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPeriodGameOddsLineMovementError>> NhlV3OddsPeriodGameOddsLineMovementAsResult(NhlV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/NhlV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `Sportsbookgroup`
- **Returns**: `IReadOnlyList<GameInfoResultNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultNhlApi>, NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultNhlApi` | `src/SportsDataIo/Models/GameInfoResultNhlApi.cs` |
| `NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPreGameOddsByDate(NhlV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPreGameOddsByDateError>> NhlV3OddsPreGameOddsByDateAsResult(NhlV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPreGameOddsByDateError` | `src/SportsDataIo/Errors/NhlV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsPreGameOddsLineMovement(NhlV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoNhlApi>, NhlV3OddsPreGameOddsLineMovementError>> NhlV3OddsPreGameOddsLineMovementAsResult(NhlV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoNhlApi` | `src/SportsDataIo/Models/GameInfoNhlApi.cs` |
| `NhlV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/NhlV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3OddsSportsbooksByActive(NhlV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookNhlApi>, NhlV3OddsSportsbooksByActiveError>> NhlV3OddsSportsbooksByActiveAsResult(NhlV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/NhlV3Odds/NhlV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookNhlApi` | `src/SportsDataIo/Models/SportsbookNhlApi.cs` |
| `NhlV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/NhlV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

