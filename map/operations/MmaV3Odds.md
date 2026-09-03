<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Odds — operations

Accessor: `client.MmaV3Odds` · Source: `Api/MmaV3Odds.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3OddsBettingEventsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsByEvent(Format format, string eventId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent6>`
- **Error**: `SdkException<MmaV3OddsBettingEventsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent6` | `Models/BettingEvent6.cs` |
| `MmaV3OddsBettingEventsByEventError` | `Errors/MmaV3OddsBettingEventsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingEventsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingEventsUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent6>`
- **Error**: `SdkException<MmaV3OddsBettingEventsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent6` | `Models/BettingEvent6.cs` |
| `MmaV3OddsBettingEventsUpcomingError` | `Errors/MmaV3OddsBettingEventsUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingFighterPropsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingFighterPropsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `SdkException<MmaV3OddsBettingFighterPropsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket4` | `Models/BettingMarket4.cs` |
| `MmaV3OddsBettingFighterPropsByEventError` | `Errors/MmaV3OddsBettingFighterPropsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket4`
- **Error**: `SdkException<MmaV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket4` | `Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketError` | `Errors/MmaV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByEvent(Format format, string bettingEventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `SdkException<MmaV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket4` | `Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketsByEventError` | `Errors/MmaV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket4>`
- **Error**: `SdkException<MmaV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket4` | `Models/BettingMarket4.cs` |
| `MmaV3OddsBettingMarketsByMarketTypeError` | `Errors/MmaV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection4`
- **Error**: `SdkException<MmaV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection4` | `Models/BettingEntityMetadataCollection4.cs` |
| `MmaV3OddsBettingMetadataError` | `Errors/MmaV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsEventFightOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsEventFightOdds(Format format, string eventid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `EventOdds`
- **Error**: `SdkException<MmaV3OddsEventFightOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `EventOdds` | `Models/EventOdds.cs` |
| `MmaV3OddsEventFightOddsError` | `Errors/MmaV3OddsEventFightOddsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsEventFightOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsEventFightOddsLineMovement(Format format, string eventid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `EventOdds`
- **Error**: `SdkException<MmaV3OddsEventFightOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `EventOdds` | `Models/EventOdds.cs` |
| `MmaV3OddsEventFightOddsLineMovementError` | `Errors/MmaV3OddsEventFightOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<MmaV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `MmaV3OddsSportsbooksByActiveError` | `Errors/MmaV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

