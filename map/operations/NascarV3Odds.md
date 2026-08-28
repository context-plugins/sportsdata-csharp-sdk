<!-- Generated file — do not edit; regenerated with the SDK. -->

# NascarV3Odds — operations

Accessor: `client.NascarV3Odds` · Source: `Api/NascarV3Odds.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NascarV3OddsBettingEventsByDate

- **Signature**: `NascarV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent4>`
- **Error**: `SdkException<NascarV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent4` | `Models/BettingEvent4.cs` |
| `NascarV3OddsBettingEventsByDateError` | `Errors/NascarV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingEventsBySeason

- **Signature**: `NascarV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent4>`
- **Error**: `SdkException<NascarV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent4` | `Models/BettingEvent4.cs` |
| `NascarV3OddsBettingEventsBySeasonError` | `Errors/NascarV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingMarket

- **Signature**: `NascarV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket3`
- **Error**: `SdkException<NascarV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket3` | `Models/BettingMarket3.cs` |
| `NascarV3OddsBettingMarketError` | `Errors/NascarV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByEvent

- **Signature**: `NascarV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket3>`
- **Error**: `SdkException<NascarV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket3` | `Models/BettingMarket3.cs` |
| `NascarV3OddsBettingMarketsByEventError` | `Errors/NascarV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByMarketType

- **Signature**: `NascarV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket3>`
- **Error**: `SdkException<NascarV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket3` | `Models/BettingMarket3.cs` |
| `NascarV3OddsBettingMarketsByMarketTypeError` | `Errors/NascarV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingMarketsByRace

- **Signature**: `NascarV3OddsBettingMarketsByRace(Format format, string raceId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket3>`
- **Error**: `SdkException<NascarV3OddsBettingMarketsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket3` | `Models/BettingMarket3.cs` |
| `NascarV3OddsBettingMarketsByRaceError` | `Errors/NascarV3OddsBettingMarketsByRaceError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsBettingMetadata

- **Signature**: `NascarV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection1`
- **Error**: `SdkException<NascarV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection1` | `Models/BettingEntityMetadataCollection1.cs` |
| `NascarV3OddsBettingMetadataError` | `Errors/NascarV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsRaceOdds

- **Signature**: `NascarV3OddsRaceOdds(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceOdds`
- **Error**: `SdkException<NascarV3OddsRaceOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceOdds` | `Models/RaceOdds.cs` |
| `NascarV3OddsRaceOddsError` | `Errors/NascarV3OddsRaceOddsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsRaceOddsLineMovement

- **Signature**: `NascarV3OddsRaceOddsLineMovement(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceOdds`
- **Error**: `SdkException<NascarV3OddsRaceOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceOdds` | `Models/RaceOdds.cs` |
| `NascarV3OddsRaceOddsLineMovementError` | `Errors/NascarV3OddsRaceOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV3OddsSportsbooksByActive

- **Signature**: `NascarV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<NascarV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `NascarV3OddsSportsbooksByActiveError` | `Errors/NascarV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

