<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Odds — operations

Accessor: `client.CbbV3Odds` · Source: `Api/CbbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3OddsAlternateMarketPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsAlternateMarketPreGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsAlternateMarketPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsAlternateMarketPreGameOddsByDateError` | `Errors/CbbV3OddsAlternateMarketPreGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsAlternateMarketPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsAlternateMarketPreGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsAlternateMarketPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsAlternateMarketPreGameOddsLineMovementError` | `Errors/CbbV3OddsAlternateMarketPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<CbbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `CbbV3OddsBettingEventsByDateError` | `Errors/CbbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<CbbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `CbbV3OddsBettingEventsBySeasonError` | `Errors/CbbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingFuturesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<CbbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `CbbV3OddsBettingFuturesBySeasonError` | `Errors/CbbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingFuturesBySeasonSportsbookGroup(Format format, string season, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<CbbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `CbbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `Errors/CbbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<CbbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketError` | `Errors/CbbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<CbbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketSportsbookGroupError` | `Errors/CbbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByEventError` | `Errors/CbbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByEventSportsbookGroupError` | `Errors/CbbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByGame(Format format, string gameid, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByGameError` | `Errors/CbbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByGameSportsbookGroup(Format format, string gameid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByGameSportsbookGroupError` | `Errors/CbbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByMarketTypeError` | `Errors/CbbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Error**: `SdkException<CbbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `Models/BettingEntityMetadataCollection.cs` |
| `CbbV3OddsBettingMetadataError` | `Errors/CbbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingPlayerPropsByGame(Format format, string gameId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingPlayerPropsByGameError` | `Errors/CbbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format, string gameId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `Errors/CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingResultsByMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<CbbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `CbbV3OddsBettingResultsByMarketError` | `Errors/CbbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingResultsByMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<CbbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `CbbV3OddsBettingResultsByMarketSportsbookGroupError` | `Errors/CbbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingSplitsByBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketSplit`
- **Error**: `SdkException<CbbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketSplit` | `Models/BettingMarketSplit.cs` |
| `CbbV3OddsBettingSplitsByBettingMarketError` | `Errors/CbbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingSplitsByGame(Format format, string gameId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `GameBettingSplit1`
- **Error**: `SdkException<CbbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameBettingSplit1` | `Models/GameBettingSplit1.cs` |
| `CbbV3OddsBettingSplitsByGameError` | `Errors/CbbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingTrendsByMatchup(Format format, string team, string opponent, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `MatchupTrends5`
- **Error**: `SdkException<CbbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `MatchupTrends5` | `Models/MatchupTrends5.cs` |
| `CbbV3OddsBettingTrendsByMatchupError` | `Errors/CbbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsBettingTrendsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TeamTrends3`
- **Error**: `SdkException<CbbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamTrends3` | `Models/TeamTrends3.cs` |
| `CbbV3OddsBettingTrendsByTeamError` | `Errors/CbbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsInGameOddsByDateError` | `Errors/CbbV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsByDateSportsbookGroup(Format format, string date, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsInGameOddsByDateSportsbookGroupError` | `Errors/CbbV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsInGameOddsLineMovementError` | `Errors/CbbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsInGameOddsLineMovementSportsbookGroupError` | `Errors/CbbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult5>`
- **Error**: `SdkException<CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult5` | `Models/GameInfoResult5.cs` |
| `CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(Format format, string date, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `Errors/CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `Errors/CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult5>`
- **Error**: `SdkException<CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult5` | `Models/GameInfoResult5.cs` |
| `CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsPreGameOddsByDateError` | `Errors/CbbV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsPreGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo5>`
- **Error**: `SdkException<CbbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo5` | `Models/GameInfo5.cs` |
| `CbbV3OddsPreGameOddsLineMovementError` | `Errors/CbbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<CbbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `CbbV3OddsSportsbooksByActiveError` | `Errors/CbbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

