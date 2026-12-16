<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Odds — operations

Accessor: `client.MlbV3Odds` · Source: `src/SportsDataIo/Api/MlbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingEventsByDate(MlbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMlbApi>, MlbV3OddsBettingEventsByDateError>> MlbV3OddsBettingEventsByDateAsResult(MlbV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMlbApi` | `src/SportsDataIo/Models/BettingEventMlbApi.cs` |
| `MlbV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/MlbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingEventsBySeason(MlbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMlbApi>, MlbV3OddsBettingEventsBySeasonError>> MlbV3OddsBettingEventsBySeasonAsResult(MlbV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMlbApi` | `src/SportsDataIo/Models/BettingEventMlbApi.cs` |
| `MlbV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/MlbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingFuturesBySeason(MlbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMlbApi>, MlbV3OddsBettingFuturesBySeasonError>> MlbV3OddsBettingFuturesBySeasonAsResult(MlbV3OddsBettingFuturesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingFuturesBySeasonRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingFuturesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMlbApi` | `src/SportsDataIo/Models/BettingEventMlbApi.cs` |
| `MlbV3OddsBettingFuturesBySeasonError` | `src/SportsDataIo/Errors/MlbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingFuturesBySeasonSportsbookGroup(MlbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<BettingEventMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMlbApi>, MlbV3OddsBettingFuturesBySeasonSportsbookGroupError>> MlbV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(MlbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingFuturesBySeasonSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingFuturesBySeasonSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMlbApi` | `src/SportsDataIo/Models/BettingEventMlbApi.cs` |
| `MlbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarket(MlbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketMlbApi`
- **Result**: `Task<ApiResult<BettingMarketMlbApi, MlbV3OddsBettingMarketError>> MlbV3OddsBettingMarketAsResult(MlbV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketSportsbookGroup(MlbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `SportsbookGroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `BettingMarketMlbApi`
- **Result**: `Task<ApiResult<BettingMarketMlbApi, MlbV3OddsBettingMarketSportsbookGroupError>> MlbV3OddsBettingMarketSportsbookGroupAsResult(MlbV3OddsBettingMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByEvent(MlbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByEventError>> MlbV3OddsBettingMarketsByEventAsResult(MlbV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByEventSportsbookGroup(MlbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `SportsbookGroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByEventSportsbookGroupError>> MlbV3OddsBettingMarketsByEventSportsbookGroupAsResult(MlbV3OddsBettingMarketsByEventSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByEventSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByEventSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByEventSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByGame(MlbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByGameError>> MlbV3OddsBettingMarketsByGameAsResult(MlbV3OddsBettingMarketsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByGameRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByGameError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByGameSportsbookGroup(MlbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `SportsbookGroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByGameSportsbookGroupError>> MlbV3OddsBettingMarketsByGameSportsbookGroupAsResult(MlbV3OddsBettingMarketsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByMarketType(MlbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByMarketTypeError>> MlbV3OddsBettingMarketsByMarketTypeAsResult(MlbV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByMarketTypeSportsbookGroup(MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`, `SportsbookGroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMetadata(MlbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionMlbApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionMlbApi, MlbV3OddsBettingMetadataError>> MlbV3OddsBettingMetadataAsResult(MlbV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionMlbApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionMlbApi.cs` |
| `MlbV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/MlbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingPlayerPropsByGame(MlbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingPlayerPropsByGameError>> MlbV3OddsBettingPlayerPropsByGameAsResult(MlbV3OddsBettingPlayerPropsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingPlayerPropsByGameRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingPlayerPropsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingPlayerPropsByGameError` | `src/SportsDataIo/Errors/MlbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingPlayerPropsByGameSportsbookGroup(MlbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`, `SportsbookGroup`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMlbApi>, MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError>> MlbV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(MlbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMlbApi` | `src/SportsDataIo/Models/BettingMarketMlbApi.cs` |
| `MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingResultsByMarket(MlbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketResultMlbApi`
- **Result**: `Task<ApiResult<BettingMarketResultMlbApi, MlbV3OddsBettingResultsByMarketError>> MlbV3OddsBettingResultsByMarketAsResult(MlbV3OddsBettingResultsByMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingResultsByMarketRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingResultsByMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultMlbApi` | `src/SportsDataIo/Models/BettingMarketResultMlbApi.cs` |
| `MlbV3OddsBettingResultsByMarketError` | `src/SportsDataIo/Errors/MlbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingResultsByMarketSportsbookGroup(MlbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`, `SportsbookGroup`
- **Returns**: `BettingMarketResultMlbApi`
- **Result**: `Task<ApiResult<BettingMarketResultMlbApi, MlbV3OddsBettingResultsByMarketSportsbookGroupError>> MlbV3OddsBettingResultsByMarketSportsbookGroupAsResult(MlbV3OddsBettingResultsByMarketSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingResultsByMarketSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingResultsByMarketSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketResultMlbApi` | `src/SportsDataIo/Models/BettingMarketResultMlbApi.cs` |
| `MlbV3OddsBettingResultsByMarketSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingSplitsByBettingMarket(MlbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketSplitMlbApi`
- **Result**: `Task<ApiResult<BettingMarketSplitMlbApi, MlbV3OddsBettingSplitsByBettingMarketError>> MlbV3OddsBettingSplitsByBettingMarketAsResult(MlbV3OddsBettingSplitsByBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingSplitsByBettingMarketRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingSplitsByBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketSplitMlbApi` | `src/SportsDataIo/Models/BettingMarketSplitMlbApi.cs` |
| `MlbV3OddsBettingSplitsByBettingMarketError` | `src/SportsDataIo/Errors/MlbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingSplitsByGame(MlbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GameId`
- **Returns**: `GameBettingSplitMlbApi`
- **Result**: `Task<ApiResult<GameBettingSplitMlbApi, MlbV3OddsBettingSplitsByGameError>> MlbV3OddsBettingSplitsByGameAsResult(MlbV3OddsBettingSplitsByGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingSplitsByGameRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingSplitsByGameRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameBettingSplitMlbApi` | `src/SportsDataIo/Models/GameBettingSplitMlbApi.cs` |
| `MlbV3OddsBettingSplitsByGameError` | `src/SportsDataIo/Errors/MlbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingTrendsByMatchup(MlbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`, `Opponent`
- **Returns**: `MatchupTrendsMlbApi`
- **Result**: `Task<ApiResult<MatchupTrendsMlbApi, MlbV3OddsBettingTrendsByMatchupError>> MlbV3OddsBettingTrendsByMatchupAsResult(MlbV3OddsBettingTrendsByMatchupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingTrendsByMatchupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingTrendsByMatchupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MatchupTrendsMlbApi` | `src/SportsDataIo/Models/MatchupTrendsMlbApi.cs` |
| `MlbV3OddsBettingTrendsByMatchupError` | `src/SportsDataIo/Errors/MlbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingTrendsByTeam(MlbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `TeamTrendsMlbApi`
- **Result**: `Task<ApiResult<TeamTrendsMlbApi, MlbV3OddsBettingTrendsByTeamError>> MlbV3OddsBettingTrendsByTeamAsResult(MlbV3OddsBettingTrendsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsBettingTrendsByTeamRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsBettingTrendsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamTrendsMlbApi` | `src/SportsDataIo/Models/TeamTrendsMlbApi.cs` |
| `MlbV3OddsBettingTrendsByTeamError` | `src/SportsDataIo/Errors/MlbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsByDate(MlbV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsInGameOddsByDateError>> MlbV3OddsInGameOddsByDateAsResult(MlbV3OddsInGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsInGameOddsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsInGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsInGameOddsByDateError` | `src/SportsDataIo/Errors/MlbV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsByDateSportsbookGroup(MlbV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsInGameOddsByDateSportsbookGroupError>> MlbV3OddsInGameOddsByDateSportsbookGroupAsResult(MlbV3OddsInGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsInGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsInGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsInGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovement(MlbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsInGameOddsLineMovementError>> MlbV3OddsInGameOddsLineMovementAsResult(MlbV3OddsInGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsInGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsInGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsInGameOddsLineMovementError` | `src/SportsDataIo/Errors/MlbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovementSportsbookGroup(MlbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsInGameOddsLineMovementSportsbookGroupError>> MlbV3OddsInGameOddsLineMovementSportsbookGroupAsResult(MlbV3OddsInGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsInGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsInGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsInGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoResultMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultMlbApi>, MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultMlbApi` | `src/SportsDataIo/Models/GameInfoResultMlbApi.cs` |
| `MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPeriodGameOddsByDate(MlbV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPeriodGameOddsByDateError>> MlbV3OddsPeriodGameOddsByDateAsResult(MlbV3OddsPeriodGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPeriodGameOddsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPeriodGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPeriodGameOddsByDateError` | `src/SportsDataIo/Errors/MlbV3OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPeriodGameOddsLineMovement(MlbV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPeriodGameOddsLineMovementError>> MlbV3OddsPeriodGameOddsLineMovementAsResult(MlbV3OddsPeriodGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPeriodGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPeriodGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPeriodGameOddsLineMovementError` | `src/SportsDataIo/Errors/MlbV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`, `SportsbookGroup`
- **Returns**: `IReadOnlyList<GameInfoResultMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoResultMlbApi>, MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoResultMlbApi` | `src/SportsDataIo/Models/GameInfoResultMlbApi.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `src/SportsDataIo/Errors/MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameOddsByDate(MlbV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPreGameOddsByDateError>> MlbV3OddsPreGameOddsByDateAsResult(MlbV3OddsPreGameOddsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPreGameOddsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPreGameOddsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPreGameOddsByDateError` | `src/SportsDataIo/Errors/MlbV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameOddsLineMovement(MlbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Gameid`
- **Returns**: `IReadOnlyList<GameInfoMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameInfoMlbApi>, MlbV3OddsPreGameOddsLineMovementError>> MlbV3OddsPreGameOddsLineMovementAsResult(MlbV3OddsPreGameOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsPreGameOddsLineMovementRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsPreGameOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameInfoMlbApi` | `src/SportsDataIo/Models/GameInfoMlbApi.cs` |
| `MlbV3OddsPreGameOddsLineMovementError` | `src/SportsDataIo/Errors/MlbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsSportsbooksByActive(MlbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Result**: `Task<ApiResult<IReadOnlyList<Sportsbook>, MlbV3OddsSportsbooksByActiveError>> MlbV3OddsSportsbooksByActiveAsResult(MlbV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/MlbV3Odds/MlbV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Sportsbook` | `src/SportsDataIo/Models/Sportsbook.cs` |
| `MlbV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/MlbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

