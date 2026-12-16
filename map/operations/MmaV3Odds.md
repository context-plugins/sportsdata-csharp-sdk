<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Odds — operations

Accessor: `client.MmaV3Odds` · Source: `src/SportsDataIo/Api/MmaV3Odds.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3OddsBettingEventsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsByEvent(MmaV3OddsBettingEventsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `IReadOnlyList<BettingEventMmaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMmaApi>, MmaV3OddsBettingEventsByEventError>> MmaV3OddsBettingEventsByEventAsResult(MmaV3OddsBettingEventsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingEventsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingEventsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingEventsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMmaApi` | `src/SportsDataIo/Models/BettingEventMmaApi.cs` |
| `MmaV3OddsBettingEventsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingEventsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingEventsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsUpcoming(MmaV3OddsBettingEventsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<BettingEventMmaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventMmaApi>, MmaV3OddsBettingEventsUpcomingError>> MmaV3OddsBettingEventsUpcomingAsResult(MmaV3OddsBettingEventsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingEventsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingEventsUpcomingRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingEventsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventMmaApi` | `src/SportsDataIo/Models/BettingEventMmaApi.cs` |
| `MmaV3OddsBettingEventsUpcomingError` | `src/SportsDataIo/Errors/MmaV3OddsBettingEventsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingFighterPropsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingFighterPropsByEvent(MmaV3OddsBettingFighterPropsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMmaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingFighterPropsByEventError>> MmaV3OddsBettingFighterPropsByEventAsResult(MmaV3OddsBettingFighterPropsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingFighterPropsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingFighterPropsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingFighterPropsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMmaApi` | `src/SportsDataIo/Models/BettingMarketMmaApi.cs` |
| `MmaV3OddsBettingFighterPropsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingFighterPropsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarket(MmaV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketMmaApi`
- **Result**: `Task<ApiResult<BettingMarketMmaApi, MmaV3OddsBettingMarketError>> MmaV3OddsBettingMarketAsResult(MmaV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketMmaApi` | `src/SportsDataIo/Models/BettingMarketMmaApi.cs` |
| `MmaV3OddsBettingMarketError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByEvent(MmaV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BettingEventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMmaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingMarketsByEventError>> MmaV3OddsBettingMarketsByEventAsResult(MmaV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMmaApi` | `src/SportsDataIo/Models/BettingMarketMmaApi.cs` |
| `MmaV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByMarketType(MmaV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketMmaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingMarketsByMarketTypeError>> MmaV3OddsBettingMarketsByMarketTypeAsResult(MmaV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketMmaApi` | `src/SportsDataIo/Models/BettingMarketMmaApi.cs` |
| `MmaV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMetadata(MmaV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionMmaApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionMmaApi, MmaV3OddsBettingMetadataError>> MmaV3OddsBettingMetadataAsResult(MmaV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionMmaApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionMmaApi.cs` |
| `MmaV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsEventFightOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsEventFightOdds(MmaV3OddsEventFightOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Eventid`
- **Returns**: `EventOdds`
- **Result**: `Task<ApiResult<EventOdds, MmaV3OddsEventFightOddsError>> MmaV3OddsEventFightOddsAsResult(MmaV3OddsEventFightOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsEventFightOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsEventFightOddsRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsEventFightOddsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `EventOdds` | `src/SportsDataIo/Models/EventOdds.cs` |
| `MmaV3OddsEventFightOddsError` | `src/SportsDataIo/Errors/MmaV3OddsEventFightOddsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsEventFightOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsEventFightOddsLineMovement(MmaV3OddsEventFightOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Eventid`
- **Returns**: `EventOdds`
- **Result**: `Task<ApiResult<EventOdds, MmaV3OddsEventFightOddsLineMovementError>> MmaV3OddsEventFightOddsLineMovementAsResult(MmaV3OddsEventFightOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsEventFightOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsEventFightOddsLineMovementRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsEventFightOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `EventOdds` | `src/SportsDataIo/Models/EventOdds.cs` |
| `MmaV3OddsEventFightOddsLineMovementError` | `src/SportsDataIo/Errors/MmaV3OddsEventFightOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsSportsbooksByActive(MmaV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookWnbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookWnbaApi>, MmaV3OddsSportsbooksByActiveError>> MmaV3OddsSportsbooksByActiveAsResult(MmaV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookWnbaApi` | `src/SportsDataIo/Models/SportsbookWnbaApi.cs` |
| `MmaV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/MmaV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

