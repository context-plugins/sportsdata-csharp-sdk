<!-- Generated file — do not edit; regenerated with the SDK. -->

# NascarV3Odds — operations

Accessor: `client.NascarV3Odds` · Source: `src/SportsDataIo/Api/NascarV3Odds.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NascarV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingEventsByDate(NascarV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<BettingEventNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNascarApi>, NascarV3OddsBettingEventsByDateError>> NascarV3OddsBettingEventsByDateAsResult(NascarV3OddsBettingEventsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingEventsByDateRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingEventsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNascarApi` | `src/SportsDataIo/Models/BettingEventNascarApi.cs` |
| `NascarV3OddsBettingEventsByDateError` | `src/SportsDataIo/Errors/NascarV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingEventsBySeason(NascarV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<BettingEventNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingEventNascarApi>, NascarV3OddsBettingEventsBySeasonError>> NascarV3OddsBettingEventsBySeasonAsResult(NascarV3OddsBettingEventsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingEventsBySeasonRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingEventsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEventNascarApi` | `src/SportsDataIo/Models/BettingEventNascarApi.cs` |
| `NascarV3OddsBettingEventsBySeasonError` | `src/SportsDataIo/Errors/NascarV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingMarket(NascarV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MarketId`
- **Returns**: `BettingMarketNascarApi`
- **Result**: `Task<ApiResult<BettingMarketNascarApi, NascarV3OddsBettingMarketError>> NascarV3OddsBettingMarketAsResult(NascarV3OddsBettingMarketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingMarketRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingMarketRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingMarketNascarApi` | `src/SportsDataIo/Models/BettingMarketNascarApi.cs` |
| `NascarV3OddsBettingMarketError` | `src/SportsDataIo/Errors/NascarV3OddsBettingMarketError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingMarketsByEvent(NascarV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNascarApi>, NascarV3OddsBettingMarketsByEventError>> NascarV3OddsBettingMarketsByEventAsResult(NascarV3OddsBettingMarketsByEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingMarketsByEventRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingMarketsByEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNascarApi` | `src/SportsDataIo/Models/BettingMarketNascarApi.cs` |
| `NascarV3OddsBettingMarketsByEventError` | `src/SportsDataIo/Errors/NascarV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingMarketsByMarketType(NascarV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `MarketTypeId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNascarApi>, NascarV3OddsBettingMarketsByMarketTypeError>> NascarV3OddsBettingMarketsByMarketTypeAsResult(NascarV3OddsBettingMarketsByMarketTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingMarketsByMarketTypeRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingMarketsByMarketTypeRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNascarApi` | `src/SportsDataIo/Models/BettingMarketNascarApi.cs` |
| `NascarV3OddsBettingMarketsByMarketTypeError` | `src/SportsDataIo/Errors/NascarV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingMarketsByRace(NascarV3OddsBettingMarketsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RaceId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `IReadOnlyList<BettingMarketNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BettingMarketNascarApi>, NascarV3OddsBettingMarketsByRaceError>> NascarV3OddsBettingMarketsByRaceAsResult(NascarV3OddsBettingMarketsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingMarketsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingMarketsByRaceRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingMarketsByRaceRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Include` | `src/SportsDataIo/Models/Enums/Include.cs` |
| `BettingMarketNascarApi` | `src/SportsDataIo/Models/BettingMarketNascarApi.cs` |
| `NascarV3OddsBettingMarketsByRaceError` | `src/SportsDataIo/Errors/NascarV3OddsBettingMarketsByRaceError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsBettingMetadata(NascarV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BettingEntityMetadataCollectionNascarApi`
- **Result**: `Task<ApiResult<BettingEntityMetadataCollectionNascarApi, NascarV3OddsBettingMetadataError>> NascarV3OddsBettingMetadataAsResult(NascarV3OddsBettingMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsBettingMetadataRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsBettingMetadataRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BettingEntityMetadataCollectionNascarApi` | `src/SportsDataIo/Models/BettingEntityMetadataCollectionNascarApi.cs` |
| `NascarV3OddsBettingMetadataError` | `src/SportsDataIo/Errors/NascarV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsRaceOdds

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsRaceOdds(NascarV3OddsRaceOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceOdds`
- **Result**: `Task<ApiResult<RaceOdds, NascarV3OddsRaceOddsError>> NascarV3OddsRaceOddsAsResult(NascarV3OddsRaceOddsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsRaceOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsRaceOddsRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsRaceOddsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceOdds` | `src/SportsDataIo/Models/RaceOdds.cs` |
| `NascarV3OddsRaceOddsError` | `src/SportsDataIo/Errors/NascarV3OddsRaceOddsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsRaceOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsRaceOddsLineMovement(NascarV3OddsRaceOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceOdds`
- **Result**: `Task<ApiResult<RaceOdds, NascarV3OddsRaceOddsLineMovementError>> NascarV3OddsRaceOddsLineMovementAsResult(NascarV3OddsRaceOddsLineMovementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsRaceOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsRaceOddsLineMovementRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsRaceOddsLineMovementRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceOdds` | `src/SportsDataIo/Models/RaceOdds.cs` |
| `NascarV3OddsRaceOddsLineMovementError` | `src/SportsDataIo/Errors/NascarV3OddsRaceOddsLineMovementError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV3OddsSportsbooksByActive(NascarV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SportsbookCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SportsbookCfbApi>, NascarV3OddsSportsbooksByActiveError>> NascarV3OddsSportsbooksByActiveAsResult(NascarV3OddsSportsbooksByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV3OddsSportsbooksByActiveRequest` | `src/SportsDataIo/Requests/NascarV3Odds/NascarV3OddsSportsbooksByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SportsbookCfbApi` | `src/SportsDataIo/Models/SportsbookCfbApi.cs` |
| `NascarV3OddsSportsbooksByActiveError` | `src/SportsDataIo/Errors/NascarV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

