<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Odds — operations

Accessor: `client.MmaV3Odds` · Source: `src/SportsDataIo/Api/MmaV3Odds.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3OddsBettingEventsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsByEvent(MmaV3OddsBettingEventsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `IReadOnlyList<BettingEvent6>`
- **Error**: `ApiException<MmaV3OddsBettingEventsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingEventsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingEventsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent6` | `src/SportsDataIo/Models/BettingEvent6.cs` |
| `MmaV3OddsBettingEventsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingEventsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingEventsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsUpcoming(MmaV3OddsBettingEventsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<BettingEvent6>`
- **Error**: `ApiException<MmaV3OddsBettingEventsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingEventsUpcomingRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingEventsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEvent6` | `src/SportsDataIo/Models/BettingEvent6.cs` |
| `MmaV3OddsBettingEventsUpcomingError` | `src/SportsDataIo/Errors/MmaV3OddsBettingEventsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingFighterPropsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingFighterPropsByEvent(MmaV3OddsBettingFighterPropsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `ApiException<MmaV3OddsBettingFighterPropsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingFighterPropsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingFighterPropsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket4` | `src/SportsDataIo/Models/BettingMarket4.cs` |
| `MmaV3OddsBettingFighterPropsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingFighterPropsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarket(MmaV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarket4`
- **Error**: `ApiException<MmaV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarket4` | `src/SportsDataIo/Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByEvent(MmaV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BettingEventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `ApiException<MmaV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket4` | `src/SportsDataIo/Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByMarketType(MmaV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `ApiException<MmaV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarket4` | `src/SportsDataIo/Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMetadata(MmaV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollection4`
- **Error**: `ApiException<MmaV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection4` | `src/SportsDataIo/Models/BettingEntityMetadataCollection4.cs` |
| `MmaV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/MmaV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3OddsEventFightOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsEventFightOdds(MmaV3OddsEventFightOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Eventid`
- **Returns**: `EventOdds`
- **Error**: `ApiException<MmaV3OddsEventFightOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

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
- **Error**: `ApiException<MmaV3OddsEventFightOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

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
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `ApiException<MmaV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/MmaV3Odds/MmaV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Sportsbook` | `src/SportsDataIo/Models/Sportsbook.cs` |
| `MmaV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/MmaV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

