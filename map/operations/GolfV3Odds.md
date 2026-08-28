<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3Odds — operations

Accessor: `client.GolfV3Odds` · Source: `Api/GolfV3Odds.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3OddsBettingEventsByDate

- **Signature**: `GolfV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<GolfV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `GolfV3OddsBettingEventsByDateError` | `Errors/GolfV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingEventsBySeason

- **Signature**: `GolfV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<GolfV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `GolfV3OddsBettingEventsBySeasonError` | `Errors/GolfV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarket

- **Signature**: `GolfV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket1`
- **Error**: `SdkException<GolfV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketError` | `Errors/GolfV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketSportsbookGroup

- **Signature**: `GolfV3OddsBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket1`
- **Error**: `SdkException<GolfV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketSportsbookGroupError` | `Errors/GolfV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByEvent

- **Signature**: `GolfV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByEventError` | `Errors/GolfV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByEventSportsbookGroup

- **Signature**: `GolfV3OddsBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByEventSportsbookGroupError` | `Errors/GolfV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByMarketType

- **Signature**: `GolfV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByMarketTypeError` | `Errors/GolfV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Signature**: `GolfV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByTournament

- **Signature**: `GolfV3OddsBettingMarketsByTournament(Format format, string tournamentid, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByTournamentError` | `Errors/GolfV3OddsBettingMarketsByTournamentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMarketsByTournamentSportsbookGroup

- **Signature**: `GolfV3OddsBettingMarketsByTournamentSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingMarketsByTournamentSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingMarketsByTournamentSportsbookGroupError` | `Errors/GolfV3OddsBettingMarketsByTournamentSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingMetadata

- **Signature**: `GolfV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection1`
- **Error**: `SdkException<GolfV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection1` | `Models/BettingEntityMetadataCollection1.cs` |
| `GolfV3OddsBettingMetadataError` | `Errors/GolfV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup

- **Signature**: `GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError` | `Errors/GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOdds

- **Signature**: `GolfV3OddsInPlayTournamentOdds(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsInPlayTournamentOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsError` | `Errors/GolfV3OddsInPlayTournamentOddsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsLineMovement

- **Signature**: `GolfV3OddsInPlayTournamentOddsLineMovement(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsInPlayTournamentOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsLineMovementError` | `Errors/GolfV3OddsInPlayTournamentOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup

- **Signature**: `GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError` | `Errors/GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsInPlayTournamentOddsSportsbookGroup

- **Signature**: `GolfV3OddsInPlayTournamentOddsSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsInPlayTournamentOddsSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsInPlayTournamentOddsSportsbookGroupError` | `Errors/GolfV3OddsInPlayTournamentOddsSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsSportsbooksByActive

- **Signature**: `GolfV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<GolfV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `GolfV3OddsSportsbooksByActiveError` | `Errors/GolfV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsTournamentOdds

- **Signature**: `GolfV3OddsTournamentOdds(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsTournamentOddsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsError` | `Errors/GolfV3OddsTournamentOddsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsLineMovement

- **Signature**: `GolfV3OddsTournamentOddsLineMovement(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsTournamentOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsLineMovementError` | `Errors/GolfV3OddsTournamentOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsLineMovementSportsbookGroup

- **Signature**: `GolfV3OddsTournamentOddsLineMovementSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsTournamentOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsLineMovementSportsbookGroupError` | `Errors/GolfV3OddsTournamentOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3OddsTournamentOddsSportsbookGroup

- **Signature**: `GolfV3OddsTournamentOddsSportsbookGroup(Format format, string tournamentid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TournamentOdds`
- **Error**: `SdkException<GolfV3OddsTournamentOddsSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentOdds` | `Models/TournamentOdds.cs` |
| `GolfV3OddsTournamentOddsSportsbookGroupError` | `Errors/GolfV3OddsTournamentOddsSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

